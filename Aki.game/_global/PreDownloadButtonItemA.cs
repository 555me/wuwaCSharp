using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PreDownloadButtonItemA : UiPanelBase
{
	private enum EComponentTypeA
	{
		BtnItem,
		TxtName,
		RedDot,
		GreenDot
	}

	private readonly Action OnClickBtn = () =>
	{
		PreDownloadController.Instance.OnPreDownloadBtnClick(fromLogin: true);
	};

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, OnClickBtn);
		BtnBindInfo = list2;
	}

	public bool CanShow(bool isLogin)
	{
		if (isLogin)
		{
			if (!PreDownloadModel.Instance.IsPreDownloadAvailable())
			{
				return PreDownloadModel.Instance.IsComplete();
			}
			return true;
		}
		return false;
	}

	public void Refresh(bool isLogin = false)
	{
		if (!CanShow(isLogin))
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		string textStringId = (PreDownloadModel.Instance.IsComplete() ? "PreDownload_Complete_Btn_Text" : "PreDownload_Downloading_Btn_Text");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
	}

	public void RefreshDot()
	{
		bool uIActive = PreDownloadModel.Instance.HasClickBtnCheck() && !PreDownloadModel.Instance.IsComplete();
		bool uIActive2 = PreDownloadModel.Instance.IsComplete();
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive2);
		}
	}
}
