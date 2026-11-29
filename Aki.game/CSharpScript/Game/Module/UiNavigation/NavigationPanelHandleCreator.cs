using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationPanelHandleCreator : IStaticVariableResetter
{
	private static Dictionary<string, Type>? _specialPanelHandleMap;

	private static Dictionary<string, Type> SpecialPanelHandleMap => _specialPanelHandleMap;

	static NavigationPanelHandleCreator()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void RegisterSpecialPanelHandle(string tag, Type ctor)
	{
		SpecialPanelHandleMap[tag] = ctor;
	}

	public static SpecialPanelHandleBase? GetPanelHandle(string tag)
	{
		if (!SpecialPanelHandleMap.TryGetValue(tag, out Type value))
		{
			value = SpecialPanelHandleMap["Default"];
			tag = "Default";
		}
		return Activator.CreateInstance(value, tag) as SpecialPanelHandleBase;
	}

	public static void CreateStaticDefaultValue()
	{
		_specialPanelHandleMap = new Dictionary<string, Type>();
	}

	public static void ResetStaticDefaultValue()
	{
		_specialPanelHandleMap = null;
	}
}
