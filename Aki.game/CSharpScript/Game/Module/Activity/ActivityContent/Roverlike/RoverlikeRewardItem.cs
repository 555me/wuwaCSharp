using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRewardItem : UiPanelBase
{
	private class EComponents
	{
		public const int TexIcon = 0;

		public const int TxtTitle = 1;

		public const int TxtNum = 2;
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
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(IRoverlikeSettleRewardItemData data)
	{
		SetTextureByPath(data.IconPath, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.NameTextId);
		GetText(2).SetText(data.Num.ToString(), true);
	}
}
