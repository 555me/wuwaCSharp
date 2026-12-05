using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.Summon;
using CSharpScript.Game.Common.Event;

public class SpecialSkillFuLuoLuo(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private const int SPECIAL_ENERGY_COUNT = 6;

	private const long SPECIAL_SKILL_ID = 1608301L;

	private const double DISTANCE_XY = 3000.0;

	private const double DISTANCE_Z = 1500.0;

	private const double DISTANCE_Z_DELTA = 200.0;

	private const int RESET_SKILL = 1608942;

	private Entity? EntityRef;

	private Entity? SummonedEntity;

	private bool InBurstState;

	private BaseAttributeComponent? AttributeComponent;

	private RoleTagComponent? TagComponent;

	private CharacterActorComponent? ActorComponent;

	private readonly List<int> SpecialEnergyTypeList = new List<int>();

	private readonly Vector TmpVector = Vector.Create();

	private bool IsAutonomous;

	public override void OnStart()
	{
		EntityRef = ((EntityComponent)SpecialSkillComponent).Entity;
		AttributeComponent = EntityRef.GetComponent<BaseAttributeComponent>();
		TagComponent = EntityRef.GetComponent<RoleTagComponent>();
		ActorComponent = EntityRef.CheckGetComponent<CharacterActorComponent>();
		EntityRef.GetComponent<RoleEnergyComponent>()?.SetEnableRefreshStarScarByEnergy(enable: false);
		CreatureDataComponent component = EntityRef.GetComponent<CreatureDataComponent>();
		IsAutonomous = CreatureModel.Instance.GetPlayerId() == component.GetPlayerId();
		InitSpecialEnergy();
		RefreshStarScarMaterial();
		if (IsAutonomous)
		{
			EventSystem.Instance.AddWithTarget<int, int, bool>(EntityRef, EEventName.CharUseSkill, OnCharSkillBegin);
			EventSystem.Instance.AddWithTarget<int, int>(EntityRef, EEventName.OnSkillEnd, OnCharSkillEnd);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeUpdateSceneTeam, OnBeforeUpdateSceneTeam);
			if (AttributeComponent != null)
			{
				AttributeComponent.AddListener((EAttributeType)62, OnAttributeChanged);
				AttributeComponent.AddListener((EAttributeType)64, RefreshStarScarMaterialProperty);
			}
		}
		else
		{
			AttributeComponent?.AddListener((EAttributeType)64, RefreshStarScarMaterialProperty);
		}
	}

	public override void OnEnd()
	{
		if (IsAutonomous)
		{
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnBeforeUpdateSceneTeam, OnBeforeUpdateSceneTeam);
			if (EntityRef != null)
			{
				EventSystem.Instance.RemoveWithTarget<int, int, bool>(EntityRef, EEventName.CharUseSkill, OnCharSkillBegin);
				EventSystem.Instance.RemoveWithTarget<int, int>(EntityRef, EEventName.OnSkillEnd, OnCharSkillEnd);
				EntityRef = null;
			}
			if (AttributeComponent != null)
			{
				AttributeComponent.RemoveListener((EAttributeType)62, OnAttributeChanged);
				AttributeComponent.RemoveListener((EAttributeType)64, RefreshStarScarMaterialProperty);
			}
		}
		else
		{
			AttributeComponent?.RemoveListener((EAttributeType)64, RefreshStarScarMaterialProperty);
		}
	}

	private void InitSpecialEnergy()
	{
		SpecialEnergyTypeList.Clear();
		int num = (int)(AttributeComponent?.GetCurrentValue((EAttributeType)62) ?? 0f);
		for (int i = 0; i < 6; i++)
		{
			int num2 = (6 - i - 1) * 2;
			int num3 = (num & (3 << num2)) >> num2;
			if (num3 > 0)
			{
				SpecialEnergyTypeList.Add(num3);
			}
		}
	}

	public int GetSpecialEnergyType(int index)
	{
		if (index < 0 || index >= SpecialEnergyTypeList.Count)
		{
			return 0;
		}
		return SpecialEnergyTypeList[index];
	}

	public void AddSpecialEnergy(int type)
	{
		if (SpecialEnergyTypeList.Count < 6)
		{
			SpecialEnergyTypeList.Add(type);
			SaveSpecialEnergy();
			return;
		}
		RoleTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1FuluoluoMd10011.状态标识.乐谱锁定"]))
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < 6; i++)
		{
			if (!flag && SpecialEnergyTypeList[i] != 3)
			{
				flag = true;
			}
			if (flag && i != 5)
			{
				SpecialEnergyTypeList[i] = SpecialEnergyTypeList[i + 1];
			}
		}
		if (!flag)
		{
			return;
		}
		SpecialEnergyTypeList[5] = type;
		if (AttributeComponent != null)
		{
			float baseValue = AttributeComponent.GetBaseValue((EAttributeType)62);
			SaveSpecialEnergy();
			if (baseValue == AttributeComponent.GetBaseValue((EAttributeType)62))
			{
				EventSystem.Instance.Emit(EEventName.FuLuoLuoAddDuplicatedEnergy, ((ObjectBase)(EntityRef?)).Id ?? 0);
			}
		}
	}

	public void RemoveSpecialEnergy()
	{
		if (SpecialEnergyTypeList.Count > 0)
		{
			SpecialEnergyTypeList.RemoveAt(0);
			SaveSpecialEnergy();
		}
	}

	private void SaveSpecialEnergy()
	{
		int num = 0;
		foreach (int specialEnergyType in SpecialEnergyTypeList)
		{
			num <<= 2;
			num += specialEnergyType;
		}
		AttributeComponent?.SetBaseValue((EAttributeType)62, num);
	}

	private void OnAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		if (newValue == 0f && SpecialEnergyTypeList.Count != 0)
		{
			SpecialEnergyTypeList.Clear();
		}
	}

	public override void OnTick(float delta)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		if (!InBurstState || SummonedEntity == null || EntityRef == null)
		{
			return;
		}
		Vector val = EntityRef.GetComponent<BaseActorComponent>()?.ActorLocationProxy;
		BaseActorComponent component = SummonedEntity.GetComponent<BaseActorComponent>();
		Vector val2 = component?.ActorLocationProxy;
		if (val != null && val2 != null && component != null)
		{
			if (Vector.DistSquaredXY(val, val2) > 9000000.0)
			{
				val2.Subtraction(val, TmpVector);
				TmpVector.Normalize(9.99999993922529E-09);
				TmpVector.MultiplyEqual(3000.0);
				TmpVector.AdditionEqual(val);
				component.SetActorLocation(TmpVector.ToUeVector(false), "弗洛洛大招移动范围限制", sweep: false);
			}
			if (Math.Abs(val.Z - val2.Z) > 1500.0)
			{
				TmpVector.X = val.X;
				TmpVector.Y = val.Y;
				TmpVector.Z = val.Z - 200.0;
				component.SetActorLocation(TmpVector.ToUeVector(false), "弗洛洛大招Z超范围", sweep: false);
				SummonedEntity.GetComponent<CharacterSkillComponent>()?.BeginSkill(1608942);
			}
		}
	}

	private void SetBurstSpecialMove(bool isOpen)
	{
		WorldEntity worldEntity = PhantomUtil.GetSummonedEntity(EntityRef, (ESummonType)2, 2)?.Entity;
		if (worldEntity == null)
		{
			SummonedEntity = null;
			return;
		}
		SummonedEntity = (Entity?)(object)worldEntity;
		((Entity)worldEntity).GetComponent<CharacterMoveComponent>()?.SetWalkOffLedgeRecord(!isOpen);
		InBurstState = isOpen;
	}

	private void RefreshStarScarMaterialProperty(EAttributeType attribute, float newValue, float oldValue)
	{
		RefreshStarScarMaterial();
	}

	public void RefreshStarScarMaterial()
	{
		if (AttributeComponent != null)
		{
			float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)64);
			float currentValue2 = AttributeComponent.GetCurrentValue((EAttributeType)63);
			ActorComponent?.Actor?.CharRenderingComponent?.SetStarScarEnergy(currentValue / currentValue2);
		}
	}

	private void OnCharSkillBegin(int charId, int skillId, bool isAutonomousProxy)
	{
		if (1608301L == skillId)
		{
			SetBurstSpecialMove(isOpen: true);
		}
	}

	private void OnCharSkillEnd(int entityId, int skillId)
	{
		if (1608301L == skillId)
		{
			SetBurstSpecialMove(isOpen: false);
		}
	}

	private void OnBeforeChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (newEntity != oldEntity)
		{
			StopUltraSkillBeforeChangeRole(newEntity);
		}
	}

	private void OnBeforeUpdateSceneTeam(EntityHandle? newEntity, EntityHandle? oldEntity)
	{
		if (newEntity != oldEntity)
		{
			StopUltraSkillBeforeChangeRole(newEntity);
		}
	}

	private void StopUltraSkillBeforeChangeRole(EntityHandle? newEntity)
	{
		if (InBurstState && (object)newEntity?.Entity == EntityRef)
		{
			Entity? entityRef = EntityRef;
			if (entityRef != null)
			{
				entityRef.GetComponent<RoleTeamComponent>()?.DisableRoleWithoutEffect();
			}
		}
	}
}
