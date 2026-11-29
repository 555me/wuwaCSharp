using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class MasterLevelDescItem : GridProxyAbstract<MasterLevelDescData>
{
	private class EDescComponent
	{
		public const int SpriteDone = 0;

		public const int TextDesc = 1;

		public const int SpritePending = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite))
		};
	}

	public override void Refresh(MasterLevelDescData data, bool isSelected, int gridIndex)
	{
		((UUIItem)GetSprite(0)).SetUIActive(data.IsDone);
		((UUIItem)GetSprite(2)).SetUIActive(!data.IsDone);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.StringId);
	}
}
