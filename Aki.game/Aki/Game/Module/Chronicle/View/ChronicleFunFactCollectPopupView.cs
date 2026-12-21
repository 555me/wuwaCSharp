using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactCollectPopupView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		TxtTitle,
		TexPic,
		TxtSubTitle,
		SprMapDeco,
		TxtNum,
		TxtDesc,
		PnlSubmitTag,
		BtnLeft,
		BtnRight,
		BtnConfirm
	}

	private ChronicleFunFactData? FunFactData;

	private List<ChronicleFunFactData> FunFactDataList = new List<ChronicleFunFactData>();

	private int CurIndex;

	private int HasCollectNum;

	private int VersionCollectNum;

	private bool CanDelivery;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickBtnLeft));
		num++;
		span2[num] = (8, new Action(OnClickBtnRight));
		num++;
		span2[num] = (9, new Action(OnClickBtnConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (OpenParam is ChronicleFunFactPopupViewParams chronicleFunFactPopupViewParams)
		{
			FunFactData = chronicleFunFactPopupViewParams.FunFactData;
			FunFactDataList = chronicleFunFactPopupViewParams.FunFactDataList;
			CurIndex = ((FunFactData == null) ? (-1) : FunFactDataList.FindIndex((ChronicleFunFactData data) => data.FunFactId == FunFactData.FunFactId));
		}
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	private void Refresh()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		if (FunFactData == null)
		{
			return;
		}
		Nullable funFactConfig = FunFactData.GetFunFactConfig();
		if (!funFactConfig.HasValue)
		{
			return;
		}
		WanderingTrailsFunFact value = funFactConfig.Value;
		_ = FunFactData.State;
		RefreshCollectProgress();
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "WanderingTrails_Module5_2_1");
		SetTextureByPath(value.ShowImage, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Name);
		ChronicleZoneData? zoneData = ChronicleModel.Instance.GetZoneData(value.ZoneId);
		object obj;
		if (zoneData == null)
		{
			obj = null;
		}
		else
		{
			WanderingTrailsZone zoneConfig = zoneData.ZoneConfig;
			obj = zoneConfig.ZoneDecorationIcon;
		}
		if (obj == null)
		{
			obj = "";
		}
		string path = (string)obj;
		UUISprite sprite = GetSprite(3);
		SetSpriteByPath(path, sprite, setSize: false);
		string text = ((VersionCollectNum > 0 && HasCollectNum >= VersionCollectNum) ? "#57a298" : "#353635");
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "WanderingTrails_Module5_2_4", new _003C_003Ez__ReadOnlyArray<object>(new object[4]
		{
			text,
			HasCollectNum,
			"#6d6c71",
			(VersionCollectNum > 0) ? VersionCollectNum.ToString() : "--"
		}));
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(CanDelivery);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value.Desc);
		bool uIActive = CanSwitch();
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		UUIButtonComponent? button2 = GetButton(8);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(uIActive);
			}
		}
	}

	private void RefreshCollectProgress()
	{
		if (FunFactData != null)
		{
			int funFactId = FunFactData.FunFactId;
			VersionCollectNum = ChronicleModel.Instance.GetFunFactCollectTotal(funFactId);
			HasCollectNum = Math.Min(ChronicleModel.Instance.GetFunFactCollectCount(funFactId), VersionCollectNum);
			CanDelivery = ChronicleModel.Instance.CanFunFactCollectDelivery(funFactId);
		}
	}

	private bool CanSwitch()
	{
		if (FunFactDataList.Count > 1)
		{
			return CurIndex >= 0;
		}
		return false;
	}

	private void SwitchCollect(int offset)
	{
		if (CanSwitch())
		{
			CurIndex = (CurIndex + offset + FunFactDataList.Count) % FunFactDataList.Count;
			FunFactData = FunFactDataList[CurIndex];
			Refresh();
			PlayOrReplaySequence("Switch");
		}
	}

	private void OpenMark(int markId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = MapConfig.Instance.SearchMarkConfig(markId);
		if (val.HasValue)
		{
			int markType = val.Value.Match<int>((Func<MapMark, int>)((MapMark mark) => mark.ObjectType), (Func<DynamicMapMark, int>)((DynamicMapMark dynamicMark) => dynamicMark.ObjectType));
			MapController.Instance.OpenMapViewAndFocusMark((EMarkType)markType, markId);
		}
	}

	private void OnClickBtnLeft()
	{
		SwitchCollect(-1);
	}

	private void OnClickBtnRight()
	{
		SwitchCollect(1);
	}

	private void OnClickBtnConfirm()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (FunFactData == null || ChronicleController.CheckMultiDisabled())
		{
			return;
		}
		Nullable funFactConfig = FunFactData.GetFunFactConfig();
		if (funFactConfig.HasValue)
		{
			int item = ChronicleConfig.Instance.GetFunFactCollectMark(funFactConfig.Value).MarkId;
			if (item > 0)
			{
				OpenMark(item);
				CloseMe();
			}
		}
	}
}
