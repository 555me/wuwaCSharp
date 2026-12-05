using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingBuffTitleItem : SyncGridProxyAbstract<int>
{
	private enum ETitle
	{
		Txt,
		Sprite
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
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		string text = ((data == 5) ? "BossPilingActivity_Buff01" : "BossPilingActivity_Buff02");
		UUIText text2 = GetText(0);
		FColor changeColor = ((UUIItem)text2).changeColor;
		bool flag = data != 5;
		Nullable val = changeColor;
		((UUIItem)text2).SetChangeColor(flag, ref val);
		text2.ShowTextNew(text);
		UUISprite? sprite = GetSprite(1);
		FColor changeColor2 = ((UUIItem)text2).changeColor;
		bool flag2 = data != 5;
		val = changeColor2;
		((UUIItem)sprite).SetChangeColor(flag2, ref val);
	}
}
