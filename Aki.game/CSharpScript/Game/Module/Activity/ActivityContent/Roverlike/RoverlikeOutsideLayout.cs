using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public static class RoverlikeOutsideLayout
{
	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<(EOutsideSlot Slot, Type Type)> RoleColumn = new (EOutsideSlot, Type)[4]
	{
		(EOutsideSlot.PnlRole, typeof(UUIItem)),
		(EOutsideSlot.SvRole, typeof(UUILoopScrollViewComponent)),
		(EOutsideSlot.TogRole, typeof(UUIExtendToggle)),
		(EOutsideSlot.PnlRoleEmpty, typeof(UUIItem))
	};

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<(EOutsideSlot Slot, Type Type)> MainBody = new (EOutsideSlot, Type)[13]
	{
		(EOutsideSlot.PnlItem, typeof(UUIItem)),
		(EOutsideSlot.SvMulti, typeof(UUIMultiTemplateScrollViewComponent)),
		(EOutsideSlot.PnlTitle, typeof(UUIItem)),
		(EOutsideSlot.ItemBaseGrid, typeof(UUIItem)),
		(EOutsideSlot.PnlProgress, typeof(UUIItem)),
		(EOutsideSlot.TxtProgress, typeof(UUIText)),
		(EOutsideSlot.ItemBlessDetail, typeof(UUIItem)),
		(EOutsideSlot.ItemPropDetail, typeof(UUIItem)),
		(EOutsideSlot.ItemReinforceDetail, typeof(UUIItem)),
		(EOutsideSlot.PnlRoleLock, typeof(UUIItem)),
		(EOutsideSlot.PnlRight, typeof(UUIItem)),
		(EOutsideSlot.PnlToggle, typeof(UUIItem)),
		(EOutsideSlot.ToggleTick, typeof(UUIExtendToggle))
	};

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<(EOutsideSlot Slot, Type Type)> WithRole = BuildWithRole();

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<(EOutsideSlot Slot, Type Type)> Compact = MainBody;

	private static IReadOnlyList<(EOutsideSlot Slot, Type Type)> BuildWithRole()
	{
		List<(EOutsideSlot, Type)> list = new List<(EOutsideSlot, Type)>(RoleColumn.Count + MainBody.Count);
		for (int i = 0; i < RoleColumn.Count; i++)
		{
			list.Add(RoleColumn[i]);
		}
		for (int j = 0; j < MainBody.Count; j++)
		{
			list.Add(MainBody[j]);
		}
		return list;
	}
}
