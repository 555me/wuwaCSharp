using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb.DamageStatistics;

public class PhantomArenaBattleDamageStatisticsItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int OwnBg = 0;

		public const int OpponentBg = 1;

		public const int Icon = 2;

		public const int Name = 3;

		public const int ValueSprite = 4;

		public const int Count = 5;
	}

	private const int BURN_BLOOD_BUFF_RESULT_ID = 700020001;

	protected LguiFloatTween ValueTween;

	protected LguiIntTween OffsetTween;

	protected long EntityId;

	protected Entity Entity;

	protected BaseAttributeComponent AttributeComp;

	protected UUISprite ValueSprite;

	protected UCurveFloat LerpCurve;

	public Func<int> GetAllCount;

	public Func<long, int> GetCount;

	public Action<long, int, int, EDamageStatisticsRankType> NotifyValueChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		ValueSprite = GetSprite(4);
		ValueTween = new LguiFloatTween();
		ValueTween.BindUpdateTween(UpdateSlider);
		OffsetTween = new LguiIntTween();
		OffsetTween.BindUpdateTween(UpdateOffsetY);
	}

	protected override void OnDestroy()
	{
		ValueTween.Destroy();
		OffsetTween.Destroy();
		RemoveEntityEvents(Entity);
		Entity = null;
	}

	private void RefreshIcon()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		PhantomCardData cardDataByEntityId = PhantomArenaBattleModel.Instance.BattleData.GetCardDataByEntityId(EntityId);
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardDataByEntityId.ConfigId);
		SetTextureByPath(phantomBattleCardConfig.BvbIcon, GetTexture(2));
	}

	private void RefreshName()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		PhantomCardData cardDataByEntityId = PhantomArenaBattleModel.Instance.BattleData.GetCardDataByEntityId(EntityId);
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(cardDataByEntityId.ConfigId);
		UUIText text = GetText(3);
		LguiUtil.Instance.SetLocalTextNew(text, phantomBattleCardConfig.Name);
		bool isNpcCard = cardDataByEntityId.IsNpcCard;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(isNpcCard, ref val);
	}

	private void RefreshBg()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		PhantomCardData cardDataByEntityId = PhantomArenaBattleModel.Instance.BattleData.GetCardDataByEntityId(EntityId);
		GetItem(0).SetUIActive(!cardDataByEntityId.IsNpcCard);
		GetItem(1).SetUIActive(cardDataByEntityId.IsNpcCard);
		UUISprite valueSprite = ValueSprite;
		bool isNpcCard = cardDataByEntityId.IsNpcCard;
		Nullable val = ((UUIItem)ValueSprite).changeColor;
		((UUIItem)valueSprite).SetChangeColor(isNpcCard, ref val);
	}

	public void Init(long entityId, UCurveFloat lerpCurve, float offsetY)
	{
		RemoveEntityEvents(Entity);
		LerpCurve = lerpCurve;
		EntityId = entityId;
		Entity = (Entity)(object)CreatureModel.Instance.GetEntity(entityId)?.Entity;
		Entity entity = Entity;
		AttributeComp = ((entity != null) ? entity.GetComponent<BaseAttributeComponent>() : null);
		AddEntityEvents(Entity);
		GetOriginalItem().SetAnchorOffsetY(offsetY);
		RefreshIcon();
		RefreshName();
		RefreshBg();
	}

	public void RefreshOffsetY(float offsetY)
	{
		float anchorOffsetY = GetOriginalItem().GetAnchorOffsetY();
		OffsetTween.PlayTween((int)anchorOffsetY, (int)offsetY, 0.3f);
	}

	public void RefreshCount()
	{
		int num = GetAllCount();
		if (num == 0)
		{
			ValueSprite.SetFillAmount(0f);
			GetText(5).SetText("0", true);
			return;
		}
		int num2 = GetCount(EntityId);
		float fillAmount = ValueSprite.GetFillAmount();
		float end = (float)num2 / (float)num;
		ValueTween.PlayTween(fillAmount, end, 0.3f);
		GetText(5).SetText(num2.ToString(), true);
	}

	private void AddEntityEvents(Entity entity)
	{
		if (entity != null)
		{
			if (!EventSystem.Instance.HasWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharBeDamage, OnEntityInjury))
			{
				EventSystem.Instance.AddWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharBeDamage, OnEntityInjury);
			}
			if (!EventSystem.Instance.HasWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharDamage, OnEntityDamage))
			{
				EventSystem.Instance.AddWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharDamage, OnEntityDamage);
			}
		}
	}

	private void RemoveEntityEvents(Entity entity)
	{
		if (entity != null)
		{
			if (EventSystem.Instance.HasWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharBeDamage, OnEntityInjury))
			{
				EventSystem.Instance.RemoveWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharBeDamage, OnEntityInjury);
			}
			if (EventSystem.Instance.HasWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharDamage, OnEntityDamage))
			{
				EventSystem.Instance.RemoveWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(entity, EEventName.CharDamage, OnEntityDamage);
			}
		}
	}

	private void OnEntityInjury(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble _)
	{
		int arg = (int)AttributeComp.GetCurrentValue((EAttributeType)2);
		NotifyValueChange?.Invoke(EntityId, (int)Math.Abs(damageResult.Damage), arg, EDamageStatisticsRankType.Injury);
	}

	private void OnEntityDamage(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble _)
	{
		if (damageResult.DamageData.Id != 700020001 && damageResult.DamageData.CalculateType == 0)
		{
			int arg = (int)victim.GetComponent<BaseAttributeComponent>().GetCurrentValue((EAttributeType)2);
			NotifyValueChange?.Invoke(EntityId, (int)Math.Abs(damageResult.Damage), arg, EDamageStatisticsRankType.Damage);
		}
	}

	private void UpdateSlider(float value)
	{
		ValueSprite.SetFillAmount(value);
	}

	private void UpdateOffsetY(int value)
	{
		GetOriginalItem().SetAnchorOffsetY((float)value);
	}
}
