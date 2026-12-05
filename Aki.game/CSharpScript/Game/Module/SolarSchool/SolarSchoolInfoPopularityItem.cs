using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoPopularityItem : UiPanelBase
{
	private class EComponent
	{
		public const int SprDesc = 0;

		public const int TexScore = 1;

		public const int TxtName = 2;

		public const int TxtValue = 3;

		public const int SldHorDefault = 4;

		public const int BtnHelpInfo = 5;

		public const int PnlLevel = 6;

		public const int SprScratch = 7;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISliderComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SetHelpGroupId();
	}

	private void SetHelpGroupId()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(5);
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendButtonComponent.StaticClass())) : null);
		}
		UUIExtendButtonComponent val = (UUIExtendButtonComponent)((obj is UUIExtendButtonComponent) ? obj : null);
		if (val != null)
		{
			val.HelpGroupId = 702;
		}
	}

	public void Refresh(SolarSchoolInfoAttrData data)
	{
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(SolarSchoolGamePlayModel.Instance.PlayerData.IsAttrImportant(data.Attr));
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), data.NameTextId);
		TrySetTextureByPath(data.RankIconPath, GetTexture(1));
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(data.RankIconPath != null);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(data.Value.ToString(), true);
		}
		UUISliderComponent? slider = GetSlider(4);
		if (slider != null)
		{
			slider.SetValue(data.RankRatio, true);
		}
	}
}
