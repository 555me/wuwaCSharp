using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item.ItemComponent;

internal class ClassComponent : UiPanelBase
{
	private enum EClassComponent
	{
		BgItem,
		Texture
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshItem(int classId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballClassConfigById = PinballConfig.Instance.GetPinballClassConfigById(classId);
		if (pinballClassConfigById.HasValue)
		{
			PinballClassConfig value = pinballClassConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(1));
			UUIItem? item = GetItem(0);
			value = pinballClassConfigById.Value;
			item.SetColor(FColor.FromHex(value.BgColor));
		}
	}
}
