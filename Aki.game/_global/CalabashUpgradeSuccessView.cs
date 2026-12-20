using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CalabashUpgradeSuccessView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum ECalabashUpgradeSuccessDefine
	{
		PreLevelTxt,
		TxtExp,
		BarExp,
		CurLevelTxt,
		LevelDesc,
		PanelExp,
		PanelLevel,
		LevelUpItem
	}

	private bool IsLevelUp;

	private bool IsExpUp;

	private bool IsOverLevel;

	private float ShowingExp;

	private float PreMaxExp;

	private float TargetExp;

	private float CurMaxExp;

	private float AddExp;

	private TimerHandle? AnimTimer;

	private readonly int AnimeTime = ConfigCommonParamById.GetIntConfig("ExpDisplayTime").Value;

	private readonly int CloseTime = ConfigCommonParamById.GetIntConfig("ExpDisplayCloseTime").Value;

	private bool IsOverLoop
	{
		get
		{
			if (IsLevelUp)
			{
				return ShowingExp >= PreMaxExp;
			}
			return false;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		ICalabashUpgradeSuccessViedData calabashUpgradeSuccessViedData = OpenParam as ICalabashUpgradeSuccessViedData;
		IsLevelUp = calabashUpgradeSuccessViedData.CurLevel > calabashUpgradeSuccessViedData.PreLevel;
		IsExpUp = calabashUpgradeSuccessViedData.AddExp;
		IsOverLevel = false;
		GetItem(6).SetUIActive(!IsExpUp);
		GetItem(5).SetUIActive(IsExpUp);
		if (IsLevelUp)
		{
			GetText(3).SetText(calabashUpgradeSuccessViedData.CurLevel.ToString(), true);
			Nullable calabashConfigByLevel = CalabashConfig.Instance.GetCalabashConfigByLevel(calabashUpgradeSuccessViedData.CurLevel);
			if (calabashConfigByLevel.HasValue)
			{
				CalabashLevel value = calabashConfigByLevel.Value;
				if (!StringUtils.IsEmpty(value.LevelUpDescription))
				{
					GetItem(7).SetUIActive(true);
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = GetText(4);
					value = calabashConfigByLevel.Value;
					instance.SetLocalTextNew(text, value.LevelUpDescription);
					goto IL_00f1;
				}
			}
			GetItem(7).SetUIActive(false);
		}
		goto IL_00f1;
		IL_00f1:
		if (IsExpUp)
		{
			GetText(0).SetText(calabashUpgradeSuccessViedData.PreLevel.ToString(), true);
			ShowingExp = calabashUpgradeSuccessViedData.PreExp;
			PreMaxExp = CalabashModel.Instance.GetMaxExpByLevel(calabashUpgradeSuccessViedData.PreLevel);
			CurMaxExp = CalabashModel.Instance.GetMaxExpByLevel(calabashUpgradeSuccessViedData.CurLevel);
			TargetExp = (IsLevelUp ? ((float)calabashUpgradeSuccessViedData.CurExp + PreMaxExp) : ((float)calabashUpgradeSuccessViedData.CurExp));
			AddExp = (TargetExp - ShowingExp) / (float)AnimeTime;
			RefreshExp();
		}
		UiViewSequence.AddSequenceFinishEvent("LevelUp", (string _) =>
		{
			RemoveTimer();
			CloseMe();
		});
	}

	private void RefreshExp()
	{
		if (IsDestroyOrDestroying)
		{
			return;
		}
		float num = (IsOverLoop ? (ShowingExp - PreMaxExp) : ShowingExp);
		float num2 = (IsOverLoop ? CurMaxExp : PreMaxExp);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{Math.Round(num)}/{num2}", true);
		}
		if (num2 > 0f)
		{
			UUISprite? sprite = GetSprite(2);
			if (sprite != null)
			{
				sprite.SetFillAmount(num / num2);
			}
		}
		if (AnimTimer != null && num > num2 && !IsOverLevel)
		{
			IsOverLevel = true;
			UiViewSequence?.PlaySequence("Stuck");
		}
	}

	private void RemoveTimer()
	{
		if (AnimTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(AnimTimer);
			AnimTimer = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTimer();
	}

	protected override void OnAfterPlayStartSequence()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (IsExpUp)
		{
			AnimTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)BarExpAnime, 20f, 1f, (Stat)null, (string)null, true);
			return;
		}
		AnimTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RemoveTimer();
			CloseMe();
		}), (float)CloseTime, (Stat)null, (string)null, true, 1f);
	}

	private void BarExpAnime(float delta)
	{
		if (IsDestroyOrDestroying)
		{
			RemoveTimer();
			return;
		}
		ShowingExp += AddExp * delta;
		if (ShowingExp >= TargetExp)
		{
			ShowingExp = TargetExp;
			RemoveTimer();
			RefreshExp();
			if (IsLevelUp)
			{
				UUIItem? item = GetItem(6);
				if (item != null)
				{
					item.SetUIActive(true);
				}
				UUIItem? item2 = GetItem(5);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				UiViewSequence?.PlaySequence("LevelUp");
			}
			else
			{
				CloseMe();
			}
		}
		else
		{
			RefreshExp();
		}
	}
}
