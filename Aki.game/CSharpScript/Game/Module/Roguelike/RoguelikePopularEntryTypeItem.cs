using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikePopularEntryTypeItem : GridProxyAbstract<ERoguelikeEntryType>
{
	private class EComponent
	{
		public const int PanelIcon = 0;

		public const int TexIcon = 1;

		public const int PanelEmpty = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(false);
	}

	public override void Refresh(ERoguelikeEntryType type, bool isSelected, int gridIndex)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueHotEntryTypeConfig = RoguelikeConfig.Instance.GetRogueHotEntryTypeConfig((int)type);
		UUITexture texture = GetTexture(1);
		RogueHotEntryType value = rogueHotEntryTypeConfig.Value;
		SetTextureByPath(value.Icon, texture);
	}
}
