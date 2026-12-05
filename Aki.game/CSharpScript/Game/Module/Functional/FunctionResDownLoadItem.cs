using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Functional;

public class FunctionResDownLoadItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int DownLoadBarTexture = 0;

		public const int DownLoadBtn = 1;
	}

	private TimerHandle? TimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnDownLoadBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		AddEventListeners();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListeners();
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void AddEventListeners()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackDownLoadState, (Action)ResDownLoadStateRefresh);
	}

	private void RemoveEventListeners()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackDownLoadState, (Action)ResDownLoadStateRefresh);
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
		Update();
	}

	public void Update()
	{
		Refresh();
	}

	public void Refresh()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(0);
		(float, ESubPackageDownLoadState) tuple = SubPackageDownLoadModel.Instance.DownLoadPercentage();
		texture.SetFillAmount(tuple.Item1);
		if (tuple.Item2 == ESubPackageDownLoadState.DownLoading)
		{
			UUITexture? texture2 = GetTexture(0);
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture2).SetChangeColor(false, ref val);
		}
		else
		{
			UUITexture? texture3 = GetTexture(0);
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture3).SetChangeColor(true, ref val);
		}
	}

	public void StartShow()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		Update();
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
		{
			Update();
		}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	public void EndShow()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}
}
