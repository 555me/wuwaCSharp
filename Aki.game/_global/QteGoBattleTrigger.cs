using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;

public class QteGoBattleTrigger : Trigger
{
	protected ETriggerTargetType TargetType;

	public QteGoBattleTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
	}

	protected override void OnActive()
	{
		if (!EventSystem.Instance.Has<int, int, int>(EEventName.CharExecuteQte, OnEvent))
		{
			EventSystem.Instance.Add<int, int, int>(EEventName.CharExecuteQte, OnEvent);
		}
		if (!EventSystem.Instance.Has<int, int, int>(EEventName.CharExecuteMultiQte, OnEvent))
		{
			EventSystem.Instance.Add<int, int, int>(EEventName.CharExecuteMultiQte, OnEvent);
		}
	}

	protected override void OnInactive()
	{
		if (EventSystem.Instance.Has<int, int, int>(EEventName.CharExecuteQte, OnEvent))
		{
			EventSystem.Instance.Remove<int, int, int>(EEventName.CharExecuteQte, OnEvent);
		}
		if (EventSystem.Instance.Has<int, int, int>(EEventName.CharExecuteMultiQte, OnEvent))
		{
			EventSystem.Instance.Remove<int, int, int>(EEventName.CharExecuteMultiQte, OnEvent);
		}
	}

	private void OnEvent(int goBattleEntityId, int goDownEntityId, int roleQteType)
	{
		if (Checker != null && !Checker())
		{
			return;
		}
		switch (TargetType)
		{
		case ETriggerTargetType.Self:
		{
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			if (goBattleEntityId != ((ownerTriggerComp == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)ownerTriggerComp).Entity?)).Id))
			{
				return;
			}
			break;
		}
		case ETriggerTargetType.LocalFormation:
		{
			SceneTeamItem? teamItem = SceneTeamModel.Instance.GetTeamItem(goBattleEntityId, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.EntityId
			});
			if (teamItem == null || !teamItem.IsMyRole())
			{
				return;
			}
			break;
		}
		}
		EvaluateAndExecute(new Dictionary<string, TFormulaValue>
		{
			["GoBattleEntity"] = EntitySystem.Instance.Get(goBattleEntityId),
			["GoDownEntity"] = EntitySystem.Instance.Get(goDownEntityId),
			["QteType"] = roleQteType
		});
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
