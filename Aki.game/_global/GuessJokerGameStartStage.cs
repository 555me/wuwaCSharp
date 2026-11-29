using System;
using Aki.Config;

public class GuessJokerGameStartStage : GuessJokerStageBase
{
	public GuessJokerGameStartStage(GuessJokerStageFsm stageFsm)
		: base(stageFsm)
	{
	}

	protected override void OnEnter()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		int levelId = GuessJokerGamePlayModel.Instance.GetLevelId();
		Nullable jokerLevelById = GuessJokerConfig.Instance.GetJokerLevelById(levelId);
		if (jokerLevelById.HasValue)
		{
			GuessJokerConfig instance = GuessJokerConfig.Instance;
			GuessJokerLevel value = jokerLevelById.Value;
			Nullable jokerAiConfigByRoleId = instance.GetJokerAiConfigByRoleId(value.AiRole);
			if (jokerAiConfigByRoleId.HasValue)
			{
				GuessJokerGamePlayModel instance2 = GuessJokerGamePlayModel.Instance;
				GuessJokerAiConfig value2 = jokerAiConfigByRoleId.Value;
				instance2.ShowOnlyGuessJokerNpc(value2.NpcId);
			}
		}
		GuessJokerGamePlayModel.Instance.OpenGamePlayView(() =>
		{
			GuessJokerGamePlayModel.Instance.ChangeState(EGuessJokerCardStateType.DealCards);
		});
	}
}
