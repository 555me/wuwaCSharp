using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventHighlightExploreUi : LevelEventBase
{
	public LevelEventHighlightExploreUi(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I4, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			FinishExecute(value: false);
		}
		BaseExploreComponent activeExploreComponent = CharacterExploreModel.Instance.GetActiveExploreComponent();
		if (activeExploreComponent == null)
		{
			return;
		}
		ToggleHighlightExploreUi val = (ToggleHighlightExploreUi)(object)((inParams is ToggleHighlightExploreUi) ? inParams : null);
		EHighlightExploreSkillIconType type = val.Type;
		switch ((int)type)
		{
		case 0:
		{
			IShowHighlightExploreSkillIcon val3 = (IShowHighlightExploreSkillIcon)(object)((val is IShowHighlightExploreSkillIcon) ? val : null);
			int skillType2 = val3.SkillType;
			float duration = val3.Duration;
			bool? isSwitchBack = val3.IsSwitchBack;
			Nullable highlightType = ((ToggleHighlightExploreUi)val3).HighlightType;
			activeExploreComponent.ShowHighlightExploreSkill(skillType2, duration, isSwitchBack, highlightType.HasValue ? EHighlightTypeExtensions.ToEnumString(highlightType.GetValueOrDefault()) : null);
			break;
		}
		case 2:
		{
			IToggleAndHighlightItem val2 = (IToggleAndHighlightItem)(object)((val is IToggleAndHighlightItem) ? val : null);
			int skillType = val2.SkillType;
			bool? needRevertSkill = val2.IsSwitchBack == true;
			Nullable highlightType = ((ToggleHighlightExploreUi)val2).HighlightType;
			activeExploreComponent.ShowHighlightExploreSkill(skillType, -1f, needRevertSkill, highlightType.HasValue ? EHighlightTypeExtensions.ToEnumString(highlightType.GetValueOrDefault()) : null, val2.ItemId, val2.IsShowTips);
			ILeaveAreaItem leaveAreaItem = LeaveAreaItemInfoIds.Get(val2.ItemId);
			if (leaveAreaItem != null)
			{
				LeaveAreaItemInfo.TryLeave(leaveAreaItem);
			}
			break;
		}
		case 1:
			activeExploreComponent.HideHighlightExploreSkill();
			break;
		}
	}
}
