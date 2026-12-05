using System;

namespace CSharpScript.Game.Module.AutoPilot;

public static class AutoPilotDefine_EAutoPilotResourceIdExtensions
{
	public static string ToEnumString(this AutoPilotDefine.EAutoPilotResourceId value)
	{
		return value switch
		{
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotNavBtn => "UiItem_AutocruiseNavBtn", 
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotGoBtnGroup => "PnlSetOutBtn", 
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotLineComp => "UiItem_AutoPilot_Line", 
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotTrackMark => "UiItem_AutocruiseMark", 
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotView => "UiView_MotorcycleAutoCruise", 
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotState => "UiItem_MotorAutoCruise", 
			_ => value.ToString(), 
		};
	}

	public static AutoPilotDefine.EAutoPilotResourceId FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 AutoPilotDefine.EAutoPilotResourceId 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out AutoPilotDefine.EAutoPilotResourceId value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = AutoPilotDefine.EAutoPilotResourceId.AutoPilotNavBtn;
			return false;
		}
		switch (name)
		{
		case "UiItem_AutocruiseNavBtn":
			value = AutoPilotDefine.EAutoPilotResourceId.AutoPilotNavBtn;
			return true;
		case "PnlSetOutBtn":
			value = AutoPilotDefine.EAutoPilotResourceId.AutoPilotGoBtnGroup;
			return true;
		case "UiItem_AutoPilot_Line":
			value = AutoPilotDefine.EAutoPilotResourceId.AutoPilotLineComp;
			return true;
		case "UiItem_AutocruiseMark":
			value = AutoPilotDefine.EAutoPilotResourceId.AutoPilotTrackMark;
			return true;
		case "UiView_MotorcycleAutoCruise":
			value = AutoPilotDefine.EAutoPilotResourceId.AutoPilotView;
			return true;
		case "UiItem_MotorAutoCruise":
			value = AutoPilotDefine.EAutoPilotResourceId.AutoPilotState;
			return true;
		default:
			value = AutoPilotDefine.EAutoPilotResourceId.AutoPilotNavBtn;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "UiItem_AutocruiseNavBtn", "PnlSetOutBtn", "UiItem_AutoPilot_Line", "UiItem_AutocruiseMark", "UiView_MotorcycleAutoCruise", "UiItem_MotorAutoCruise" };
	}

	public static AutoPilotDefine.EAutoPilotResourceId[] GetValues()
	{
		return new AutoPilotDefine.EAutoPilotResourceId[6]
		{
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotNavBtn,
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotGoBtnGroup,
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotLineComp,
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotTrackMark,
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotView,
			AutoPilotDefine.EAutoPilotResourceId.AutoPilotState
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "AutoPilotNavBtn", "AutoPilotGoBtnGroup", "AutoPilotLineComp", "AutoPilotTrackMark", "AutoPilotView", "AutoPilotState" };
	}
}
