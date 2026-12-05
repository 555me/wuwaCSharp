using System;
using Aki.Config;
using Cysharp.Threading.Tasks;

public class GuessJokerGameExitStage : GuessJokerStageBase
{
	public GuessJokerGameExitStage(GuessJokerStageFsm stageFsm)
		: base(stageFsm)
	{
	}

	protected override void OnEnter()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(GuessJokerGamePlayModel.Instance.CloseGamePlayViewAsync(), (Action<Exception>)((Exception ex) =>
		{
			Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJoker关闭游戏界面失败", new ReadOnlySpan<(string, object)>(("error", (object)ex)));
		}), true);
		int roleId = GuessJokerGamePlayModel.Instance.GetRoleId();
		Nullable jokerAiConfigByRoleId = GuessJokerConfig.Instance.GetJokerAiConfigByRoleId(roleId);
		int? num;
		if (!jokerAiConfigByRoleId.HasValue)
		{
			num = null;
		}
		else
		{
			GuessJokerAiConfig valueOrDefault = jokerAiConfigByRoleId.GetValueOrDefault();
			num = valueOrDefault.NpcId;
		}
		int? num2 = num;
		if (num2.HasValue)
		{
			GuessJokerGamePlayModel.Instance.ShowOnlyGuessJokerNpc(num2.Value);
		}
	}
}
