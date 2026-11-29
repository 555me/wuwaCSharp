using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaDiyRecommendedPresetExpandItem : GridProxyAbstract<MechaPresetPlanData>
{
	private enum EComponents
	{
		PresetBtn,
		MechaTexture,
		TagIconTexture,
		PresetNameTxt,
		QualityTexture
	}

	private const string PLACE_MECHA_MODEL_TEXTURE_PATH = "/Game/Aki/UI/UIResources/UiShop/Image/Mecha/T_MechaSkinTemp.T_MechaSkinTemp";

	private MechaPresetPlanData? PresetData;

	private Action<int, int>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickPresetBtn));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		PresetData = null;
		ClickCallback = null;
	}

	public override void Refresh(MechaPresetPlanData data, bool isSelected, int gridIndex)
	{
		PresetData = data;
		string path = (string.IsNullOrEmpty(data.GetIcon()) ? "/Game/Aki/UI/UIResources/UiShop/Image/Mecha/T_MechaSkinTemp.T_MechaSkinTemp" : data.GetIcon());
		SetTextureByPath(path, GetTexture(1));
		((UUIItem)GetTexture(2)).SetUIActive(false);
		((UUIItem)GetTexture(4)).SetUIActive(false);
		GetText(3).SetText(data.GetName(), true);
	}

	public override void Clear()
	{
		PresetData = null;
	}

	public override object GetKey(MechaPresetPlanData data, int gridIndex)
	{
		return data.GetId();
	}

	public void SetClickCallback(Action<int, int> clickCallback)
	{
		ClickCallback = clickCallback;
	}

	private void OnClickPresetBtn()
	{
		if (PresetData != null)
		{
			ClickCallback?.Invoke(GridIndex, PresetData.GetId());
		}
	}
}
