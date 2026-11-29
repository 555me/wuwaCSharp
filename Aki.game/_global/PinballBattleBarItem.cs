using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PinballBattleBarItem : UiPanelBase, IStaticVariableResetter
{
	private static EKSC_AttrType CurBarChargeType;

	private static EKSC_AttrType MaxBarChargeType;

	private static int[]? LevelCompList;

	private int CurLevel = -1;

	private UKSC_AttrSet? OwnerAttrSet;

	private readonly List<float> BarLevelChargeRequestList = new List<float>();

	private FOnKSCAttrChange? DelegateAttrChange;

	private FOnKSCAttrChange? DelegateMaxAttrChange;

	static PinballBattleBarItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		CurBarChargeType = (EKSC_AttrType)80;
		MaxBarChargeType = (EKSC_AttrType)81;
		LevelCompList = new int[4] { 0, 1, 2, 3 };
	}

	public static void ResetStaticDefaultValue()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CurBarChargeType = (EKSC_AttrType)0;
		MaxBarChargeType = (EKSC_AttrType)0;
		LevelCompList = null;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TryBindTeamEntity();
		EventSystem.Instance.Add<int>(EEventName.OnPinballEntityCreated, OnEntityCreated);
	}

	protected override void OnBeforeDestroy()
	{
		UnBindAttrDelegate();
		EventSystem.Instance.Remove(EEventName.OnPinballEntityCreated, (Delegate)new Action<int>(OnEntityCreated));
	}

	private void OnEntityCreated(int entityId)
	{
		if (entityId == 10001)
		{
			TryBindTeamEntity();
		}
	}

	private void TryBindTeamEntity()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		AKSC_Shape2D_Entity_TeamPlayer kscTeamPlayer = (KuroSimpleCombatController.Instance.CurSubController as PinballBattleSubController).KscTeamPlayer;
		if (kscTeamPlayer == null)
		{
			return;
		}
		UKSC_SkillComp skillComp_ = ((AKSC_Entity)kscTeamPlayer).SkillComp_;
		int? num;
		if (skillComp_ == null)
		{
			num = null;
		}
		else
		{
			UKSC_AttrSet attrSet_ = skillComp_.AttrSet_;
			if (attrSet_ == null)
			{
				num = null;
			}
			else
			{
				TMap<EKSC_AttrType, int> attrs_ = attrSet_.Attrs_;
				num = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, MaxBarChargeType) : ((int?)null));
			}
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		int num3 = 3;
		List<float> list = new List<float>();
		for (int i = 0; i <= num3; i++)
		{
			list.Add(i * valueOrDefault / num3);
		}
		Init((AKSC_Entity)(object)kscTeamPlayer, list);
	}

	public void Init(AKSC_Entity kscEntity, List<float> barLevelChargeRequestList)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		BarLevelChargeRequestList.Clear();
		foreach (float barLevelChargeRequest in barLevelChargeRequestList)
		{
			BarLevelChargeRequestList.Add(barLevelChargeRequest);
		}
		UKSC_SkillComp skillComp = kscEntity.GetSkillComp();
		UKSC_AttrSet val = ((skillComp != null) ? skillComp.AttrSet_ : null);
		if (val != null)
		{
			TMap<EKSC_AttrType, int> attrs_ = val.Attrs_;
			int valueOrDefault = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, CurBarChargeType) : ((int?)null)).GetValueOrDefault();
			GetBarLevelAndPercent(valueOrDefault, out var curLevel, out var percentToNextLevel);
			SetProgress(curLevel, percentToNextLevel);
			BindAttrDelegate(val);
		}
	}

	public void BindAttrDelegate(UKSC_AttrSet attrSet)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		UnBindAttrDelegate();
		DelegateAttrChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnBarChargeChange));
		DelegateMaxAttrChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnBarMaxChargeChange));
		attrSet.AssignAttrListen(CurBarChargeType, ref DelegateAttrChange);
		attrSet.AssignAttrListen(MaxBarChargeType, ref DelegateMaxAttrChange);
		OwnerAttrSet = attrSet;
	}

	public void UnBindAttrDelegate()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerAttrSet != null)
		{
			if (DelegateAttrChange != null)
			{
				OwnerAttrSet.RemoveAttrListen(CurBarChargeType, ref DelegateAttrChange);
			}
			if (DelegateMaxAttrChange != null)
			{
				OwnerAttrSet.RemoveAttrListen(MaxBarChargeType, ref DelegateMaxAttrChange);
			}
			DelegateAttrChange = null;
			DelegateMaxAttrChange = null;
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnBarChargeChange));
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnBarMaxChargeChange));
			OwnerAttrSet = null;
		}
	}

	private void OnBarChargeChange(EKSC_AttrType attrType, int value)
	{
		UpdateBarChargeDisplay();
	}

	private void OnBarMaxChargeChange(EKSC_AttrType attrType, int value)
	{
		UpdateBarChargeDisplay();
	}

	private void UpdateBarChargeDisplay()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerAttrSet != null)
		{
			TMap<EKSC_AttrType, int> attrs_ = OwnerAttrSet.Attrs_;
			int valueOrDefault = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, CurBarChargeType) : ((int?)null)).GetValueOrDefault();
			GetBarLevelAndPercent(valueOrDefault, out var curLevel, out var percentToNextLevel);
			SetProgress(curLevel, percentToNextLevel);
		}
	}

	private void SetProgress(int curLevel, float percent)
	{
		if (CurLevel != -1 && CurLevel != curLevel)
		{
			ClearPreviousProgress();
		}
		CurLevel = curLevel;
		SetLevelFillAmount(curLevel, 1f);
		if (curLevel < GetMaxBarLevel())
		{
			SetLevelFillAmount(curLevel + 1, percent);
		}
	}

	private void ClearPreviousProgress()
	{
		SetLevelFillAmount(CurLevel, 0f);
		if (CurLevel < GetMaxBarLevel())
		{
			SetLevelFillAmount(CurLevel + 1, 0f);
		}
	}

	private void SetLevelFillAmount(int level, float amount)
	{
		if (level >= 0 && level < LevelCompList.Length)
		{
			UUITexture? texture = GetTexture(LevelCompList[level]);
			if (texture != null)
			{
				texture.SetFillAmount(amount);
			}
		}
	}

	private int GetMaxBarLevel()
	{
		return BarLevelChargeRequestList.Count;
	}

	public void GetBarLevelAndPercent(float newValue, out int curLevel, out float percentToNextLevel)
	{
		curLevel = 0;
		foreach (float barLevelChargeRequest in BarLevelChargeRequestList)
		{
			if (newValue >= barLevelChargeRequest)
			{
				curLevel++;
				continue;
			}
			break;
		}
		curLevel = Math.Min(curLevel, GetMaxBarLevel());
		percentToNextLevel = 0f;
		if (curLevel < GetMaxBarLevel() && curLevel < BarLevelChargeRequestList.Count)
		{
			float num = ((curLevel > 0) ? BarLevelChargeRequestList[curLevel - 1] : 0f);
			float num2 = BarLevelChargeRequestList[curLevel];
			float num3 = newValue - num;
			float num4 = num2 - num;
			percentToNextLevel = ((num4 > 0f) ? (num3 / num4) : 0f);
		}
	}
}
