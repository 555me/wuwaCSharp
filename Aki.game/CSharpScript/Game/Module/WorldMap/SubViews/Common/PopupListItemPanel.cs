using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Common;

public class PopupListItemPanel : UiPanelBase
{
	public static class EComponents
	{
		public const int TxtL = 0;

		public const int TxtR = 1;

		public const int BtnHelpA2 = 2;

		public const int TexIcon = 3;

		public const int Icon = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void SetTxtLActive(bool active)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(active);
		}
	}

	public void SetTxtLNewTxt(string newTxtId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), newTxtId);
	}

	public void SetTxtRActive(bool active)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(active);
		}
	}

	public void SetTxtRNewTxt(string newTxtId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), newTxtId, args);
	}

	public void SetTxtRTxt(string txt)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(txt, true);
		}
	}

	public void SetTxtRTxtColor(string hexColor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetColor(FColor.FromHex(hexColor));
		}
	}

	public void SetBtnHelpA2Active(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(active);
		}
	}

	public void SetTexIconActive(bool active)
	{
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(active);
		}
	}

	public void SetTexIcon(string assetName)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(assetName);
		SetTextureByPath(resourcePath, GetTexture(3));
	}

	public void SetIconActive(bool active)
	{
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(active);
		}
	}

	public void SetIconSprite(string assetName)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(assetName);
		SetSpriteByPath(resourcePath, GetSprite(4), setSize: false);
	}
}
