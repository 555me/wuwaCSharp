using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class ConcertoResponseItem : BattleVisibleChildView
{
	private enum EChildType
	{
		ResponseBarSprite,
		ElementTexture
	}

	private BattleUiRoleData? RoleData;

	private int? EntityId;

	private BaseTagComponent? GameplayTagComponent;

	private Nullable ElementConfig;

	private EElementType? ElementType;

	private int HandleId;

	private BattleSkillExtraEffectItem? ExtraEffectComponent;

	private ESkillButtonExtraEffect EffectType;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.Ignore);
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		Refresh(null);
	}

	public override void Reset()
	{
		RemoveEvents();
		if (ExtraEffectComponent != null)
		{
			ExtraEffectComponent.Stop();
			ExtraEffectComponent.Destroy();
			ExtraEffectComponent = null;
		}
		base.Reset();
	}

	public void Refresh(BattleUiRoleData? roleData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (roleData != null)
		{
			ref Nullable roleConfig = ref roleData.RoleConfig;
			if (roleConfig.HasValue)
			{
				RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
				if (valueOrDefault.RoleType == 2)
				{
					goto IL_0027;
				}
			}
			RoleData = roleData;
			EntityId = roleData.EntityHandle?.Id;
			GameplayTagComponent = RoleData.GameplayTagComponent;
			ElementConfig = RoleData.ElementConfig;
			if (HandleId != 0)
			{
				ResourceSystem.Instance.CancelAsyncLoad(HandleId);
				HandleId = 0;
			}
			SetElementStyle(RoleData.ElementType.Value);
			UpdateElementBar();
			RefreshVisible();
			return;
		}
		goto IL_0027;
		IL_0027:
		RoleData = null;
		EntityId = null;
		GameplayTagComponent = null;
		ElementType = null;
		ElementConfig = null;
		SetVisible(1, bVisible: false);
	}

	public int? GetEntityId()
	{
		return EntityId;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.BattleUiElementEnergyChanged, OnElementEnergyChanged);
		EventSystem.Instance.Add<int, int, bool>(EEventName.BattleUiElementHideTagChanged, OnHideTagChanged);
		EventSystem.Instance.Add<ESkillButtonExtraEffect, float>(EEventName.BattleUiConcertoExtraEffectRefresh, OnExtraEffectRefresh);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiElementEnergyChanged, (Delegate)new Action<int>(OnElementEnergyChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiElementHideTagChanged, (Delegate)new Action<int, int, bool>(OnHideTagChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiConcertoExtraEffectRefresh, (Delegate)new Action<ESkillButtonExtraEffect, float>(OnExtraEffectRefresh));
	}

	private void OnElementEnergyChanged(int entityId)
	{
		if (entityId == EntityId)
		{
			UpdateElementBar();
		}
	}

	private void OnHideTagChanged(int entityId, int tagId, bool tagExist)
	{
		if (entityId == EntityId)
		{
			RefreshVisible();
		}
	}

	public void RefreshVisible()
	{
		if (RoleData == null)
		{
			return;
		}
		if (!FunctionModel.Instance.IsOpen(10036))
		{
			SetVisible(1, bVisible: false);
			return;
		}
		int[] hideElementTagList = BattleUiRoleData.HideElementTagList;
		foreach (int tagId in hideElementTagList)
		{
			if (GameplayTagComponent.HasTag(tagId))
			{
				SetVisible(1, bVisible: false);
				return;
			}
		}
		SetVisible(1, bVisible: true);
	}

	private void OnExtraEffectRefresh(ESkillButtonExtraEffect effectType, float duration)
	{
		RefreshExtraEffect(effectType, duration);
	}

	public void RefreshExtraEffect(ESkillButtonExtraEffect effectType, float duration)
	{
		if (effectType == ESkillButtonExtraEffect.None)
		{
			if (ExtraEffectComponent != null)
			{
				ExtraEffectComponent.SetComponentActive(visibility: false);
			}
			return;
		}
		if (ExtraEffectComponent != null)
		{
			if (ExtraEffectComponent.GetEffectType() == EffectType)
			{
				ExtraEffectComponent.SetComponentActive(visibility: true);
				ExtraEffectComponent.Refresh(duration);
				return;
			}
			ExtraEffectComponent.Destroy();
			ExtraEffectComponent = null;
		}
		EffectType = effectType;
		if (effectType == ESkillButtonExtraEffect.Rhythm)
		{
			ExtraEffectComponent = new BattleSkillExtraEffectRhythmItem();
			ExtraEffectComponent.Init(RootItem);
			ExtraEffectComponent.SetComponentActive(visibility: true);
			ExtraEffectComponent.Refresh(duration);
		}
		ExtraEffectComponent?.SetEffectType(effectType);
	}

	private void SetElementStyle(EElementType elementType)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (ElementType != elementType)
		{
			ElementInfo value = ElementConfig.Value;
			string icon = value.Icon5;
			UUITexture texture = GetTexture(1);
			UUISprite? sprite = GetSprite(0);
			SetElementIcon(icon, texture, (int)elementType);
			((UUIItem)texture).SetColor(RoleData.ElementColor.Value);
			((UUIItem)sprite).SetColor(RoleData.ElementColor.Value);
			ElementType = elementType;
		}
	}

	private void UpdateElementBar()
	{
		GetSprite(0).SetFillAmount(GetElementPercent());
	}

	public float GetElementPercent()
	{
		if (RoleData == null)
		{
			return 0f;
		}
		return RoleData.GetElementAttributePercent();
	}
}
