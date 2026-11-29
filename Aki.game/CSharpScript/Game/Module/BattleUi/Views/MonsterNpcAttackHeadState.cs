using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MonsterNpcAttackHeadState : HeadStateViewBase
{
	private enum EChildComponentType
	{
		NormalHpBarSprite,
		BarBufferSprite,
		HpLight,
		ShieldBarSprite,
		LevelText,
		DetailItem,
		HpItem,
		HpBarItem,
		BuffHorizontalItem,
		EnergyItem,
		EnergySliderLeft,
		EnergyFullSpriteLeft,
		EnergySliderRight,
		EnergyFullSpriteRight,
		EnergyCenterPoint,
		BrokenItem,
		SlowChargeLeft,
		FastChargeLeft,
		SlowChargeRight,
		FastChargeRight,
		EnergyFullItem,
		EnergyBarItem,
		AnimWarningStart,
		AnimWarningClose,
		AnimWarningBreak,
		AnimWarningReady,
		AnimWarningReadyClose
	}

	private const float SCALE_TOLERATION = 0.003f;

	private const float LERP_ANIM_TIME = 200f;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly BuffItemContainer BuffItemContainer = new BuffItemContainer();

	private readonly MonsterNpcAttackMachine AttackMachine = new MonsterNpcAttackMachine();

	private float HitLargePercent;

	private float HpParentWidth;

	private float EnergyPercent;

	private readonly Dictionary<int, List<ULGUIPlayTweenComponent>> TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();

	protected override void OnRegisterComponent()
	{
		int num = 27;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISliderComponent));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUISliderComponent));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUINiagara));
		num2++;
		span[num2] = (17, typeof(UUINiagara));
		num2++;
		span[num2] = (18, typeof(UUINiagara));
		num2++;
		span[num2] = (19, typeof(UUINiagara));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		ComponentRegisterInfos = list;
		ScaleToleration = 0.003f;
	}

	protected override void ActiveBattleHeadState(HeadStateData headStateData)
	{
		base.ActiveBattleHeadState(headStateData);
		RefreshNeedCorrectionOutside();
		RefreshHpAndShield();
		RefreshLevelText();
		RefreshHeadStateRotation();
		RefreshHeadStateDetail();
		RefreshLevelTextVisible();
		RefreshBuffVisible();
		RefreshBuff();
		RefreshHpColor();
		RefreshSpecialEnergy4(lerp: false);
		RefreshSlowChargeState();
		RefreshFastChargeState();
		RefreshAttackReadyState();
		RefreshAttackBeginState();
		RefreshAttackEndState();
		RefreshAttackBrokenState();
	}

	protected override void OnStart()
	{
		InitAllTweenAnim();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		HitLargePercent = (float)ConfigCommonParamById.GetIntConfig("HitLargeBufferPercent").Value / 10000f;
		HpParentWidth = ((UUIItem)GetSprite(2)).GetParentAsUIItem().GetWidth();
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUINiagara? uiNiagara = GetUiNiagara(16);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(18);
		if (uiNiagara2 != null)
		{
			((UUIItem)uiNiagara2).SetUIActive(false);
		}
		UUINiagara? uiNiagara3 = GetUiNiagara(17);
		if (uiNiagara3 != null)
		{
			((UUIItem)uiNiagara3).SetUIActive(false);
		}
		UUINiagara? uiNiagara4 = GetUiNiagara(19);
		if (uiNiagara4 != null)
		{
			((UUIItem)uiNiagara4).SetUIActive(false);
		}
		BuffItemContainer.Init(GetItem(8), 6, isSmallContainer: true);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
	}

	protected override void ResetBattleHeadState()
	{
		BuffItemContainer.ClearAll();
		base.ResetBattleHeadState();
	}

	protected override string GetResourceId()
	{
		return "UiItem_EnergyBarAogusita";
	}

	public override void OnRefresh(float distance, float scale, float delta)
	{
		base.OnRefresh(distance, scale, delta);
		if (IsActivated)
		{
			RefreshHeadStateDetail();
			RefreshLevelTextVisible();
			RefreshBuffVisible();
			TickBuffItem(delta);
			LerpAttackPercent(delta);
		}
	}

	protected override void OnAddOrRemoveBuff(int entityId, in GameplayCue cueConfig, bool isAdd, int handleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (HeadStateData.GetEntityId() == entityId)
		{
			if (isAdd)
			{
				BuffItemContainer.AddBuffByCue(cueConfig, handleId, playAnim: true);
			}
			else
			{
				BuffItemContainer.RemoveBuffByCue(in cueConfig, handleId, playAnim: true);
			}
		}
	}

	private void RefreshBuff()
	{
		if (HeadStateData == null)
		{
			BuffItemContainer.ClearAll();
			return;
		}
		EntityHandle handle = CharacterModel.Instance.GetHandle(HeadStateData.GetEntityId());
		BuffItemContainer.RefreshBuff(handle);
	}

	private void RefreshHeadStateDetail()
	{
		bool uIActive = IsDetailVisible();
		GetItem(5).SetUIActive(uIActive);
	}

	private void RefreshLevelTextVisible()
	{
		bool uIActive = IsLevelTextVisible();
		((UUIItem)GetText(4)).SetUIActive(uIActive);
	}

	private void RefreshBuffVisible()
	{
		bool uIActive = IsBuffVisible();
		GetItem(8).SetUIActive(uIActive);
	}

	private void TickBuffItem(float delta)
	{
		if (IsBuffVisible())
		{
			BuffItemContainer.Tick(delta);
		}
	}

	private void LerpAttackPercent(float delta)
	{
		AttackMachine.UpdatePercent(delta);
		if (AttackMachine.HasUpdate())
		{
			RefreshEnergyBar(AttackMachine.CurrentPercent);
		}
	}

	private void RefreshNeedCorrectionOutside()
	{
		if (HeadStateData.ActorComponent is CharacterActorComponent characterActorComponent && characterActorComponent.HalfHeight > HeadStateData.CommonParam.OutMonsterHalfHeight)
		{
			NeedCorrectionOutside = true;
		}
	}

	public void RefreshHpAndShield(bool bPlayBarAnimation = false)
	{
		var (num, shieldBarPercent) = GetHpAndShieldPercent();
		SetHpBarPercent(num);
		SetShieldBarPercent(shieldBarPercent);
		if (bPlayBarAnimation)
		{
			if (num < CurrentBarPercent)
			{
				_ = CurrentBarPercent - num;
				_ = HitLargePercent;
			}
			PlayBarAnimation(num);
		}
		else
		{
			StopBarLerpAnimation();
		}
	}

	protected override void OnBeginBarAnimation(float hpPercent)
	{
		SetBarBufferPercent(hpPercent);
	}

	protected override void StopBarLerpAnimation()
	{
		base.StopBarLerpAnimation();
		((UUIItem)GetSprite(1)).SetUIActive(false);
	}

	protected override void OnLerpBarBufferPercent(float percent)
	{
		SetBarBufferPercent(percent);
	}

	private void SetHpBarPercent(float percent)
	{
		GetSprite(0).SetFillAmount(percent);
	}

	private void SetBarBufferPercent(float percent)
	{
		UUISprite? sprite = GetSprite(1);
		sprite.SetFillAmount(percent);
		((UUIItem)sprite).SetUIActive(true);
		UUISprite? sprite2 = GetSprite(2);
		((UUIItem)sprite2).SetStretchLeft(HpParentWidth * CurrentBarPercent - 2f);
		((UUIItem)sprite2).SetStretchRight(HpParentWidth * (1f - percent) - 2f);
	}

	private void SetShieldBarPercent(float percent)
	{
		UUISprite sprite = GetSprite(3);
		if (percent > 0f)
		{
			sprite.SetFillAmount(percent);
			((UUIItem)sprite).SetUIActive(true);
		}
		else
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	protected override void BindCallback()
	{
		base.BindCallback();
		if (HeadStateData != null)
		{
			MonsterNpcAttackHeadStateData monsterNpcAttackHeadStateData = (MonsterNpcAttackHeadStateData)HeadStateData;
			monsterNpcAttackHeadStateData.BindOnSpecialEnergy4Changed(OnSpecialEnergy4Changed);
			monsterNpcAttackHeadStateData.BindOnSlowChargeStateChanged(OnSlowChargeStateChanged);
			monsterNpcAttackHeadStateData.BindOnFastChargeStateChanged(OnFastChargeStateChanged);
			monsterNpcAttackHeadStateData.BindOnAttackReadyStateChanged(OnAttackReadyStateChanged);
			monsterNpcAttackHeadStateData.BindOnAttackBeginStateChanged(OnAttackBeginStateChanged);
			monsterNpcAttackHeadStateData.BindOnAttackEndStateChanged(OnAttackEndStateChanged);
			monsterNpcAttackHeadStateData.BindOnAttackBrokenStateChanged(OnAttackBrokenStateChanged);
		}
	}

	protected override void OnShieldChanged(float shield)
	{
		RefreshHpAndShield(bPlayBarAnimation: true);
	}

	protected override void OnLevelChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshLevelText();
	}

	protected override void OnRoleLevelChange(int configId, int exp, int level)
	{
		RefreshLevelText();
	}

	protected override void OnChangeTeam()
	{
		RefreshLevelText();
	}

	protected override void OnHealthChanged()
	{
		RefreshHpAndShield(bPlayBarAnimation: true);
	}

	private void OnSpecialEnergy4Changed(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshSpecialEnergy4(lerp: true);
	}

	private void OnSlowChargeStateChanged(int tagId, bool bTagExists)
	{
		RefreshSlowChargeState(bTagExists);
	}

	private void OnFastChargeStateChanged(int tagId, bool bTagExists)
	{
		RefreshFastChargeState(bTagExists);
	}

	private void OnAttackReadyStateChanged(int tagId, bool bTagExists)
	{
		RefreshAttackReadyState(bTagExists);
	}

	private void OnAttackBeginStateChanged(int tagId, bool bTagExists)
	{
		RefreshAttackBeginState(bTagExists);
	}

	private void OnAttackEndStateChanged(int tagId, bool bTagExists)
	{
		RefreshAttackEndState(bTagExists);
	}

	private void OnAttackBrokenStateChanged(int tagId, bool bTagExists)
	{
		RefreshAttackBrokenState(bTagExists);
	}

	private void RefreshLevelText()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (HeadStateData != null)
		{
			int level = GetLevel();
			UUIText text = GetText(4);
			string threadColor = BattleUiConfig.Instance.GetThreadColor(level, HeadStateData.Camp);
			((UUIItem)text).SetColor(FColor.FromHex(threadColor));
			LguiUtil.Instance.SetLocalText(text, "LevelShow", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
		}
	}

	protected override void RefreshOnCampChanged()
	{
		RefreshLevelText();
		RefreshHpColor();
	}

	private void RefreshHpColor()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		string hpColor = GetHpColor();
		if (!string.IsNullOrEmpty(hpColor))
		{
			FColor color = FColor.FromHex(hpColor);
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(color);
			}
		}
	}

	private void RefreshEnergyBar(float percent)
	{
		if (percent <= 0f)
		{
			UUIItem? item = GetItem(21);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(21);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUISliderComponent? slider = GetSlider(10);
		if (slider != null)
		{
			slider.SetValue(percent, true);
		}
		UUISliderComponent? slider2 = GetSlider(12);
		if (slider2 != null)
		{
			slider2.SetValue(percent, true);
		}
		if (EnergyPercent >= 1f)
		{
			UUINiagara? uiNiagara = GetUiNiagara(16);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(false);
			}
			UUINiagara? uiNiagara2 = GetUiNiagara(18);
			if (uiNiagara2 != null)
			{
				((UUIItem)uiNiagara2).SetUIActive(false);
			}
			UUINiagara? uiNiagara3 = GetUiNiagara(17);
			if (uiNiagara3 != null)
			{
				((UUIItem)uiNiagara3).SetUIActive(false);
			}
			UUINiagara? uiNiagara4 = GetUiNiagara(19);
			if (uiNiagara4 != null)
			{
				((UUIItem)uiNiagara4).SetUIActive(false);
			}
		}
	}

	private void RefreshSpecialEnergy4(bool lerp)
	{
		float attributeCurrentValueById = HeadStateData.GetAttributeCurrentValueById((EAttributeType)68);
		float attributeCurrentValueById2 = HeadStateData.GetAttributeCurrentValueById((EAttributeType)67);
		float num = ((attributeCurrentValueById2 == 0f) ? 0f : (attributeCurrentValueById / attributeCurrentValueById2));
		if (num != EnergyPercent)
		{
			EnergyPercent = num;
			AttackMachine.SetTargetPercent(num, lerp ? 200f : 0f);
		}
	}

	private void RefreshSlowChargeState(bool? isInState = null)
	{
		if (isInState ?? HeadStateData.ContainsTagById(GameplayTagDefine.EGameplayTagId["怪物.角色怪.未出手状态_慢充"]))
		{
			if (!IsFullEnergy())
			{
				UUINiagara? uiNiagara = GetUiNiagara(16);
				if (uiNiagara != null)
				{
					((UUIItem)uiNiagara).SetUIActive(true);
				}
				UUINiagara? uiNiagara2 = GetUiNiagara(18);
				if (uiNiagara2 != null)
				{
					((UUIItem)uiNiagara2).SetUIActive(true);
				}
			}
		}
		else
		{
			UUINiagara? uiNiagara3 = GetUiNiagara(16);
			if (uiNiagara3 != null)
			{
				((UUIItem)uiNiagara3).SetUIActive(false);
			}
			UUINiagara? uiNiagara4 = GetUiNiagara(18);
			if (uiNiagara4 != null)
			{
				((UUIItem)uiNiagara4).SetUIActive(false);
			}
		}
	}

	private void RefreshFastChargeState(bool? isInState = null)
	{
		if (isInState ?? HeadStateData.ContainsTagById(GameplayTagDefine.EGameplayTagId["怪物.角色怪.未出手状态_快充"]))
		{
			if (!IsFullEnergy())
			{
				UUINiagara? uiNiagara = GetUiNiagara(17);
				if (uiNiagara != null)
				{
					((UUIItem)uiNiagara).SetUIActive(true);
				}
				UUINiagara? uiNiagara2 = GetUiNiagara(19);
				if (uiNiagara2 != null)
				{
					((UUIItem)uiNiagara2).SetUIActive(true);
				}
			}
		}
		else
		{
			UUINiagara? uiNiagara3 = GetUiNiagara(17);
			if (uiNiagara3 != null)
			{
				((UUIItem)uiNiagara3).SetUIActive(false);
			}
			UUINiagara? uiNiagara4 = GetUiNiagara(19);
			if (uiNiagara4 != null)
			{
				((UUIItem)uiNiagara4).SetUIActive(false);
			}
		}
	}

	private void RefreshAttackReadyState(bool? isInState = null)
	{
		bool flag = isInState ?? HeadStateData.ContainsTagById(GameplayTagDefine.EGameplayTagId["怪物.角色怪.准备状态"]);
		UUIItem? item = GetItem(20);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			PlayTweenAnim(25);
			return;
		}
		StopTweenAnim(25);
		PlayTweenAnim(26);
	}

	private void RefreshAttackBeginState(bool? isInState = null)
	{
		if (isInState ?? HeadStateData.ContainsTagById(GameplayTagDefine.EGameplayTagId["怪物.角色怪.出手状态"]))
		{
			PlayTweenAnim(22);
		}
		else
		{
			StopTweenAnim(22);
		}
	}

	private void RefreshAttackEndState(bool? isInState = null)
	{
		if (isInState ?? HeadStateData.ContainsTagById(GameplayTagDefine.EGameplayTagId["怪物.角色怪.出手状态退出_弱"]))
		{
			PlayTweenAnim(23);
		}
		else
		{
			StopTweenAnim(23);
		}
	}

	private void RefreshAttackBrokenState(bool? isInState = null)
	{
		if (isInState ?? HeadStateData.ContainsTagById(GameplayTagDefine.EGameplayTagId["怪物.角色怪.出手状态退出_强"]))
		{
			PlayTweenAnim(24);
		}
		else
		{
			StopTweenAnim(24);
		}
	}

	private bool IsFullEnergy()
	{
		return EnergyPercent >= 1f;
	}

	private void InitAllTweenAnim()
	{
		InitTweenAnim(22);
		InitTweenAnim(23);
		InitTweenAnim(24);
		InitTweenAnim(25);
		InitTweenAnim(26);
	}

	private void InitTweenAnim(int componentType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>();
		Enumerator<UActorComponent> enumerator = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UActorComponent current = enumerator.Current;
				list.Add((ULGUIPlayTweenComponent)current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		TweenAnimMap[componentType] = list;
	}

	private void PlayTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Play();
		}
	}

	private void StopTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Stop();
		}
	}
}
