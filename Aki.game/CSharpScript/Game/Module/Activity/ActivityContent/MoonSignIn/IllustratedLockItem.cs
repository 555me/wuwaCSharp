using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

internal class IllustratedLockItem : UiPanelBase
{
	private class EIllustratedLockItemDefine
	{
		public const int MoonTexture = 0;

		public const int MoonMaskTexture = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshItem(int moonId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable phaseOfMoonById = MoonSignInConfig.Instance.GetPhaseOfMoonById(moonId);
		if (phaseOfMoonById.HasValue)
		{
			PhaseOfMoon value = phaseOfMoonById.Value;
			SetTextureByPath(value.Texture, GetTexture(0));
			value = phaseOfMoonById.Value;
			SetTextureByPath(value.Texture, GetTexture(1));
		}
	}
}
