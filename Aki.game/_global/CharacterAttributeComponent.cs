using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;
using UnrealEngine;

public class CharacterAttributeComponent : BaseAttributeComponent
{
	protected bool InitializeGASAttributes = true;

	private UBaseAbilitySystemComponent? TsAbilitySystemComponent;

	protected new CharacterBuffComponent? BuffComponent => base.BuffComponent as CharacterBuffComponent;

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		InitFromPbData();
		AddListener((EAttributeType)3, OnLifeChanged);
		AddListener((EAttributeType)2, OnLifeMaxChanged);
		AddListeners(CharacterAttributeTypes.energyAttrIds, OnSpecialEnergyChanged);
		AddGeneralListener(OnAnyCurrentValueChange);
		return true;
	}

	protected override void OnActivate()
	{
		InitFromPbData();
	}

	private void InitFromPbData()
	{
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent creatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		object obj;
		if (creatureDataComponent == null || !creatureDataComponent.ComponentDataMap.TryGetValue("AttributeComponent", out EntityComponentPb value))
		{
			obj = null;
		}
		else if (value == null)
		{
			obj = null;
		}
		else
		{
			AttributeComponentPb attributeComponent = value.AttributeComponent;
			obj = ((attributeComponent != null) ? attributeComponent.WhiteGreenProps : null);
		}
		RepeatedField<WhiteGreenPropData> val = (RepeatedField<WhiteGreenPropData>)obj;
		if (val == null)
		{
			return;
		}
		List<EAttributeType> list = new List<EAttributeType>();
		bool flag = ((EntityComponent)this).Init();
		foreach (WhiteGreenPropData item in val)
		{
			int attributeType = item.AttributeType;
			int whiteValue = item.WhiteValue;
			int greenValue = item.GreenValue;
			int currentValue = item.CurrentValue;
			if (!CharacterAttributeTypes.IsValidAttributeId((EAttributeType)attributeType))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", creatureDataComponent?.GetCreatureDataId());
				buffer[1] = ("PbDataId", creatureDataComponent?.GetPbDataId());
				buffer[2] = ("AttributeType", attributeType);
				buffer[3] = ("WhiteValue", whiteValue);
				buffer[4] = ("GreenValue", greenValue);
				instance.Warn((ELogModule)35, (ELogAuthor)36, "[属性初始化]服务端下发越界属性Id，已跳过", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				if (greenValue == 0)
				{
					list.Add((EAttributeType)attributeType);
				}
				SetBaseRaw((EAttributeType)attributeType, whiteValue);
				SetCurrentRaw((EAttributeType)attributeType, currentValue);
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (EAttributeType item2 in list)
		{
			UpdateCurrentValue(item2);
		}
	}

	public override void SeamlessTravelingRefresh()
	{
		CreatureDataComponent creatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		object obj;
		if (creatureDataComponent == null || !creatureDataComponent.ComponentDataMap.TryGetValue("AttributeComponent", out EntityComponentPb value))
		{
			obj = null;
		}
		else if (value == null)
		{
			obj = null;
		}
		else
		{
			AttributeComponentPb attributeComponent = value.AttributeComponent;
			obj = ((attributeComponent != null) ? attributeComponent.WhiteGreenProps : null);
		}
		RepeatedField<WhiteGreenPropData> val = (RepeatedField<WhiteGreenPropData>)obj;
		if (val == null)
		{
			return;
		}
		foreach (WhiteGreenPropData item in val)
		{
			int whiteValue = item.WhiteValue;
			SyncValueFromServer((EAttributeType)item.AttributeType, whiteValue, item.CurrentValue);
		}
	}

	private void OnAnyCurrentValueChange(EAttributeType attrId, float newValue, float oldValue)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected I4, but got Unknown
		bool flag = false;
		foreach (EAttributeType value in CharacterAttributeTypes.attributeIdsWithMax.Values)
		{
			if (value == attrId)
			{
				flag = true;
				break;
			}
		}
		if (CharacterAttributeTypes.stateAttributeIds.Contains(attrId) | flag)
		{
			ApplyModToAttributeToAbilitySystem((int)attrId, (EGameplayModOp)3, newValue);
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void AttributeChangedNotify(Entity? entity, AttributeChangedNotify data, CombatCommon? combatCommon = null)
	{
		BaseAttributeComponent baseAttributeComponent = ((entity != null) ? entity.GetComponent<BaseAttributeComponent>() : null);
		if (baseAttributeComponent == null)
		{
			return;
		}
		foreach (GameplayAttributeData attribute in data.Attributes)
		{
			if (CharacterAttributeTypes.stateAttributeIds.Contains((EAttributeType)attribute.AttributeType))
			{
				attribute.CurrentValue = attribute.BaseValue;
			}
			if (attribute.AttributeType != 0)
			{
				baseAttributeComponent.SyncValueFromServer((EAttributeType)attribute.AttributeType, attribute.BaseValue, attribute.CurrentValue);
			}
		}
		EventSystem.Instance.Emit<int, AttributeChangedNotify>(EEventName.OnServerAttributeChange, ((ObjectBase)entity).Id, data);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void RecoverPropChangedNotify(Entity? entity, RecoverPropChangedNotify data, CombatCommon? combatCommon = null)
	{
		BaseAttributeComponent baseAttributeComponent = ((entity != null) ? entity.GetComponent<BaseAttributeComponent>() : null);
		if (baseAttributeComponent == null)
		{
			return;
		}
		double deltaTime = Time.Instance.ServerCombatStopTime - (double)data.CurTime;
		foreach (RecoverAttr attribute in data.Attributes)
		{
			baseAttributeComponent.SyncRecoverPropFromServer((EAttributeType)attribute.AttrId, attribute.CurrentValue, attribute.MaxValue, attribute.Ratio, deltaTime);
		}
	}

	protected override bool OnInit()
	{
		base.OnInit();
		base.BuffComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterBuffComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected I4, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected I4, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		InitFromPbData();
		AActor? obj = ((EntityComponent)this).Entity.CheckGetComponent<BaseActorComponent>()?.Owner;
		ABaseCharacter val = (ABaseCharacter)(object)((obj is ABaseCharacter) ? obj : null);
		if (val != null)
		{
			TsAbilitySystemComponent = val.AbilitySystemComponent;
			InitializeGASAttributes = val.bInitializeAttributes;
		}
		if (InitializeGASAttributes && TsAbilitySystemComponent != null)
		{
			TArray<int> val2 = new TArray<int>();
			TArray<float> val3 = new TArray<float>();
			foreach (EAttributeType value in CharacterAttributeTypes.attributeIdsWithMax.Values)
			{
				val2.Add((int)value);
				val3.Add(GetCurrentValue(value));
			}
			foreach (EAttributeType stateAttributeId in CharacterAttributeTypes.stateAttributeIds)
			{
				val2.Add((int)stateAttributeId);
				val3.Add(GetCurrentValue(stateAttributeId));
			}
			TsAbilitySystemComponent.InternalApplyModToAttributeMulti(ref val2, (EGameplayModOp)3, ref val3);
		}
		return true;
	}

	protected override bool OnEnd()
	{
		RemoveListener((EAttributeType)3, OnLifeChanged);
		RemoveListener((EAttributeType)2, OnLifeMaxChanged);
		RemoveListeners(CharacterAttributeTypes.energyAttrIds, OnSpecialEnergyChanged);
		RemoveGeneralListener(OnAnyCurrentValueChange);
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public override void ClearSpecialEnergy()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		CharacterBuffComponent? buffComponent = BuffComponent;
		if (buffComponent == null || !buffComponent.HasBuffAuthority())
		{
			return;
		}
		foreach (EAttributeType specialEnergyId in CharacterAttributeTypes.specialEnergyIds)
		{
			SetBaseValue(specialEnergyId, 0f);
		}
	}

	public void ApplyModToAttributeToAbilitySystem(int attributeId, EGameplayModOp modifierOp, float modifierMagnitude)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (InitializeGASAttributes)
		{
			UBaseAbilitySystemComponent? tsAbilitySystemComponent = TsAbilitySystemComponent;
			if (tsAbilitySystemComponent != null)
			{
				tsAbilitySystemComponent.InternalApplyModToAttribute(attributeId, modifierOp, modifierMagnitude);
			}
		}
	}

	protected override void DispatchCurrentValueEventImplement(EAttributeType attrId, float newValue, float oldValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		base.DispatchCurrentValueEventImplement(attrId, newValue, oldValue);
		SceneTeamController.Instance.EmitAbilityEvent<EAttributeType, Entity, float, float>(((EntityComponent)this).Entity, EAbilityEventName.OnAttributeChange, (long)attrId, attrId, ((EntityComponent)this).Entity, newValue, oldValue);
	}

	private void OnLifeChanged(EAttributeType attrId, float newValue, float oldValue)
	{
		EventSystem.Instance.Emit(EEventName.CharOnHealthChanged, ((ObjectBase)((EntityComponent)this).Entity).Id, newValue, oldValue);
	}

	private void OnLifeMaxChanged(EAttributeType attrId, float newValue, float oldValue)
	{
		EventSystem.Instance.Emit(EEventName.CharOnHealthMaxChanged, ((ObjectBase)((EntityComponent)this).Entity).Id, newValue, oldValue);
	}

	private void OnSpecialEnergyChanged(EAttributeType attribute, float newValue, float oldValue)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.EmitWithTarget<EAttributeType, float, float>(((EntityComponent)this).Entity, EEventName.CharOnEnergyChanged, attribute, newValue, oldValue);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterAttributeComponent characterAttributeComponent = (CharacterAttributeComponent)(object)componentTemplate;
		InitializeGASAttributes = characterAttributeComponent.InitializeGASAttributes;
		if (characterAttributeComponent.TsAbilitySystemComponent == null)
		{
			TsAbilitySystemComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TsAbilitySystemComponent), "TsAbilitySystemComponent"))
		{
			return false;
		}
		return true;
	}
}
