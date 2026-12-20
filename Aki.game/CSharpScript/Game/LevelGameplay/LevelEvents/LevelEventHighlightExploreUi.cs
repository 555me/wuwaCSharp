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
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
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
			ExploreHighlightRequestSourceContext sourceContext = ExploreHighlightRequestSourceContext.BehaviorTreeEvent();
			int skillType = val3.SkillType;
			float duration = val3.Duration;
			bool valueOrDefault = val3.IsSwitchBack == true;
			Nullable highlightType = ((ToggleHighlightExploreUi)val3).HighlightType;
			activeExploreComponent.RequestExploreSkillHighlight(sourceContext, skillType, duration, valueOrDefault, highlightType.HasValue ? EHighlightTypeExtensions.ToEnumString(highlightType.GetValueOrDefault()) : null);
			break;
		}
		case 2:
		{
			IToggleAndHighlightItem val4 = (IToggleAndHighlightItem)(object)((val is IToggleAndHighlightItem) ? val : null);
			ExploreHighlightRequestSourceContext sourceContext2 = ExploreHighlightRequestSourceContext.BehaviorTreeEvent();
			int itemId = val4.ItemId;
			bool valueOrDefault2 = val4.IsSwitchBack == true;
			Nullable highlightType = ((ToggleHighlightExploreUi)val4).HighlightType;
			activeExploreComponent.RequestExploreItemHighlight(sourceContext2, itemId, -1f, valueOrDefault2, highlightType.HasValue ? EHighlightTypeExtensions.ToEnumString(highlightType.GetValueOrDefault()) : null, completeAfterSkillUse: true, val4.IsShowTips == true);
			ILeaveAreaItem leaveAreaItem = LeaveAreaItemInfoIds.Get(val4.ItemId);
			if (leaveAreaItem != null)
			{
				LeaveAreaItemInfo.TryLeave(leaveAreaItem);
			}
			break;
		}
		case 1:
		{
			IHideHighlightExploreSkillIcon val2 = (IHideHighlightExploreSkillIcon)(object)((val is IHideHighlightExploreSkillIcon) ? val : null);
			if (val2 == null || val2.TargetConfig == null)
			{
				activeExploreComponent.CancelAllExploreHighlightRequests();
			}
			else if (val2.TargetConfig.SkillType != 3001)
			{
				activeExploreComponent.CancelExploreSkillHighlightRequests(val2.TargetConfig.SkillType);
			}
			else
			{
				activeExploreComponent.CancelExploreItemHighlightRequests(val2.TargetConfig.ItemId);
			}
			break;
		}
		}
	}
}
