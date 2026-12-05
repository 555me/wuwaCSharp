using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public class RacingBetsDungeonBeginTip : UiViewBase
{
	public RacingBetsDungeonBeginTip(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			object? openParam = OpenParam;
			object? obj = ((openParam is UniTaskCompletionSource) ? openParam : null);
			CloseMe();
			if (obj != null)
			{
				((UniTaskCompletionSource)obj).TrySetResult();
			}
		}), (Stat)null, (string)null);
	}
}
