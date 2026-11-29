using Cysharp.Threading.Tasks;

public class CustomPromise
{
	private readonly AkiUniTask Tcs = new AkiUniTask();

	private EPromiseState State;

	private bool HasResult;

	public UniTask Promise
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			if (HasResult)
			{
				return UniTask.CompletedTask;
			}
			return Tcs.GetTask();
		}
	}

	public bool IsFulfilled => State == EPromiseState.Fulfilled;

	public bool IsPending => State == EPromiseState.Pending;

	public void SetResult()
	{
		if (State == EPromiseState.Pending)
		{
			HasResult = true;
			State = EPromiseState.Fulfilled;
			Tcs.TrySetResult();
		}
	}
}
public class CustomPromise<T>
{
	private readonly AkiUniTask<T> Tcs = new AkiUniTask<T>();

	private EPromiseState State;

	private bool HasResult;

	private T Result;

	public UniTask<T> Promise
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (HasResult)
			{
				return UniTask.FromResult<T>(Result);
			}
			return Tcs.GetTask();
		}
	}

	public bool IsFulfilled => State == EPromiseState.Fulfilled;

	public bool IsPending => State == EPromiseState.Pending;

	public void SetResult(T value)
	{
		if (State == EPromiseState.Pending)
		{
			HasResult = true;
			Result = value;
			State = EPromiseState.Fulfilled;
			Tcs.TrySetResult(value);
		}
	}
}
