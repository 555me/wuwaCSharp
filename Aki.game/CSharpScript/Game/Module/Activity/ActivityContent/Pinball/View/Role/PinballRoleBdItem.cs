using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleBdItem : UiPanelBase
{
	private enum EComponent
	{
		BgSprite,
		IconTexture
	}

	private int BdId;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshByBdId(int bdId)
	{
		BdId = bdId;
		Refresh();
	}

	private void Refresh()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballRoleBdConfigById = PinballConfig.Instance.GetPinballRoleBdConfigById(BdId);
		if (pinballRoleBdConfigById.HasValue)
		{
			UUISprite? sprite = GetSprite(0);
			PinballBdConfig value = pinballRoleBdConfigById.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value.BgColor));
			value = pinballRoleBdConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(1));
		}
	}
}
