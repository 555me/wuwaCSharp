using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class CharacterPart
{
	public Entity? BaseEntity;

	public CharacterActorComponent? ActorComp;

	public BaseTagComponent? TagComponent;

	public BaseAttributeComponent? AttributeComp;

	public int Index;

	public Nullable PartTag;

	public Nullable ActiveTag;

	public Nullable BoneName;

	public bool SeparateDamage;

	public bool IsWeakness;

	public HashSet<EBulletType>? WeaknessTypeSet;

	public float WeaknessAngle;

	public bool PreciseWeaknessAngle;

	public bool InheritLife;

	public float LifeMax;

	public float Life;

	public bool Active;

	public Nullable PartSocketName;

	public bool IsPartStateVisible;

	public float HitPartStateVisibleDuration;

	public bool IsShield;

	public bool IsTransferDamage;

	public float BlockAngle;

	public long[]? AttributeBuffList;

	public string ScanEffect = "";

	public Nullable ScanEffectSocketName;

	public PD_CharacterControllerData_C? ScanMaterialEffect;

	public Nullable CombinePartSocketName;

	public bool IsWeaknessHit;

	public string HitBoneName = "";

	public CharacterPart(Entity baseEntity, int index, SCharacterPart table)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		BaseEntity = baseEntity;
		ActorComp = baseEntity.GetComponent<CharacterActorComponent>();
		TagComponent = baseEntity.GetComponent<BaseTagComponent>();
		AttributeComp = baseEntity.GetComponent<BaseAttributeComponent>();
		Index = index;
		FGameplayTag 部位标签 = table.部位标签;
		PartTag = GameplayTagUtils.GetGameplayTagByName(((object)部位标签.TagName/*cast due to constrained. prefix*/).ToString());
		部位标签 = table.部位激活标签;
		ActiveTag = GameplayTagUtils.GetGameplayTagByName(((object)部位标签.TagName/*cast due to constrained. prefix*/).ToString());
		IsWeakness = table.是否弱点;
		WeaknessAngle = table.弱点受击角度;
		PreciseWeaknessAngle = table.精准弱点受击角度判定;
		BoneName = FNameUtil.GetDynamicFName(table.部位名);
		SeparateDamage = table.是否独立承伤;
		InheritLife = table.继承生命值比例 > 0f;
		WeaknessTypeSet = new HashSet<EBulletType>();
		PartSocketName = table.部位状态条骨骼插槽;
		IsPartStateVisible = table.是否在目标创建时显示部位状态条;
		HitPartStateVisibleDuration = (IsPartStateVisible ? table.受击后血条显示时长 : 0f);
		IsShield = table.是否盾牌;
		IsTransferDamage = table.是否传递伤害;
		BlockAngle = table.格挡判定角度;
		AttributeBuffList = new long[0];
		ScanEffect = ((object)table.被扫描播放特效.AssetPathName/*cast due to constrained. prefix*/).ToString();
		ScanEffectSocketName = FNameUtil.GetDynamicFName(table.扫描特效绑定骨骼名);
		ScanMaterialEffect = table.扫描材质特效;
		CombinePartSocketName = table.合体骨骼名;
		for (int i = 0; i < table.弱点攻击类型.Num(); i++)
		{
			WeaknessTypeSet.Add((EBulletType)TEnumAsByte<AkiClient.Game.Aki.Character.BaseCharacter.EBulletType>.op_Implicit(table.弱点攻击类型.GetElement(i)));
		}
		List<long> list = new List<long>();
		for (int j = 0; j < table.属性快照Buff列表.Num(); j++)
		{
			list.Add(table.属性快照Buff列表.Get(j));
		}
		AttributeBuffList = list.ToArray();
		if (InheritLife)
		{
			LifeMax = AttributeComp.GetCurrentValue((EAttributeType)2) * table.继承生命值比例;
		}
		else
		{
			LifeMax = -1f;
		}
		Life = LifeMax;
	}

	public void SetActive(bool active)
	{
		Active = active;
	}

	private void HandleSetActive(bool active)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (Active != active)
		{
			Active = active;
			if (Active)
			{
				BaseTagComponent? tagComponent = TagComponent;
				ref Nullable activeTag = ref ActiveTag;
				tagComponent.AddTag(activeTag.HasValue ? GameplayTagExtensions.TagId(activeTag.GetValueOrDefault()) : 0);
			}
			else
			{
				BaseTagComponent? tagComponent2 = TagComponent;
				ref Nullable activeTag2 = ref ActiveTag;
				tagComponent2.RemoveTag(activeTag2.HasValue ? new int?(GameplayTagExtensions.TagId(activeTag2.GetValueOrDefault())) : ((int?)null));
			}
		}
	}

	public void UpdatePartInfo(PartInformation data, bool triggerEvent = true)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		CombatLog instance = CombatLog.Instance;
		Entity? baseEntity = BaseEntity;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("TagName", PartTag?.TagName);
		buffer[1] = ("Activated", data.Activated);
		buffer[2] = ("LifeValue", data.LifeValue);
		instance.Info(CombatLog.EDebugModule.Part, baseEntity, "UpdatePartInfo", buffer);
		HandleSetActive(data.Activated);
		LifeMax = data.LifeMax;
		HandleChangeLife(data.LifeValue, triggerEvent);
	}

	public bool OnDamage(float damage, bool hitWeakness, Entity attacker, bool deductLife = true)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		TsBaseCharacter actor = ActorComp.Actor;
		float num = RemainedLifeRate();
		if (deductLife)
		{
			Life -= damage;
			float num2 = RemainedLifeRate();
			GlobalData.BpEventManager.角色部位血量变化时.Broadcast(actor, PartTag.Value, num, num2);
			EventSystem.Instance.EmitWithTarget(BaseEntity, EEventName.CharPartDamage, damage, this);
			if (num > 0f && num2 <= 0f)
			{
				result = true;
			}
		}
		if (hitWeakness)
		{
			TsBaseCharacter actor2 = attacker.GetComponent<CharacterActorComponent>().Actor;
			GlobalData.BpEventManager.角色部位弱点打击时.Broadcast(actor, PartTag.Value, actor2);
		}
		return result;
	}

	public void HandleChangeLife(float value, bool triggerEvent = true)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		float num = Life - value;
		if (num == 0f)
		{
			return;
		}
		float num2 = RemainedLifeRate();
		Life = value;
		if (triggerEvent)
		{
			float num3 = RemainedLifeRate();
			if (num2 != num3)
			{
				TsBaseCharacter actor = ActorComp.Actor;
				GlobalData.BpEventManager.角色部位血量变化时.Broadcast(actor, PartTag.Value, num2, num3);
			}
			EventSystem.Instance.EmitWithTarget(BaseEntity, EEventName.CharPartDamage, num, this);
		}
	}

	public float RemainedLife()
	{
		if (!InheritLife)
		{
			return -1f;
		}
		if (!(Life >= 0f))
		{
			return 0f;
		}
		return Life;
	}

	public float RemainedLifeRate()
	{
		if (!InheritLife)
		{
			return -1f;
		}
		return RemainedLife() / LifeMax;
	}

	public void ResetLife()
	{
	}
}
