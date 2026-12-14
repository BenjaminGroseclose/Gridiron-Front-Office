using GridironFrontOffice.Application.Data;

namespace GridironFrontOffice.UI.Tests.TestDoubles;

/// <summary>
/// The app's reader, which can hold the next read that returns a <typeparamref name="THeld"/> after it has run: the read
/// sees the save as it was, and its result reaches the page only when the test releases it. Every other read passes
/// straight through. S-003's <c>TeamGate</c> is the same idea for team summaries.
/// </summary>
internal sealed class ReadGate<THeld>(ISaveReader inner) : ISaveReader
{
	private TaskCompletionSource _release = new(TaskCreationOptions.RunContinuationsAsynchronously);
	private TaskCompletionSource _held = new(TaskCreationOptions.RunContinuationsAsynchronously);
	private int _armed;

	/// <summary>Waits, at most 10 s, until the held read has run and waits for <see cref="Release"/>.</summary>
	public async Task HeldAsync(CancellationToken cancellationToken)
	{
#pragma warning disable VSTHRD003 // The gate's own signal, which QueryAsync sets; nothing here needs a synchronization context.
		await _held.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
#pragma warning restore VSTHRD003
	}

	/// <summary>Holds the next <typeparamref name="THeld"/> read once it has run.</summary>
	public void HoldNext()
	{
		_release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		_held = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		Volatile.Write(ref _armed, 1);
	}

	public void Release() => _release.TrySetResult();

	public async Task<T> QueryAsync<T>(Func<ILeagueReadDb, CancellationToken, Task<T>> query, CancellationToken cancellationToken = default)
	{
		var result = await inner.QueryAsync(query, cancellationToken);
		if (typeof(T) == typeof(THeld) && Interlocked.Exchange(ref _armed, 0) == 1)
		{
			_held.TrySetResult();
#pragma warning disable VSTHRD003 // The gate's own signal, which the test sets; nothing here needs a synchronization context.
			await _release.Task;
#pragma warning restore VSTHRD003
		}

		return result;
	}
}
