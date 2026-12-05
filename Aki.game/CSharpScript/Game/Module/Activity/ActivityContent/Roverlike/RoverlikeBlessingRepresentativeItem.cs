using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBlessingRepresentativeItem : UiPanelBase
{
	private class EComponents
	{
		public const int TextureIcon = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void Refresh(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable blessRoleConfig = RoverlikeConfig.Instance.GetBlessRoleConfig(roleId);
		if (blessRoleConfig.HasValue)
		{
			RoverRogueBlessRole value = blessRoleConfig.Value;
			SetTextureShowUntilLoaded(value.IconPath, GetTexture(0));
		}
	}
}
