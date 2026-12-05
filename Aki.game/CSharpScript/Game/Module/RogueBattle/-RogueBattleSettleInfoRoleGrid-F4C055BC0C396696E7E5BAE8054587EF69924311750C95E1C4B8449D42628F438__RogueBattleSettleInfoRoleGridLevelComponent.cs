using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

internal class _003CRogueBattleSettleInfoRoleGrid_003EF4C055BC0C396696E7E5BAE8054587EF69924311750C95E1C4B8449D42628F438__RogueBattleSettleInfoRoleGridLevelComponent : MediumItemGridComponent
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRoleInfo";
	}

	protected override void OnRefresh(object data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResGainData val = (RogueResGainData)data;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(string.Empty, true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(val.RogueResRole.Level.ToString(), true);
		}
	}
}
