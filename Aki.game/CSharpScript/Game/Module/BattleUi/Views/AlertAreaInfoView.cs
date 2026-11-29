using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.AlertArea;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AlertAreaInfoView : BattleVisibleChildView
{
	private enum EVisibleReason
	{
		Default = 1
	}

	private enum EChildComponent
	{
		BarProgressBuffer,
		BarProgress,
		TxtProgress,
		TxtProgressTip,
		AniDefault,
		AniWarningA,
		AniWarningB,
		AniTxtTip
	}

	private const float PERCENT_TO_PROGRESS = 0.01f;

	private const float UI_BAR_MIN_PERCENT = 42f;

	private const float UI_BAR_MAX_PERCENT = 83f;

	private int AreaId;

	private float AlertValue;

	private AlertAreaUpdateMachine? UpdateMachine;

	private BattleUiTweenAnimPlayer? TweenPlayer;

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		SetVisible(1, bVisible: false);
		AddEvents();
	}

	public override void Reset()
	{
		base.Reset();
		RemoveEvents();
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<int, float>(EEventName.OnUpdateAreaAlertValue, OnUpdateAreaAlertValue);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnUpdateAreaAlertValue, (Delegate)new Action<int, float>(OnUpdateAreaAlertValue));
	}

	public void Tick(float delta)
	{
		if (UpdateMachine?.Update(delta) == true)
		{
			OnMachineDataChange();
		}
	}

	public void OnMachineDataChange()
	{
		if (UpdateMachine != null)
		{
			int progressDir = UpdateMachine.GetProgressDir();
			float barCurPercent = UpdateMachine.GetBarCurPercent();
			float barTargetPercent = UpdateMachine.GetBarTargetPercent();
			if (progressDir > 0)
			{
				SetBarProgressByPercent(barCurPercent);
				SetBarProgressBufferByPercent(barTargetPercent);
			}
			else
			{
				SetBarProgressByPercent(barTargetPercent);
				SetBarProgressBufferByPercent(barCurPercent);
			}
		}
	}

	private void OnUpdateAreaAlertValue(int areaId, float value)
	{
		if (AreaId == areaId)
		{
			float alertValue = AlertValue;
			AlertValue = AlertAreaModel.Instance.GetAreaAlertValue(areaId);
			UpdateMachine?.ChangeTargetPercent(AlertValue);
			SetTxtProgressByPercent(AlertValue);
			UpdateWarningAnimByPercent(alertValue, AlertValue);
			float deltaPercent = AlertValue - alertValue;
			ShowTxtProgressTip(updateText: true, deltaPercent);
		}
	}

	public void StartShow(int areaId)
	{
		AreaId = areaId;
		AlertValue = AlertAreaModel.Instance.GetAreaAlertValue(areaId);
		UpdateMachine = new AlertAreaUpdateMachine();
		InitTweenAnim();
		SetVisible(1, bVisible: true);
		UpdateMachine.Init(AlertValue);
		SetBarProgressByPercent(AlertValue);
		SetBarProgressBufferByPercent(AlertValue);
		SetTxtProgressByPercent(AlertValue);
		HideTxtProgressTip();
	}

	public void EndShow(int? areaId = null)
	{
		if (!areaId.HasValue || areaId == AreaId)
		{
			SetVisible(1, bVisible: false);
			ClearTweenAnim();
			AreaId = 0;
			AlertValue = 0f;
			UpdateMachine = null;
		}
	}

	private void SetBarProgressByPercent(float percent)
	{
		float num = MathUtils.Instance.RangeClamp(percent, 0f, 100f, 42f, 83f);
		GetSprite(1).SetFillAmount(num * 0.01f);
	}

	private void SetBarProgressBufferByPercent(float percent)
	{
		float num = MathUtils.Instance.RangeClamp(percent, 0f, 100f, 42f, 83f);
		GetSprite(0).SetFillAmount(num * 0.01f);
	}

	private void SetTxtProgressByPercent(float percent)
	{
		int num = (int)MathCommon.Clamp(Math.Round(percent), 0.0, 100.0);
		GetText(2).SetText(num.ToString(), true);
	}

	private void UpdateWarningAnimByPercent(float oldPercent, float newPercent)
	{
		if (newPercent >= 100f)
		{
			if (!(oldPercent >= 100f))
			{
				if (oldPercent >= 80f)
				{
					TweenPlayer?.StopTweenAnim(5);
					TweenPlayer?.PlayTweenAnim(6);
				}
				else
				{
					TweenPlayer?.PlayTweenAnim(6);
				}
			}
		}
		else if (newPercent >= 80f)
		{
			if (oldPercent >= 100f)
			{
				TweenPlayer?.StopTweenAnim(6);
				TweenPlayer?.PlayTweenAnim(5);
			}
			else if (!(oldPercent >= 80f))
			{
				TweenPlayer?.PlayTweenAnim(5);
			}
		}
		else if (oldPercent >= 100f)
		{
			TweenPlayer?.StopTweenAnim(6);
			TweenPlayer?.PlayTweenAnim(4);
		}
		else if (oldPercent >= 80f)
		{
			TweenPlayer?.StopTweenAnim(5);
			TweenPlayer?.PlayTweenAnim(4);
		}
	}

	private void ShowTxtProgressTip(bool updateText, float deltaPercent = 0f)
	{
		if (updateText)
		{
			int value = (int)MathCommon.Clamp(Math.Abs(Math.Round(deltaPercent)), 0.0, 100.0);
			GetText(3).SetText($"{((deltaPercent >= 0f) ? "+" : "-")}{value}%", true);
		}
		((UUIItem)GetText(3)).SetUIActive(true);
		TweenPlayer?.PlayTweenAnim(7);
	}

	private void HideTxtProgressTip()
	{
		TweenPlayer?.StopTweenAnim(7);
		((UUIItem)GetText(3)).SetUIActive(false);
	}

	private void InitTweenAnim()
	{
		TweenPlayer = new BattleUiTweenAnimPlayer();
		TweenPlayer.InitTweenAnim(4, GetItem(4));
		TweenPlayer.InitTweenAnim(5, GetItem(5));
		TweenPlayer.InitTweenAnim(6, GetItem(6));
		TweenPlayer.InitTweenAnim(7, GetItem(7));
	}

	private void ClearTweenAnim()
	{
		TweenPlayer?.StopTweenAnim(5);
		TweenPlayer?.StopTweenAnim(6);
		TweenPlayer?.StopTweenAnim(7);
		TweenPlayer?.StopTweenAnim(4);
		TweenPlayer?.Clear();
		TweenPlayer = null;
	}
}
