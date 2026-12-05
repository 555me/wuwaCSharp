using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InfoDisplayImgView : UiViewBase
{
	private class EInfoDisplayImgViewComponents
	{
		public const int DetailImg = 0;

		public const int CloseText = 1;

		public const int MaskBtn = 2;
	}

	public InfoDisplayImgView(UiViewInfo uiViewInfo)
		: base(uiViewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		string text = InfoDisplayModel.Instance.CurrentCurrentInformationTexture();
		UUITexture uiTexture = GetTexture(0);
		ResourceSystem.Instance.LoadAsync<UTexture>(text, (Action<UTexture, string>)((UTexture? texture, string path) =>
		{
			if (texture != null && ((UnrealObject)texture).IsValid() && uiTexture != null && ((UnrealObject)uiTexture).IsValid())
			{
				((UUITextureBase)uiTexture).SetTexture(texture);
			}
		}), 100, MemoryTag);
	}
}
