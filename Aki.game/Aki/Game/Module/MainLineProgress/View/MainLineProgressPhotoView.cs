using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.MainLineProgress.View;

public class MainLineProgressPhotoView : UiViewBase
{
	private enum EComponents
	{
		LeftArrowSprite,
		RightArrowSprite,
		CloseButton,
		Texture,
		TypeText,
		NameText,
		DateText,
		ProgressText,
		DescriptionText,
		LeftButton,
		RightButton,
		MaskButton,
		ShareBtnItem
	}

	private const string DateTextKey = "DateOfAcquisition";

	private MainLineProgressPhotoViewParams? PhotoParams;

	private int CurIndex;

	public MainLineProgressPhotoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickLeft));
		num++;
		span2[num] = (10, new Action(OnClickRight));
		num++;
		span2[num] = (2, new Action(OnClickClose));
		num++;
		span2[num] = (11, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		PhotoParams = OpenParam as MainLineProgressPhotoViewParams;
		if (PhotoParams != null && PhotoParams.NodeIds.Count != 0)
		{
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			CurIndex = Math.Clamp(PhotoParams.Index, 0, PhotoParams.NodeIds.Count - 1);
			Refresh();
		}
	}

	protected override void OnBeforeDestroy()
	{
		PhotoParams = null;
		CurIndex = 0;
	}

	private void Refresh()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		List<int> nodeIds = PhotoParams.NodeIds;
		int nodeId = nodeIds[CurIndex];
		Nullable nodeConfig = MainLineProgressConfig.Instance.GetNodeConfig(nodeId);
		if (!nodeConfig.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		PhotographHandBook value = nodeConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(8);
		value = nodeConfig.Value;
		instance2.SetLocalTextNew(text2, value.Descrtption);
		SetTextureByPath(MainLineProgressConfig.Instance.GetNodeTexturePath(nodeId, PlayerInfoModel.Instance.GetPlayerGender()), GetTexture(3));
		RefreshDate(nodeId);
		UUIText? text3 = GetText(7);
		if (text3 != null)
		{
			text3.SetText($"{CurIndex + 1}/{nodeIds.Count}", true);
		}
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(CurIndex > 0);
			}
		}
		UUIButtonComponent? button2 = GetButton(10);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(CurIndex < nodeIds.Count - 1);
			}
		}
	}

	private void RefreshDate(int nodeId)
	{
		UUIText text = GetText(6);
		uint photoUnlockTime = MainLineProgressModel.Instance.GetPhotoUnlockTime(nodeId);
		if (photoUnlockTime == 0)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalText(text, "DateOfAcquisition", new _003C_003Ez__ReadOnlySingleElementList<object>(TimeUtil.Instance.DateFormat4String(photoUnlockTime)));
	}

	private void OnClickLeft()
	{
		if (CurIndex > 0)
		{
			CurIndex--;
			Refresh();
		}
	}

	private void OnClickRight()
	{
		if (PhotoParams != null && CurIndex < PhotoParams.NodeIds.Count - 1)
		{
			CurIndex++;
			Refresh();
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
