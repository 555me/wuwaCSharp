using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Ui.HotFix;
using UnrealEngine;

public class ResDownLoadMeOutOfMemoryView : UiViewBase
{
	private enum EComponentDefine
	{
		NeedSpaceText,
		LeftSpaceText,
		CancelBtn,
		ConfirmBtn,
		TitleText,
		DesText
	}

	public ResDownLoadMeOutOfMemoryView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickCancelBtn));
		num++;
		span2[num] = (3, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		long videoResSize = VideoResUpdate.Instance.GetVideoResSize((EVideoResSizeType)5);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "DownLoadText_NeedSpace", new _003C_003Ez__ReadOnlySingleElementList<object>(HotFixManager.ByteConverter(videoResSize)));
		long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
		LguiUtil.Instance.SetLocalText(GetText(1), "DownLoadText_LeftSpace", new _003C_003Ez__ReadOnlySingleElementList<object>("<color=#c25757>" + HotFixManager.ByteConverter(freeSpace) + "</color>"));
	}

	private void OnClickConfirmBtn()
	{
		QuestResourceModel.Instance.UserClickOutOfMemoryView(result: true);
	}

	private void OnClickCancelBtn()
	{
		CloseMe();
		QuestResourceModel.Instance.UserClickOutOfMemoryView(result: false);
	}
}
