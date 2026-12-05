using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPayAdditiveTagItem : UiPanelBase
{
	private enum ENode
	{
		Text,
		TextureIcon
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		string text = TotalTopUpController.Instance?.GetCurrentScoreIconPath();
		if (!string.IsNullOrEmpty(text))
		{
			UUITexture texture = GetTexture(1);
			SetTextureByPath(text, texture);
		}
	}

	public void RefreshByGoodsId(int goodsId)
	{
		TotalTopUpController instance = TotalTopUpController.Instance;
		if (instance == null)
		{
			return;
		}
		int num = 0;
		num = instance.GetGoodsScore(goodsId);
		if (num <= 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
	}
}
