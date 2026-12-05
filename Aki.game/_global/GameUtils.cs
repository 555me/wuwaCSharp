using Cysharp.Threading.Tasks;

public class GameUtils
{
	public static UniTask WaitFrame()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource tcs = new UniTaskCompletionSource();
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			tcs.TrySetResult();
		}), (Stat)null, (string)null);
		return tcs.Task;
	}
}
