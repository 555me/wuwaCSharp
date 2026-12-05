using System;
using System.Collections.Generic;

public class PerformGroupHelper : IStaticVariableResetter
{
	private static Dictionary<EPerformGroup, string>? _performGroupToSlotGroupName;

	private static Dictionary<string, EPerformGroup>? _slotGroupNameToPerformGroup;

	static PerformGroupHelper()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_performGroupToSlotGroupName = new Dictionary<EPerformGroup, string>
		{
			[EPerformGroup.DefaultGroup] = "DefaultGroup",
			[EPerformGroup.KuroPerformSubGroup] = "Kuro表演子状态"
		};
		_slotGroupNameToPerformGroup = new Dictionary<string, EPerformGroup>
		{
			["DefaultGroup"] = EPerformGroup.DefaultGroup,
			["Kuro表演子状态"] = EPerformGroup.KuroPerformSubGroup
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_performGroupToSlotGroupName = null;
		_slotGroupNameToPerformGroup = null;
	}

	public static string? GetSlotGroupName(EPerformGroup group)
	{
		if (!_performGroupToSlotGroupName.TryGetValue(group, out string value))
		{
			return null;
		}
		return value;
	}

	public static EPerformGroup GetPerformGroup(string slotGroupName)
	{
		if (!_slotGroupNameToPerformGroup.TryGetValue(slotGroupName, out var value))
		{
			return EPerformGroup.DefaultGroup;
		}
		return value;
	}
}
