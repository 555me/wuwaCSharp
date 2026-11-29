using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeLevelTabItem : GridProxyAbstract<FlagChallengeLevelData>
{
	private FlagChallengeLevelData Data;

	private Action<int>? ToggleCallback;

	private Func<int, bool>? CanExecuteCallback;

	private bool IsInitRedDot;

	protected TimerHandle? TimerHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIText)),
			(7, typeof(UUIArtText)),
			(8, typeof(UUISprite)),
			(9, typeof(UUISprite)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		extendToggle.OnUndeterminedClicked.Add((Action)OnUndeterminedClicked);
		EventSystem.Instance.Add(EEventName.OnFlagChallengeUpdateLevelData, (Action)OnLevelDataUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		if (IsInitRedDot && Data != null)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotFlagChallengeActivityLevelNewlyUnlocked, GetItem(10), Data.Id);
			IsInitRedDot = false;
		}
		RemoveTimer();
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeUpdateLevelData, (Action)OnLevelDataUpdate);
	}

	public override void Refresh(FlagChallengeLevelData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshView(isSelected);
	}

	public override object GetKey(FlagChallengeLevelData data, int displayIndex)
	{
		return data.Id;
	}

	private void RefreshView(bool isSelected)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		RemoveTimer();
		if (!IsInitRedDot)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotFlagChallengeActivityLevelNewlyUnlocked, GetItem(10), null, Data.Id);
			IsInitRedDot = true;
		}
		UUIArtText artText = GetArtText(7);
		UUISprite sprite = GetSprite(9);
		if (Data.IsHiddenLevel())
		{
			((UUIItem)sprite).SetUIActive(true);
			((UUIItem)artText).SetUIActive(false);
		}
		else
		{
			((UUIItem)sprite).SetUIActive(false);
			((UUIItem)artText).SetUIActive(true);
			artText.SetText(Data.Index.ToString().PadLeft(2, '0'));
		}
		((UUIItem)GetSprite(8)).SetUIActive(Data.IsCompleted());
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		bool flag = Data.IsLocked();
		GetItem(11).SetUIActive(flag);
		bool flag2 = flag;
		Nullable val = ((UUIItem)artText).changeColor;
		((UUIItem)artText).SetChangeColor(flag2, ref val);
		if (flag)
		{
			extendToggle.SetToggleStateForce((EToggleState)2, false, false, false);
			UUISprite sprite2 = GetSprite(5);
			UUIText text = GetText(6);
			if (!Data.IsReachUnlockTime())
			{
				SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath("SP_IconMorale3"), sprite2, setSize: false);
				string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat7(Data.GetRemainTime() * 0.0010000000474974513).CountDownText;
				text.SetText(countDownText, true);
				AddTimer();
			}
			else
			{
				SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath("SP_IconMorale4"), sprite2, setSize: false);
				text.SetText(Data.GetUnlockLevel().ToString(), true);
			}
		}
		else
		{
			SetToggleState(isSelected);
		}
		UUITexture texture = GetTexture(1);
		((UUIItem)texture).SetUIActive(!flag);
		if (FlagChallengeDefine.Instance.flagChallengeStyleRes.TryGetValue(Data.GetUiStyle(), out Dictionary<string, string> value))
		{
			SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(value["LevelTabItemNormal"]), texture);
			SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(value["LevelTabItemHover"]), GetTexture(2));
			SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(value["LevelTabItemSelect"]), GetTexture(4));
		}
	}

	private void AddTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			RefreshRemainTime();
		}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void RefreshRemainTime()
	{
		double remainTime = Data.GetRemainTime();
		if (remainTime <= 0.0)
		{
			RefreshView(isSelected: false);
			return;
		}
		string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat7(remainTime * 0.0010000000474974513).CountDownText;
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(countDownText, true);
		}
	}

	public void SetToggleState(bool state, bool fireEvent = false)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (state)
		{
			int id = Data.Id;
			int levelActivityId = FlagChallengeUtils.GetLevelActivityId(id);
			FlagChallengeData flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(levelActivityId);
			if (flagChallengeData.IsLevelNewlyUnlocked(id))
			{
				flagChallengeData.SetLevelNewlyUnlocked(id, value: false);
			}
		}
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, fireEvent, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false, fireEvent);
	}

	public void SetToggleCallback(Action<int> cb)
	{
		ToggleCallback = cb;
	}

	public void SetCanExecuteCallback(Func<int, bool> cb)
	{
		CanExecuteCallback = cb;
	}

	private void OnClickToggle(EToggleState state)
	{
		ToggleCallback?.Invoke(Data.Id);
	}

	private bool OnCanExecuteChange()
	{
		if (Data.IsLocked())
		{
			return false;
		}
		return CanExecuteCallback?.Invoke(Data.Id) ?? true;
	}

	private void OnUndeterminedClicked()
	{
		if (Data.IsLocked())
		{
			if (!Data.IsReachUnlockTime())
			{
				string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat7(Data.GetRemainTime() * 0.0010000000474974513).CountDownText;
				ScrollingTipsController.Instance.ShowTipsByTextId("Morale_32_Main_LvLocked_Tips", countDownText);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Morale_32_Main_TimeLocked_Tips", Data.GetUnlockLevel());
			}
		}
	}

	private void OnLevelDataUpdate()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (Data != null)
		{
			UUIExtendToggle extendToggle = GetExtendToggle(0);
			RefreshView((int)extendToggle.GetToggleState() == 1);
		}
	}
}
