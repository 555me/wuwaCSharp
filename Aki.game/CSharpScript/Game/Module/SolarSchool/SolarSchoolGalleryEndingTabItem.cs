using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGalleryEndingTabItem : GridProxyAbstract<SolarSchoolGalleryData>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int ShowItem = 1;

		public const int Texture = 2;

		public const int NameText = 3;

		public const int EmptyItem = 4;

		public const int RedDotItem = 5;
	}

	private SolarSchoolGalleryData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolGalleryEndingDetailView, Data.Config.Id);
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public UUIItem? GetGuideEndingItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	public override void Refresh(SolarSchoolGalleryData data, bool isSelected, int gridIndex)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GetItem(1).SetUIActive(data.IsUnlock);
		GetItem(4).SetUIActive(!data.IsUnlock);
		SolarSchoolGallery config = data.Config;
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		SetTextureByPath((playerGender == EPlayerGender.Male) ? config.IconMale : config.IconFemale, GetTexture(2));
		Nullable config2 = ConfigSolarSchoolEndingById.GetConfig(config.Param, true);
		if (config2.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			SolarSchoolEnding value = config2.Value;
			instance.TrySetLocalTextNew(text, value.Desc);
		}
		int num;
		if (data != null && data.IsUnlock && !data.IsGetReward)
		{
			SolarSchoolGallery config3 = data.Config;
			num = ((config3.DropId > 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool uIActive = (byte)num != 0;
		GetItem(5).SetUIActive(uIActive);
	}
}
