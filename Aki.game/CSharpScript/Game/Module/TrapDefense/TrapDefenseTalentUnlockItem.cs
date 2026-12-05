using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTalentUnlockItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int SpriteLock = 0;

		public const int TextUnlock = 1;

		public const int BtnHelp = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), ETrapDefenseTextKey.TalentNodeUnlocked.ToString());
	}
}
