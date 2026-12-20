using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographLevelFirstOpenView : UiViewBase
{
	private PopupCaptionItem? _caption;

	public GeographLevelFirstOpenView(UiViewInfo viewInfo)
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
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickContinue));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		_caption = new PopupCaptionItem(GetItem(0));
		_caption.SetCloseCallBack(() =>
		{
			CloseMe();
		});
	}

	protected override string OnGetBgm()
	{
		return "play_bgm_ui_4_0_diliqiandao_main";
	}

	protected override void OnBeforeShow()
	{
		RefreshContent();
	}

	protected override void OnAfterPlayStartSequence()
	{
		if (GeographUiNodeUtil.HasSequence(GetRootItem(), "Loop"))
		{
			UiViewSequence?.PlaySequencePurely("Loop");
		}
	}

	protected override void OnBeforePlayCloseSequence()
	{
		UiViewSequence?.StopSequenceByKey("Loop");
	}

	private void RefreshContent()
	{
		int currentSelectLevelId = ActivityGeographModel.Instance.CurrentSelectLevelId;
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			TrySetTextureByPath(ActivityGeographConfig.Instance.GetTargetPhotoPath(currentSelectLevelId), texture);
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), "RoleInfo_1109_Name");
		LguiUtil.Instance.TrySetLocalTextNew(GetText(3), ActivityGeographConfig.Instance.GetMessageTextId(currentSelectLevelId));
		UUITexture? texture2 = GetTexture(4);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
	}

	private void OnClickContinue()
	{
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		int currentSelectLevelId = instance.CurrentSelectLevelId;
		instance.MarkLevelExplored(currentSelectLevelId);
		CloseMe();
		ActivityGeographController.Instance.OpenGeographMap(currentSelectLevelId);
	}
}
