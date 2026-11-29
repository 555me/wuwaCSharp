using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ResDownLoadTopPanel : BattleVisibleChildView
{
	private enum EVisibleReason
	{
		Default = 1,
		Other
	}

	private enum EComponentDefine
	{
		DownLoadBarTexture,
		DownLoadBtn,
		Text
	}

	private TimerHandle? TimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnDownLoadBtnClick));
		BtnBindInfo = list2;
	}

	public override void Initialize(object param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		SetVisible(1, bVisible: false);
	}

	public override void Reset()
	{
		base.Reset();
	}

	private void AddEventListeners()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackDownLoadState, (Action)ResDownLoadStateRefresh);
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)ResDownLoadStateRefresh);
	}

	private void RemoveEventListeners()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackDownLoadState, (Action)ResDownLoadStateRefresh);
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)ResDownLoadStateRefresh);
	}

	private void OnDownLoadBtnClick()
	{
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Download_BanDownloadSystem");
		}
		else if (!UiManager.Instance.IsViewOpen(EUiViewName.SubPackageDownLoadView))
		{
			UiManager.Instance.OpenView(EUiViewName.SubPackageDownLoadView);
		}
	}

	private void ResDownLoadStateRefresh()
	{
		if (!SubPackageDownLoadModel.Instance.NeedShowBattleViewButton())
		{
			EndShow();
		}
		else
		{
			Update();
		}
	}

	public void Update()
	{
		Refresh();
	}

	public void Refresh()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (SubPackageDownLoadModel.Instance.DownLoadingSubPackageId == 0 && SubPackageDownLoadModel.Instance.PauseSubPackageId == 0)
		{
			((UUIItem)GetText(2)).SetUIActive(false);
			GetTexture(0).SetFillAmount(0f);
			return;
		}
		((UUIItem)GetText(2)).SetUIActive(true);
		UUITexture texture = GetTexture(0);
		(float, ESubPackageDownLoadState) tuple = SubPackageDownLoadModel.Instance.DownLoadPercentage();
		texture.SetFillAmount(tuple.Item1);
		if (tuple.Item2 == ESubPackageDownLoadState.DownLoading)
		{
			UUITexture? texture2 = GetTexture(0);
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture2).SetChangeColor(false, ref val);
			GetText(2).SetText(SubPackageDownLoadModel.Instance.ByteConverter(SubPackageDownLoadModel.Instance.GetSubPackageDownLoadSpeed()) + "/s", true);
		}
		else
		{
			UUITexture? texture3 = GetTexture(0);
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture3).SetChangeColor(true, ref val);
			GetText(2).SetText(Math.Floor((double)tuple.Item1 * 100.0) + "%", true);
		}
	}

	public void StartShow()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		Update();
		SetVisible(1, bVisible: true);
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			Update();
		}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	public void EndShow()
	{
		SetVisible(1, bVisible: false);
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	public void SetOtherHide(bool isHide)
	{
		SetVisible(2, !isHide);
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	protected override void OnBeforeShow()
	{
		AddEventListeners();
	}

	protected override void OnBeforeHide()
	{
		RemoveEventListeners();
	}
}
