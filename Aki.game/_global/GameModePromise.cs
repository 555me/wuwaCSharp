using System;
using Cysharp.Threading.Tasks;

public class GameModePromise
{
	private readonly AkiUniTask<bool> promiseSource = new AkiUniTask<bool>();

	private bool HasResult;

	private bool Result;

	public UniTask<bool> Promise
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (HasResult)
			{
				return UniTask.FromResult<bool>(Result);
			}
			return promiseSource.GetTask();
		}
	}

	public void SetResult(bool value)
	{
		HasResult = true;
		Result = value;
		if (GlobalData.Networking() && !Net.Instance.IsServerConnected())
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)3, "账号已经登出", default(ReadOnlySpan<(string, object)>));
			promiseSource.TrySetCanceled();
		}
		else
		{
			promiseSource.TrySetResult(value);
		}
	}
}
