using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using CSharpScript.Game.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskCyberPunkAdamSmasher : global::SkipTask
{
	private const int BOSS_ENTRANCE_ID = 5;

	protected override void OnRun(params object?[] data)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		CyberPunkData currentActivityData = CyberPunkController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			Finish();
			return;
		}
		if (!CyberPunkConfig.Instance.GetEdgeRunnerUnlockConfigById(5).HasValue)
		{
			Finish();
			return;
		}
		if (currentActivityData.IsFunctionUnlocked(5))
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(6090));
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("AdamChallengeBlockTip");
		}
		Finish();
	}
}
