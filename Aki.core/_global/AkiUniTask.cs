using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

public class AkiUniTask
{
	private readonly List<UniTaskCompletionSource> Tasks = new List<UniTaskCompletionSource>();

	public UniTask GetTask()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource val = new UniTaskCompletionSource();
		Tasks.Add(val);
		return val.Task;
	}

	public void TrySetResult()
	{
		foreach (UniTaskCompletionSource task in Tasks)
		{
			task.TrySetResult();
		}
	}

	public void TrySetCanceled()
	{
		foreach (UniTaskCompletionSource task in Tasks)
		{
			task.TrySetCanceled(default(CancellationToken));
		}
	}
}
public class AkiUniTask<T>
{
	private readonly List<UniTaskCompletionSource<T>> Tasks = new List<UniTaskCompletionSource<T>>(1);

	public UniTask<T> GetTask()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource<T> val = new UniTaskCompletionSource<T>();
		Tasks.Add(val);
		return val.Task;
	}

	public void TrySetResult(T result)
	{
		foreach (UniTaskCompletionSource<T> task in Tasks)
		{
			task.TrySetResult(result);
		}
	}

	public void TrySetCanceled()
	{
		foreach (UniTaskCompletionSource<T> task in Tasks)
		{
			task.TrySetCanceled(default(CancellationToken));
		}
	}
}
