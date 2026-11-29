using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public class DartsPresentationTask<TValue>
{
	private bool Completed;

	private TimerHandle? TimeoutHandle;

	private readonly UniTaskCompletionSource<DartsPresentationTaskResult<TValue>> PromiseInternal = (UniTaskCompletionSource<DartsPresentationTaskResult<TValue>>)(object)new UniTaskCompletionSource<DartsPresentationTaskResult<DartsPresentationTaskResult<TValue>>>();

	private void OnTokenCancelled()
	{
		TryComplete(EDartsPresentationCompletionReason.Cancelled);
	}

	public DartsPresentationTask(float timeoutSeconds = 0f, DartsCancellationToken? token = null)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		token?.AddListener(OnTokenCancelled);
		if (timeoutSeconds > 0f)
		{
			TimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				TryComplete(EDartsPresentationCompletionReason.Timeout);
			}), timeoutSeconds * 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	public UniTask<DartsPresentationTaskResult<TValue>> Wait()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return (UniTask<DartsPresentationTaskResult<TValue>>)((UniTaskCompletionSource<DartsPresentationTaskResult<DartsPresentationTaskResult<TValue>>>)(object)PromiseInternal).Task;
	}

	public bool TryComplete(EDartsPresentationCompletionReason reason, TValue? value = default(TValue?))
	{
		if (Completed)
		{
			return false;
		}
		Completed = true;
		TimerHandle? timeoutHandle = TimeoutHandle;
		if (timeoutHandle != null)
		{
			timeoutHandle.Remove();
		}
		TimeoutHandle = null;
		((UniTaskCompletionSource<DartsPresentationTaskResult<DartsPresentationTaskResult<TValue>>>)(object)PromiseInternal).TrySetResult((DartsPresentationTaskResult<DartsPresentationTaskResult<TValue>>)new DartsPresentationTaskResult<TValue>
		{
			Reason = reason,
			Value = value
		});
		return true;
	}

	public void Cancel()
	{
		TryComplete(EDartsPresentationCompletionReason.Cancelled);
	}
}
public class DartsPresentationTask : DartsPresentationTask<UniTaskVoid>
{
	public DartsPresentationTask(float timeoutSeconds = 0f, DartsCancellationToken? token = null)
		: base(timeoutSeconds, token)
	{
	}

	public static DartsPresentationTask CompletedTask()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DartsPresentationTask dartsPresentationTask = new DartsPresentationTask();
		dartsPresentationTask.TryComplete(EDartsPresentationCompletionReason.Completed);
		return dartsPresentationTask;
	}

	public static DartsPresentationTask<T> CompletedTask<T>(T value)
	{
		DartsPresentationTask<T> dartsPresentationTask = new DartsPresentationTask<T>();
		dartsPresentationTask.TryComplete(EDartsPresentationCompletionReason.Completed, value);
		return dartsPresentationTask;
	}
}
