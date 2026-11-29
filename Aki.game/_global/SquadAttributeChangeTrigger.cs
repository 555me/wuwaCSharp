using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Utils;

public class SquadAttributeChangeTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected ETriggerTargetType TargetType;

	protected ESquadAttributeType AttributeId;

	protected bool HasValidConfig = true;

	private SquadPropComponent? ListeningSquadComp;

	public override void OnInitParams(string[] triggerParams)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected I4, but got Unknown
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		AttributeId = (ESquadAttributeType)Convert.ToInt32((triggerParams.Length > 1) ? triggerParams[1] : "0");
		if ((int)AttributeId <= 0 || (int)AttributeId >= 3)
		{
			HasValidConfig = false;
			CombatLog instance = CombatLog.Instance;
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			Entity entity = ((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null);
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("triggerName", GetDebugName());
			buffer[1] = ("attributeId", (int)AttributeId);
			instance.Error(CombatLog.EDebugModule.PassiveSkill, entity, "SquadAttributeChangeTrigger 非法的小队属性 Id", buffer);
		}
		else if (TargetType == ETriggerTargetType.AllFormation)
		{
			HasValidConfig = false;
			CombatLog instance2 = CombatLog.Instance;
			CharacterTriggerComponent? ownerTriggerComp2 = OwnerTriggerComp;
			Entity entity2 = ((ownerTriggerComp2 != null) ? ((EntityComponent)ownerTriggerComp2).Entity : null);
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("triggerName", GetDebugName());
			buffer2[1] = ("params", string.Join(",", triggerParams));
			instance2.Error(CombatLog.EDebugModule.PassiveSkill, entity2, "SquadAttributeChangeTrigger 暂不支持 2-队伍(AllFormation) 监听对象", buffer2);
		}
	}

	private int ResolvePlayerId()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		int? num;
		if (ownerTriggerComp == null)
		{
			num = null;
		}
		else
		{
			Entity entity = ((EntityComponent)ownerTriggerComp).Entity;
			num = ((entity == null) ? ((int?)null) : entity.GetComponent<CreatureDataComponent>()?.GetPlayerId());
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	private SquadPropComponent? GetSquadCompByPlayerId(int playerId)
	{
		if (playerId <= 0)
		{
			return null;
		}
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		if (playerEntity == null)
		{
			return null;
		}
		return ((Entity)playerEntity).GetComponent<SquadPropComponent>();
	}

	protected override void OnActive()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (HasValidConfig)
		{
			ListeningSquadComp = GetSquadCompByPlayerId(ResolvePlayerId());
			if (ListeningSquadComp != null)
			{
				ListeningSquadComp.AddListener(AttributeId, OnEvent);
				float currentValue = ListeningSquadComp.GetCurrentValue(AttributeId);
				OnEvent(AttributeId, currentValue, currentValue);
			}
		}
	}

	protected override void OnInactive()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ListeningSquadComp?.RemoveListener(AttributeId, OnEvent);
		ListeningSquadComp = null;
	}

	protected void OnEvent(ESquadAttributeType _attrId, float newValue, float oldValue)
	{
		if (Checker == null || Checker())
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["NewValue"] = newValue,
				["OldValue"] = oldValue
			});
		}
	}

	public override string GetDebugTriggerType()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (TargetType != ETriggerTargetType.AllFormation)
		{
			return $"小队共享属性 #{AttributeId}变化时触发";
		}
		return $"全部编队小队共享属性 #{AttributeId}变化时触发";
	}
}
