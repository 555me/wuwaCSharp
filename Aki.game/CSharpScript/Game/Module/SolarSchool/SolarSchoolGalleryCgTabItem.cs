using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGalleryCgTabItem : GridProxyAbstract<SolarSchoolGalleryData>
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

	private SolarSchoolActivityData? ActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickItem));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetItem(5).SetUIActive(false);
	}

	private void OnClickItem(EToggleState toggleState)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGalleryData data = Data;
		if (data != null && data.IsUnlock)
		{
			ActivityData?.SetGalleryViewed(Data.Config.Id);
			GetItem(5).SetUIActive(false);
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolGalleryCgDetailView, Data.Config.Id);
		}
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public override void Refresh(SolarSchoolGalleryData data, bool isSelected, int gridIndex)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (ActivityData == null)
		{
			ActivityData = SolarSchoolModel.Instance.GetCurrentActivityData();
		}
		GetItem(1).SetUIActive(data.IsUnlock);
		GetItem(4).SetUIActive(!data.IsUnlock);
		UUIItem? item = GetItem(5);
		int uIActive;
		if (data.IsUnlock)
		{
			SolarSchoolActivityData? activityData = ActivityData;
			uIActive = ((activityData == null || !activityData.IsGalleryViewed(data.Config.Id)) ? 1 : 0);
		}
		else
		{
			uIActive = 0;
		}
		item.SetUIActive((byte)uIActive != 0);
		SolarSchoolGallery config = data.Config;
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		SetTextureByPath((playerGender == EPlayerGender.Male) ? config.IconMale : config.IconFemale, GetTexture(2));
	}
}
