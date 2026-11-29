using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSkillDesc : UiPanelBase
{
	private class ERoguelikeSkillDescDefine
	{
		public const int TexIcon = 0;

		public const int TxtTitle = 1;

		public const int SpriteBg = 2;

		public const int TxtNum = 3;
	}

	public Nullable Data;

	public int Index;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Refresh();
	}

	public void Refresh()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (Data.HasValue)
		{
			RoguelikeConfig instance = RoguelikeConfig.Instance;
			RogueTalentTree value = Data.Value;
			Nullable rogueTalentTreeDescConfig = instance.GetRogueTalentTreeDescConfig(value.Describe);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RogueTalentTreeDesc value2 = rogueTalentTreeDescConfig.Value;
			string baseDesc = value2.BaseDesc;
			value2 = rogueTalentTreeDescConfig.Value;
			instance2.SetLocalTextNew(text, baseDesc, value2.Params());
			if (Index % 2 == 1)
			{
				((UUIItem)GetSprite(2)).useChangeColor = true;
			}
		}
	}
}
