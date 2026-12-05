using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MergeMonsterHeadStateView : BattleChildView
{
	private enum EChildComponentType
	{
		BossLevelText,
		BossNameText,
		RageItem,
		ToughBg,
		RageBar,
		HpShieldBarItem,
		HpBarItem,
		NormalHpBarSprite,
		BarBufferCanvas,
		BarBufferSprite,
		ShieldBarSprite,
		ToughItem,
		MaxHardnessEffect,
		BuffHorizontalItem,
		HpLight,
		HardnessNormal,
		HardnessBreak,
		FallDownItem,
		FallDownBar,
		FallDownBarSign,
		RageReduceLittle,
		HpFlicker,
		RageReduceLargeCanvas,
		RageReduceLarge,
		RageEmpty,
		AnimSmallHit,
		AnimBigHit,
		AnimToughStart,
		AnimToughHit,
		AnimToughFlick,
		AnimToughClose,
		AnimBreak,
		MoraleLevelItem,
		BloodModeIcon,
		WeaknessContainer,
		HpWeaknessNode,
		HpWeaknessSprite1,
		HpWeaknessSprite2,
		HpWeaknessSprite3,
		HpWeaknessEffect,
		AniHpWeaknessFull,
		AniHpWeaknessBreak
	}

	[StaticVariableRuleIgnore]
	private static readonly FName RgbSplitProgress = new FName("RGBSplit_Progress");

	private const float SHOW_VIEW_ANIM_TIME = 667f;

	private const float CLOSE_VIEW_ANIM_TIME = 167f;

	private const int MAX_BUFF_ITEM_COUNT = 12;

	public MergeHeadStateInfo? Info;

	private LevelSequencePlayer? LevelSequencePlayer;

	private VisibleAnimMachine? VisibleMachine;

	private float HitLargePercent;

	private float CurrentBarPercent = 1f;

	private readonly HpBufferStateMachine HpStateMachine = new HpBufferStateMachine();

	private UMaterialParameterCollection? GlobalShaderCollection;

	private float HitEffectCountdown = -1f;

	private float HitEffectDuration;

	private float HpParentWidth;

	private bool IsPlayingHpBarAnim;

	private readonly BuffItemSimpleContainer BuffItemContainer = new BuffItemSimpleContainer();

	private readonly Dictionary<int, List<ULGUIPlayTweenComponent>> TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();

	protected override void OnRegisterComponent()
	{
		int num = 35;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUINiagara));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUISprite));
		num2++;
		span[num2] = (19, typeof(UUINiagara));
		num2++;
		span[num2] = (20, typeof(UUISprite));
		num2++;
		span[num2] = (21, typeof(UUISprite));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUINiagara));
		num2++;
		span[num2] = (24, typeof(UUINiagara));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		ComponentRegisterInfos = list;
		HitEffectDuration = ConfigCommonParamById.GetIntConfig("HitEffectDuration").Value;
	}

	protected override void OnStart()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		InitAllTweenAnim();
		HitLargePercent = (float)ConfigCommonParamById.GetIntConfig("HitLargeBufferPercent").Value / 10000f;
		VisibleMachine = new VisibleAnimMachine();
		VisibleMachine.InitCallback(OnRealVisibleChanged, OnPlayVisibleAnim, OnStopVisibleAnim);
		VisibleMachine.InitVisible(value: false);
		HideInvisibleNode();
		FColor color = FColor.FromHex("ED601BFF");
		((UUIItem)GetText(1)).SetColor(color);
		UUIItem item = GetItem(13);
		item.SetAnchorOffsetY(-15f);
		BuffItemContainer.Init(item, 12);
	}

	private void HideInvisibleNode()
	{
		((UUIItem)GetSprite(10)).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		UUIItem? item = GetItem(32);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		GetItem(34).SetUIActive(false);
		GetItem(35).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		VisibleMachine.Reset();
		VisibleMachine = null;
		BuffItemContainer.ClearAll();
		if (HitEffectCountdown >= 0f)
		{
			PlayHitEffect(0f);
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshInner();
		VisibleMachine.SetVisible(value: true, 667f);
	}

	public void Refresh(MergeHeadStateInfo? info)
	{
		Info = info;
		if (IsShowOrShowing)
		{
			if (info == null)
			{
				StopBarLerpAnimation();
			}
			else
			{
				RefreshInner();
			}
		}
	}

	private void RefreshInner()
	{
		RefreshBossLevel();
		RefreshBossName();
		RefreshHp();
		RefreshBuff();
		RefreshExtraItem();
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		HpParentWidth = GetItem(8).GetParentAsUIItem().GetWidth();
		ResourceSystem.Instance.LoadAsync<UMaterialParameterCollection>("/LGUI/MPC_UIShader.MPC_UIShader", (Action<UMaterialParameterCollection, string>)((UMaterialParameterCollection? collection, string _) =>
		{
			GlobalShaderCollection = collection;
		}), 103, "js_undefined");
	}

	public void OnHealthChanged()
	{
		RefreshHp(bPlayBarAnimation: true);
	}

	public void OnLanguageChange()
	{
		RefreshBossName();
	}

	public void Tick(float delta)
	{
		if (!IsShowOrShowing)
		{
			return;
		}
		if (IsPlayingHpBarAnim)
		{
			float num = HpStateMachine.UpdatePercent(delta);
			if (num < 0f)
			{
				StopBarLerpAnimation();
			}
			else if (num <= 1f)
			{
				SetBarBufferPercent(num);
			}
		}
		if (HitEffectCountdown > HitEffectDuration)
		{
			PlayHitEffect(0f);
			HitEffectCountdown = -1f;
		}
		if (HitEffectCountdown >= 0f)
		{
			HitEffectCountdown += delta;
		}
		BuffItemContainer.Tick(delta);
	}

	private void RefreshHp(bool bPlayBarAnimation = false)
	{
		if (!(Info.TotalHpMax <= 0f))
		{
			float num = Info.TotalHp / Info.TotalHpMax;
			SetHpBarPercent(num);
			if (bPlayBarAnimation)
			{
				PlayBarAnimation(num);
			}
			else
			{
				StopBarLerpAnimation();
			}
			CurrentBarPercent = num;
		}
	}

	private void PlayBarAnimation(float hpPercent)
	{
		if (hpPercent < CurrentBarPercent)
		{
			bool flag = HpStateMachine.IsOriginState();
			HpStateMachine.GetHit(hpPercent, CurrentBarPercent);
			if (flag && !HpStateMachine.IsOriginState())
			{
				SetBarBufferPercent(CurrentBarPercent);
			}
			IsPlayingHpBarAnim = true;
			if (CurrentBarPercent - hpPercent < HitLargePercent)
			{
				PlayTweenAnim(25);
				return;
			}
			PlayTweenAnim(26);
			HitEffectCountdown = 0f;
			PlayHitEffect(1f);
		}
	}

	private void PlayHitEffect(float param)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalShaderCollection != null)
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), GlobalShaderCollection, RgbSplitProgress, param);
		}
	}

	private void StopBarLerpAnimation()
	{
		GetItem(8).SetUIActive(false);
		HpStateMachine.Reset();
		IsPlayingHpBarAnim = false;
	}

	private void SetHpBarPercent(float percent)
	{
		GetSprite(7).SetFillAmount(percent);
	}

	private void SetBarBufferPercent(float percent)
	{
		float num = HpParentWidth * CurrentBarPercent;
		float num2 = HpParentWidth * percent;
		float num3 = num2 - num;
		float num4 = num2 - (HpParentWidth + num3) / 2f;
		UUIItem? item = GetItem(8);
		item.SetAnchorOffsetX(num4);
		item.SetWidth(num3);
		item.SetUIActive(true);
		((UUIItem)GetSprite(9)).SetAnchorOffsetX(0f - num4);
	}

	private void RefreshBossLevel()
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void RefreshBossName()
	{
		string monsterGroupName = Info.MonsterGroupName;
		GetText(1).SetText((!string.IsNullOrEmpty(monsterGroupName)) ? PublicUtil.Instance.GetConfigTextByKey(monsterGroupName) : string.Empty, true);
	}

	private void RefreshBuff()
	{
		IMonsterMergedHpBarSettings? monsterMergedHpBarSettings = Info.MonsterMergedHpBarSettings;
		List<long> list = ((monsterMergedHpBarSettings != null) ? monsterMergedHpBarSettings.DisplayBuffIds : null);
		if (list == null)
		{
			BuffItemContainer.ClearAll();
		}
		else
		{
			BuffItemContainer.RefreshBuff(list);
		}
	}

	private void RefreshExtraItem()
	{
		UUIItem? item = GetItem(32);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void InitAllTweenAnim()
	{
		InitTweenAnim(25);
		InitTweenAnim(26);
	}

	private void InitTweenAnim(int componentType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		TArray<UActorComponent> val = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>(val.Count);
		Enumerator<UActorComponent> enumerator = val.GetEnumerator();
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

	public void HideWithAnim()
	{
		VisibleMachine.SetVisible(value: false, 167f);
	}

	private void OnRealVisibleChanged(bool visible)
	{
		if (!visible)
		{
			Hide();
		}
	}

	private void OnPlayVisibleAnim(bool visible)
	{
		LevelSequencePlayer.PlaySequencePurely(visible ? "ShowView" : "CloseView");
	}

	private void OnStopVisibleAnim(bool visible)
	{
		LevelSequencePlayer.StopCurrentSequence();
	}

	public string GetResourceId()
	{
		return "UiItem_BossState_Prefab";
	}

	static MergeMonsterHeadStateView()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
