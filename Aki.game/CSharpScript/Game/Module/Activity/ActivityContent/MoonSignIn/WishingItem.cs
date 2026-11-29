using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

internal class WishingItem : UiPanelBase
{
	private class EWishingItemDefine
	{
		public const int DesText1 = 0;

		public const int DesText2 = 1;

		public const int DesText3 = 2;

		public const int MoonTexture = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshItem(int moonId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		Nullable phaseOfMoonById = MoonSignInConfig.Instance.GetPhaseOfMoonById(moonId);
		if (phaseOfMoonById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			PhaseOfMoon value = phaseOfMoonById.Value;
			instance.SetLocalTextNew(text, value.Talk(0));
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(1);
			value = phaseOfMoonById.Value;
			instance2.SetLocalTextNew(text2, value.Talk(1));
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(2);
			value = phaseOfMoonById.Value;
			instance3.SetLocalTextNew(text3, value.Talk(2));
			value = phaseOfMoonById.Value;
			SetTextureByPath(value.Texture, GetTexture(5));
		}
	}
}
