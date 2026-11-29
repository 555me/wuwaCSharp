using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;

public class DirectTrainSubActivityItem : GridProxyAbstract<DirectTrainSubActivityViewModel>
{
	private enum EPlotArriveItemComponents
	{
		ItemSelf,
		TexPic,
		ItemRecommend,
		TxtTitle,
		TxtName,
		ItemNotFinish,
		ItemFinished,
		RedDotItem
	}

	private DirectTrainSubActivityViewModel? Data;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnItemClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(DirectTrainSubActivityViewModel data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshState();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<int>(EEventName.ActivityDirectTrainRedDotUpdate, OnRedDotUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.ActivityDirectTrainRedDotUpdate, OnRedDotUpdate);
	}

	private void OnRedDotUpdate(int _)
	{
		RefreshRedDot();
	}

	public override object GetKey(DirectTrainSubActivityViewModel data, int displayIndex)
	{
		return data.SubActivityId;
	}

	private void RefreshState()
	{
		if (Data == null)
		{
			return;
		}
		bool isFinish = Data.IsFinish;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!isFinish);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(isFinish);
		}
		RefreshRedDot();
		LguiUtil.Instance.SetLocalTextNew(GetText(3), Data.VersionTitle);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(Data.Name, true);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(Data.ShowRecommend);
		}
		UUITexture texture = GetTexture(1);
		if (texture != null && !string.IsNullOrEmpty(Data.EntryPicPath))
		{
			((UUIItem)texture).SetUIActive(false);
			SetTextureByPath(Data.EntryPicPath, texture, null, (bool _) =>
			{
				((UUIItem)texture).SetUIActive(true);
			});
		}
	}

	private void RefreshRedDot()
	{
		if (Data != null)
		{
			bool uIActive = DirectTrainModel.Instance?.IsSubActivityRedDotOn(Data.SubActivityId) ?? false;
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}
	}

	private void OnItemClick()
	{
		if (Data != null)
		{
			Data.ReportOpenModule();
			DirectTrainModel.Instance?.MarkSubActivityAsRead(Data.SubActivityId);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Data.MainActivityId);
			UiManager.Instance.OpenView(EUiViewName.DirectTrainDetailView, Data);
		}
	}
}
