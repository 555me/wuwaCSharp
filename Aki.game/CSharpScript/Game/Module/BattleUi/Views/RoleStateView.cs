using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class RoleStateView : BattleVisibleChildView
{
	private enum EChildComponentType
	{
		RoleHpBar,
		RoleHpNumber,
		RoleLvNumber,
		HpLowBarSprite,
		HpBufferSprite,
		ShieldFrameSprite,
		Niagara,
		RoleHpNumber2,
		RoleHpMask,
		HpAdjustNode,
		HpLockSprite,
		HpAdditionNode,
		VirtualHpSprite
	}

	private const float LOW_HP_PERCENT = 0.2f;

	private BattleUiRoleData? RoleData;

	private int? EntityId;

	private BaseAttributeComponent? AttributeComponent;

	private CharacterShieldComponent? ShieldComponent;

	private CombatValComponent? CombatValComponent;

	private TimerHandle? DelayTimerId;

	private float CurrentBarPercent = -1f;

	private float TargetBarPercent;

	private float SourceBarPercent;

	private float AnimTime = -1f;

	private int BufferAnimLengthInternal;

	private ULGUICanvas? HpMask;

	private FMargin UeMargin;

	private float HpTextWidth;

	private LevelSequencePlayer? ShieldSequence;

	private bool ShieldLastState;

	private float ShieldPercent;

	private MotorcycleShieldItem? MotorcycleShieldItem;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Initialize(object? param = null)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		base.Initialize(param);
		InitChildType(EBattleUiChild.Ignore);
		BufferAnimLengthInternal = ConfigCommonParamById.GetIntConfig("PlayerHPAttenuateBufferSpeed").Value;
		UActorComponent componentByClass = ((UActorComponent)GetItem(8)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		HpMask = (ULGUICanvas?)(object)((componentByClass is ULGUICanvas) ? componentByClass : null);
		HpTextWidth = ((UUIItem)GetText(1)).GetWidth();
		ShieldSequence = new LevelSequencePlayer((UUIItem?)(object)GetSprite(5));
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		Refresh(null);
		if (MotorcycleShieldItem != null)
		{
			MotorcycleShieldItem.ExistShieldChanged = null;
			MotorcycleShieldItem.Destroy();
			MotorcycleShieldItem = null;
		}
	}

	public override void Reset()
	{
		RemoveEvents();
		base.Reset();
	}

	public void Refresh(BattleUiRoleData? roleData)
	{
		if (roleData == null)
		{
			RoleData = null;
			EntityId = null;
			AttributeComponent = null;
			ShieldComponent = null;
			CombatValComponent = null;
			DeactivateRoleState();
			return;
		}
		RoleData = roleData;
		EntityId = roleData.EntityHandle?.Id;
		AttributeComponent = roleData.AttributeComponent;
		EntityHandle? entityHandle = roleData.EntityHandle;
		object shieldComponent;
		if (entityHandle == null)
		{
			shieldComponent = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			shieldComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterShieldComponent>() : null);
		}
		ShieldComponent = (CharacterShieldComponent?)shieldComponent;
		EntityHandle? entityHandle2 = roleData.EntityHandle;
		object combatValComponent;
		if (entityHandle2 == null)
		{
			combatValComponent = null;
		}
		else
		{
			WorldEntity? entity2 = entityHandle2.Entity;
			combatValComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CombatValComponent>() : null);
		}
		CombatValComponent = (CombatValComponent?)combatValComponent;
		RefreshRoleState();
	}

	public bool IsValid()
	{
		return RoleData?.EntityHandle != null;
	}

	public int? GetEntityId()
	{
		return EntityId;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.BattleUiHealthChanged, OnHealthChanged);
		EventSystem.Instance.Add<int>(EEventName.BattleUiShieldChanged, OnShieldChanged);
		EventSystem.Instance.Add<int, float, bool>(EEventName.BattleUiVirtualHpChanged, OnVirtualHpChanged);
		EventSystem.Instance.Add<int>(EEventName.BattleUiLevelChanged, OnLevelChanged);
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnRefreshText);
		EventSystem.Instance.Add<bool>(EEventName.BattleUiMotorcycleStateChanged, OnMotorcycleStateChanged);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiHealthChanged, (Delegate)new Action<int>(OnHealthChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiShieldChanged, (Delegate)new Action<int>(OnShieldChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiVirtualHpChanged, (Delegate)new Action<int, float, bool>(OnVirtualHpChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiLevelChanged, (Delegate)new Action<int>(OnLevelChanged));
		EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnRefreshText));
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleStateChanged, (Delegate)new Action<bool>(OnMotorcycleStateChanged));
	}

	public void Tick(float delta)
	{
		LerpBarPercent(delta);
		MotorcycleShieldItem?.Tick(delta);
	}

	private void DeactivateRoleState()
	{
		if (TimerSystem.Instance.Has(DelayTimerId))
		{
			TimerSystem.Instance.Remove(DelayTimerId);
		}
		StopBarLerpAnimation();
		DelayTimerId = null;
		SetVisible(1, bVisible: false);
	}

	private void LerpBarPercent(float delta)
	{
		if (AnimTime != -1f)
		{
			if (AnimTime >= (float)BufferAnimLengthInternal)
			{
				StopBarLerpAnimation();
			}
			if (!(TargetBarPercent >= SourceBarPercent))
			{
				float num = AnimTime / (float)BufferAnimLengthInternal;
				float barBufferPercent = MathUtils.Instance.Lerp(SourceBarPercent, TargetBarPercent, num);
				SetBarBufferPercent(barBufferPercent);
				AnimTime += delta;
			}
		}
	}

	public void SetNiagaraActive(bool bActive)
	{
		UUINiagara uiNiagara = GetUiNiagara(6);
		((UUIItem)uiNiagara).SetUIActive(bActive);
		if (bActive)
		{
			uiNiagara.SetNiagaraVarFloat("Dissolve", CurrentBarPercent);
			uiNiagara.ActivateSystem(true);
		}
		else
		{
			uiNiagara.DeactivateSystem();
		}
	}

	public void RefreshRoleState()
	{
		if (IsValid())
		{
			StopBarLerpAnimation();
			RefreshHpAndShield();
			RefreshVirtualHp();
			RefreshLevel();
			RefreshMotorcycleShield();
			SetVisible(1, bVisible: true);
		}
	}

	private void OnShieldChanged(int entityId)
	{
		if (entityId == EntityId)
		{
			RefreshHpAndShield(bPlayBarAnimation: true);
		}
	}

	private void OnHealthChanged(int entityId)
	{
		if (entityId == EntityId)
		{
			RefreshHpAndShield(bPlayBarAnimation: true);
			RefreshVirtualHp();
			SetNiagaraActive(bActive: true);
		}
	}

	private void OnVirtualHpChanged(int entityId, float value, bool isDecaying)
	{
		if (entityId == EntityId)
		{
			RefreshVirtualHp();
		}
	}

	private void OnLevelChanged(int entityId)
	{
		if (entityId == EntityId)
		{
			RefreshLevel();
		}
	}

	private void OnRefreshText(string s, string s1)
	{
		RefreshLevel();
		RefreshHpAndShield();
	}

	private void OnMotorcycleStateChanged(bool b)
	{
		RefreshMotorcycleShield();
	}

	public void RefreshHpAndShield(bool bPlayBarAnimation = false)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsValid())
		{
			return;
		}
		BaseAttributeComponent attributeComponent = AttributeComponent;
		if (attributeComponent != null)
		{
			float currentValue = attributeComponent.GetCurrentValue((EAttributeType)3);
			float currentValue2 = attributeComponent.GetCurrentValue((EAttributeType)2);
			float shieldTotal = ShieldComponent.ShieldTotal;
			float num = currentValue / currentValue2;
			float shieldBarPercent = Math.Min(shieldTotal / currentValue2, 1f);
			string text = $"{Math.Ceiling(currentValue)}/{Math.Ceiling(currentValue2)}";
			UeMargin.Right = (0f - (1f - num)) * HpTextWidth;
			HpMask.SetRectClipOffset(UeMargin);
			GetText(1).SetText(text, true);
			GetText(7).SetText(text, true);
			SetHpBarPercent(num);
			SetShieldBarPercent(shieldBarPercent);
			if (bPlayBarAnimation)
			{
				PlayBarAnimation();
			}
			else
			{
				StopBarLerpAnimation();
			}
			CurrentBarPercent = num;
		}
	}

	private void RefreshVirtualHp()
	{
		UUISprite sprite = GetSprite(12);
		if (sprite == null)
		{
			return;
		}
		BaseAttributeComponent attributeComponent = AttributeComponent;
		CombatValComponent combatValComponent = CombatValComponent;
		if (attributeComponent == null || combatValComponent == null)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		float currentValue = attributeComponent.GetCurrentValue((EAttributeType)2);
		float currentValue2 = attributeComponent.GetCurrentValue((EAttributeType)3);
		float value = combatValComponent.GetValue((CombatValType)1);
		float num = ((currentValue > 0f) ? MathUtils.Instance.Clamp((currentValue2 + value) / currentValue, 0f, 1f) : 0f);
		float currentBarPercent = CurrentBarPercent;
		if (num > currentBarPercent && num > 0f)
		{
			sprite.SetFillAmount(num);
			((UUIItem)sprite).SetUIActive(true);
		}
		else
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	private void PlayBarAnimation()
	{
		BaseAttributeComponent attributeComponent = AttributeComponent;
		if (attributeComponent != null)
		{
			float currentValue = attributeComponent.GetCurrentValue((EAttributeType)3);
			float currentValue2 = attributeComponent.GetCurrentValue((EAttributeType)2);
			float num = currentValue / currentValue2;
			float currentBarPercent = CurrentBarPercent;
			if (!(num >= currentBarPercent))
			{
				TargetBarPercent = num;
				SourceBarPercent = currentBarPercent;
				AnimTime = 0f;
			}
		}
	}

	private void SetBarBufferPercent(float percent)
	{
		UUISprite? sprite = GetSprite(4);
		sprite.SetFillAmount(percent);
		((UUIItem)sprite).SetUIActive(true);
	}

	private void StopBarLerpAnimation()
	{
		((UUIItem)GetSprite(4)).SetUIActive(false);
		TargetBarPercent = 0f;
		SourceBarPercent = 0f;
		AnimTime = -1f;
	}

	private void SetHpBarPercent(float percent)
	{
		RefreshHpSpriteVisible(percent);
		UUISprite sprite = GetSprite(3);
		UUISprite sprite2 = GetSprite(0);
		if (((UUIItem)sprite).bIsUIActive)
		{
			sprite.SetFillAmount(percent);
		}
		if (((UUIItem)sprite2).bIsUIActive)
		{
			sprite2.SetFillAmount(percent);
		}
	}

	private void RefreshHpSpriteVisible(float percent)
	{
		UUISprite sprite = GetSprite(3);
		UUISprite sprite2 = GetSprite(0);
		if (percent <= 0.2f)
		{
			((UUIItem)sprite).SetUIActive(true);
			((UUIItem)sprite2).SetUIActive(false);
		}
		else
		{
			((UUIItem)sprite).SetUIActive(false);
			((UUIItem)sprite2).SetUIActive(true);
		}
	}

	private void SetShieldBarPercent(float percent)
	{
		ShieldPercent = percent;
		UUISprite sprite = GetSprite(5);
		MotorcycleShieldItem? motorcycleShieldItem = MotorcycleShieldItem;
		bool flag = (motorcycleShieldItem == null || !motorcycleShieldItem.ExistShield) && percent > 0f;
		((UUIItem)sprite).SetUIActive(flag);
		if (ShieldLastState != flag)
		{
			ShieldLastState = flag;
			if (flag)
			{
				ShieldSequence.PlayLevelSequenceByName("Start");
			}
		}
		if (flag)
		{
			sprite.SetFillAmount(percent);
		}
	}

	private void RefreshLevel()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!IsValid())
		{
			return;
		}
		UUIText text = GetText(2);
		Nullable roleConfig = RoleData.RoleConfig;
		int? num;
		if (!roleConfig.HasValue)
		{
			num = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			num = valueOrDefault.RoleType;
		}
		int? num2 = num;
		if (num2.Value == 2)
		{
			text.SetText(string.Empty, true);
			return;
		}
		BaseAttributeComponent attributeComponent = AttributeComponent;
		if (attributeComponent == null)
		{
			text.SetText(string.Empty, true);
			return;
		}
		int num3 = (int)attributeComponent.GetCurrentValue((EAttributeType)1);
		LguiUtil.Instance.SetLocalTextNew(text, "LevelShowNew", new _003C_003Ez__ReadOnlySingleElementList<object>(num3));
	}

	private void RefreshMotorcycleShield()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (BattleUiModel.Instance.MotorcycleData.IsDriving)
		{
			if (MotorcycleShieldItem == null)
			{
				MotorcycleShieldItem = new MotorcycleShieldItem();
				MotorcycleShieldItem.ExistShieldChanged = ExistShieldChanged;
				MotorcycleShieldItem.CreateThenShowByResourceIdAsync("UiItem_MotorcycleShieldBar", GetRootItem());
			}
		}
		else if (MotorcycleShieldItem != null)
		{
			MotorcycleShieldItem.ExistShieldChanged = null;
			MotorcycleShieldItem.Destroy();
			MotorcycleShieldItem = null;
			ExistShieldChanged();
		}
	}

	private void ExistShieldChanged()
	{
		SetShieldBarPercent(ShieldPercent);
	}
}
