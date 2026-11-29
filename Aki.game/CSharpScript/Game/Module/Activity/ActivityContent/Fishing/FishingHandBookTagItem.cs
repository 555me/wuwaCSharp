using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingHandBookTagItem : GridProxyAbstract<int>
{
	private class EComponentDefine
	{
		public const int TagNameText = 0;

		public const int BgItem = 1;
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
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Nullable fishingTagConfig = FishingConfig.Instance.GetFishingTagConfig(data);
		if (fishingTagConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			FishingTag value = fishingTagConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			value = fishingTagConfig.Value;
			FColor color = FColor.FromHex(value.Color);
			GetItem(1).SetColor(color);
		}
	}
}
