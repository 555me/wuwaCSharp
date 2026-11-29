using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBackpackOccupationBtnItem : UiPanelBase
{
	private enum EBtnComponents
	{
		BtnItem,
		TexIcon,
		TxtDesc,
		TxtDescExtra
	}

	private int OccupationId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickItem));
		BtnBindInfo = list2;
	}

	public void Refresh(int occupationId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		OccupationId = occupationId;
		Nullable occupationConfigById = DangoBrawlConfig.Instance.GetOccupationConfigById(occupationId);
		object obj;
		DangoBrawlOccupation valueOrDefault;
		if (!occupationConfigById.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = occupationConfigById.GetValueOrDefault();
			obj = valueOrDefault.ColorBackpack;
		}
		if (obj == null)
		{
			obj = "";
		}
		string text = (string)obj;
		object obj2;
		if (!occupationConfigById.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = occupationConfigById.GetValueOrDefault();
			obj2 = valueOrDefault.IconRound;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		string path = (string)obj2;
		SetTextureByPath(path, GetTexture(1));
		if (!string.IsNullOrEmpty(text))
		{
			FColor fontOutlineColor = FColor.FromHex(text);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "DangoBrawlGeneral_1030");
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "DangoBrawlGeneral_1030");
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.SetFontOutlineColor(fontOutlineColor);
			}
		}
	}

	private void OnClickItem()
	{
		DangoBrawlHandBookViewOpenData param = new DangoBrawlHandBookViewOpenData
		{
			Tab = EDangoBrawlHandBookTab.Occupation,
			SelectedOccupationId = OccupationId
		};
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlHandBookView, param);
	}
}
