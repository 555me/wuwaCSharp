using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailEntryDescItem : GridProxyAbstract<int>
{
	private static class EComponents
	{
		public const int NameText = 0;

		public const int DescText = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(int entryId, bool isSelected, int gridIndex)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleEntry phantomBattleEntryConfig = PhantomArenaConfig.Instance.GetPhantomBattleEntryConfig(entryId);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), phantomBattleEntryConfig.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), phantomBattleEntryConfig.Description);
	}
}
