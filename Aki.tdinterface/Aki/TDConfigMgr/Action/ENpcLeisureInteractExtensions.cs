using System;

namespace Aki.TDConfigMgr.Action;

public static class ENpcLeisureInteractExtensions
{
	public static string ToEnumString(this ENpcLeisureInteract value)
	{
		return value switch
		{
			ENpcLeisureInteract.SitDown => "SitDown", 
			ENpcLeisureInteract.Swing => "Swing", 
			ENpcLeisureInteract.SwingGetUp => "SwingGetUp", 
			ENpcLeisureInteract.ExitCurrentInteract => "ExitCurrentInteract", 
			ENpcLeisureInteract.BezierMove => "BezierMove", 
			_ => value.ToString(), 
		};
	}

	public static ENpcLeisureInteract FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENpcLeisureInteract 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENpcLeisureInteract value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENpcLeisureInteract.SitDown;
			return false;
		}
		switch (name)
		{
		case "SitDown":
			value = ENpcLeisureInteract.SitDown;
			return true;
		case "Swing":
			value = ENpcLeisureInteract.Swing;
			return true;
		case "SwingGetUp":
			value = ENpcLeisureInteract.SwingGetUp;
			return true;
		case "ExitCurrentInteract":
			value = ENpcLeisureInteract.ExitCurrentInteract;
			return true;
		case "BezierMove":
			value = ENpcLeisureInteract.BezierMove;
			return true;
		default:
			value = ENpcLeisureInteract.SitDown;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "SitDown", "Swing", "SwingGetUp", "ExitCurrentInteract", "BezierMove" };
	}

	public static ENpcLeisureInteract[] GetValues()
	{
		return new ENpcLeisureInteract[5]
		{
			ENpcLeisureInteract.SitDown,
			ENpcLeisureInteract.Swing,
			ENpcLeisureInteract.SwingGetUp,
			ENpcLeisureInteract.ExitCurrentInteract,
			ENpcLeisureInteract.BezierMove
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "SitDown", "Swing", "SwingGetUp", "ExitCurrentInteract", "BezierMove" };
	}
}
