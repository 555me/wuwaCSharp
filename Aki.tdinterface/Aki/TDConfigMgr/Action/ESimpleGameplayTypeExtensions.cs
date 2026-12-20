using System;

namespace Aki.TDConfigMgr.Action;

public static class ESimpleGameplayTypeExtensions
{
	public static string ToEnumString(this ESimpleGameplayType value)
	{
		return value switch
		{
			ESimpleGameplayType.Cipher => "Cipher", 
			ESimpleGameplayType.SignalBreak => "SignalBreak", 
			ESimpleGameplayType.SundialPuzzle => "SundialPuzzle", 
			ESimpleGameplayType.SignalDevice => "SignalDevice", 
			ESimpleGameplayType.SignalDevice2 => "SignalDevice2", 
			ESimpleGameplayType.MorseCode => "MorseCode", 
			ESimpleGameplayType.RenjuChess => "RenjuChess", 
			ESimpleGameplayType.LifePoint => "LifePoint", 
			ESimpleGameplayType.BrokenRock => "BrokenRock", 
			ESimpleGameplayType.FishingRoulette => "FishingRoulette", 
			ESimpleGameplayType.DaolingAuthentication => "DaolingAuthentication", 
			ESimpleGameplayType.Reigns => "Reigns", 
			ESimpleGameplayType.TuningStand => "TuningStand", 
			ESimpleGameplayType.ItemInspection => "ItemInspection", 
			ESimpleGameplayType.TraceTracing => "TraceTracing", 
			ESimpleGameplayType.FindSunSpirit => "FindSunSpirit", 
			ESimpleGameplayType.ProjectorPuzzle => "ProjectorPuzzle", 
			ESimpleGameplayType.DollGrab => "DollGrab", 
			ESimpleGameplayType.DollGrabShowcase => "DollGrabShowcase", 
			ESimpleGameplayType.DaemonHack => "DaemonHack", 
			ESimpleGameplayType.ProjectionMachine => "ProjectionMachine", 
			ESimpleGameplayType.DragActor => "DragActor", 
			ESimpleGameplayType.WuWaGo => "WuWaGo", 
			ESimpleGameplayType.SheriffReasoning => "SheriffReasoning", 
			ESimpleGameplayType.WriteLetter => "WriteLetter", 
			ESimpleGameplayType.QteHourglass => "QteHourglass", 
			ESimpleGameplayType.SceneInspection => "SceneInspection", 
			ESimpleGameplayType.InstrumentQte => "InstrumentQte", 
			ESimpleGameplayType.PlayPiano => "PlayPiano", 
			ESimpleGameplayType.Dart => "Dart", 
			ESimpleGameplayType.FlowerSeaEscape => "FlowerSeaEscape", 
			ESimpleGameplayType.RideFlyingCar => "RideFlyingCar", 
			ESimpleGameplayType.FrequencyPaint => "FrequencyPaint", 
			ESimpleGameplayType.FrequencyDetect => "FrequencyDetect", 
			ESimpleGameplayType.FrequencyPaintPhoto => "FrequencyPaintPhoto", 
			ESimpleGameplayType.TurntableConnector => "TurntableConnector", 
			ESimpleGameplayType.GridPainting => "GridPainting", 
			ESimpleGameplayType.MechaRailParkour => "MechaRailParkour", 
			_ => value.ToString(), 
		};
	}

	public static ESimpleGameplayType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESimpleGameplayType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESimpleGameplayType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESimpleGameplayType.Cipher;
			return false;
		}
		switch (name)
		{
		case "Cipher":
			value = ESimpleGameplayType.Cipher;
			return true;
		case "SignalBreak":
			value = ESimpleGameplayType.SignalBreak;
			return true;
		case "SundialPuzzle":
			value = ESimpleGameplayType.SundialPuzzle;
			return true;
		case "SignalDevice":
			value = ESimpleGameplayType.SignalDevice;
			return true;
		case "SignalDevice2":
			value = ESimpleGameplayType.SignalDevice2;
			return true;
		case "MorseCode":
			value = ESimpleGameplayType.MorseCode;
			return true;
		case "RenjuChess":
			value = ESimpleGameplayType.RenjuChess;
			return true;
		case "LifePoint":
			value = ESimpleGameplayType.LifePoint;
			return true;
		case "BrokenRock":
			value = ESimpleGameplayType.BrokenRock;
			return true;
		case "FishingRoulette":
			value = ESimpleGameplayType.FishingRoulette;
			return true;
		case "DaolingAuthentication":
			value = ESimpleGameplayType.DaolingAuthentication;
			return true;
		case "Reigns":
			value = ESimpleGameplayType.Reigns;
			return true;
		case "TuningStand":
			value = ESimpleGameplayType.TuningStand;
			return true;
		case "ItemInspection":
			value = ESimpleGameplayType.ItemInspection;
			return true;
		case "TraceTracing":
			value = ESimpleGameplayType.TraceTracing;
			return true;
		case "FindSunSpirit":
			value = ESimpleGameplayType.FindSunSpirit;
			return true;
		case "ProjectorPuzzle":
			value = ESimpleGameplayType.ProjectorPuzzle;
			return true;
		case "DollGrab":
			value = ESimpleGameplayType.DollGrab;
			return true;
		case "DollGrabShowcase":
			value = ESimpleGameplayType.DollGrabShowcase;
			return true;
		case "DaemonHack":
			value = ESimpleGameplayType.DaemonHack;
			return true;
		case "ProjectionMachine":
			value = ESimpleGameplayType.ProjectionMachine;
			return true;
		case "DragActor":
			value = ESimpleGameplayType.DragActor;
			return true;
		case "WuWaGo":
			value = ESimpleGameplayType.WuWaGo;
			return true;
		case "SheriffReasoning":
			value = ESimpleGameplayType.SheriffReasoning;
			return true;
		case "WriteLetter":
			value = ESimpleGameplayType.WriteLetter;
			return true;
		case "QteHourglass":
			value = ESimpleGameplayType.QteHourglass;
			return true;
		case "SceneInspection":
			value = ESimpleGameplayType.SceneInspection;
			return true;
		case "InstrumentQte":
			value = ESimpleGameplayType.InstrumentQte;
			return true;
		case "PlayPiano":
			value = ESimpleGameplayType.PlayPiano;
			return true;
		case "Dart":
			value = ESimpleGameplayType.Dart;
			return true;
		case "FlowerSeaEscape":
			value = ESimpleGameplayType.FlowerSeaEscape;
			return true;
		case "RideFlyingCar":
			value = ESimpleGameplayType.RideFlyingCar;
			return true;
		case "FrequencyPaint":
			value = ESimpleGameplayType.FrequencyPaint;
			return true;
		case "FrequencyDetect":
			value = ESimpleGameplayType.FrequencyDetect;
			return true;
		case "FrequencyPaintPhoto":
			value = ESimpleGameplayType.FrequencyPaintPhoto;
			return true;
		case "TurntableConnector":
			value = ESimpleGameplayType.TurntableConnector;
			return true;
		case "GridPainting":
			value = ESimpleGameplayType.GridPainting;
			return true;
		case "MechaRailParkour":
			value = ESimpleGameplayType.MechaRailParkour;
			return true;
		default:
			value = ESimpleGameplayType.Cipher;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[38]
		{
			"Cipher", "SignalBreak", "SundialPuzzle", "SignalDevice", "SignalDevice2", "MorseCode", "RenjuChess", "LifePoint", "BrokenRock", "FishingRoulette",
			"DaolingAuthentication", "Reigns", "TuningStand", "ItemInspection", "TraceTracing", "FindSunSpirit", "ProjectorPuzzle", "DollGrab", "DollGrabShowcase", "DaemonHack",
			"ProjectionMachine", "DragActor", "WuWaGo", "SheriffReasoning", "WriteLetter", "QteHourglass", "SceneInspection", "InstrumentQte", "PlayPiano", "Dart",
			"FlowerSeaEscape", "RideFlyingCar", "FrequencyPaint", "FrequencyDetect", "FrequencyPaintPhoto", "TurntableConnector", "GridPainting", "MechaRailParkour"
		};
	}

	public static ESimpleGameplayType[] GetValues()
	{
		return new ESimpleGameplayType[38]
		{
			ESimpleGameplayType.Cipher,
			ESimpleGameplayType.SignalBreak,
			ESimpleGameplayType.SundialPuzzle,
			ESimpleGameplayType.SignalDevice,
			ESimpleGameplayType.SignalDevice2,
			ESimpleGameplayType.MorseCode,
			ESimpleGameplayType.RenjuChess,
			ESimpleGameplayType.LifePoint,
			ESimpleGameplayType.BrokenRock,
			ESimpleGameplayType.FishingRoulette,
			ESimpleGameplayType.DaolingAuthentication,
			ESimpleGameplayType.Reigns,
			ESimpleGameplayType.TuningStand,
			ESimpleGameplayType.ItemInspection,
			ESimpleGameplayType.TraceTracing,
			ESimpleGameplayType.FindSunSpirit,
			ESimpleGameplayType.ProjectorPuzzle,
			ESimpleGameplayType.DollGrab,
			ESimpleGameplayType.DollGrabShowcase,
			ESimpleGameplayType.DaemonHack,
			ESimpleGameplayType.ProjectionMachine,
			ESimpleGameplayType.DragActor,
			ESimpleGameplayType.WuWaGo,
			ESimpleGameplayType.SheriffReasoning,
			ESimpleGameplayType.WriteLetter,
			ESimpleGameplayType.QteHourglass,
			ESimpleGameplayType.SceneInspection,
			ESimpleGameplayType.InstrumentQte,
			ESimpleGameplayType.PlayPiano,
			ESimpleGameplayType.Dart,
			ESimpleGameplayType.FlowerSeaEscape,
			ESimpleGameplayType.RideFlyingCar,
			ESimpleGameplayType.FrequencyPaint,
			ESimpleGameplayType.FrequencyDetect,
			ESimpleGameplayType.FrequencyPaintPhoto,
			ESimpleGameplayType.TurntableConnector,
			ESimpleGameplayType.GridPainting,
			ESimpleGameplayType.MechaRailParkour
		};
	}

	public static string[] GetNames()
	{
		return new string[38]
		{
			"Cipher", "SignalBreak", "SundialPuzzle", "SignalDevice", "SignalDevice2", "MorseCode", "RenjuChess", "LifePoint", "BrokenRock", "FishingRoulette",
			"DaolingAuthentication", "Reigns", "TuningStand", "ItemInspection", "TraceTracing", "FindSunSpirit", "ProjectorPuzzle", "DollGrab", "DollGrabShowcase", "DaemonHack",
			"ProjectionMachine", "DragActor", "WuWaGo", "SheriffReasoning", "WriteLetter", "QteHourglass", "SceneInspection", "InstrumentQte", "PlayPiano", "Dart",
			"FlowerSeaEscape", "RideFlyingCar", "FrequencyPaint", "FrequencyDetect", "FrequencyPaintPhoto", "TurntableConnector", "GridPainting", "MechaRailParkour"
		};
	}
}
