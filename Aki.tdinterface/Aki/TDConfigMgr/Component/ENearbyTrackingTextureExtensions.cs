using System;

namespace Aki.TDConfigMgr.Component;

public static class ENearbyTrackingTextureExtensions
{
	public static string ToEnumString(this ENearbyTrackingTexture value)
	{
		return value switch
		{
			ENearbyTrackingTexture.BigTeleporter => "BigTeleporter", 
			ENearbyTrackingTexture.SmallTeleporter => "SmallTeleporter", 
			ENearbyTrackingTexture.TreasureBox => "TreasureBox", 
			ENearbyTrackingTexture.TeleControl => "TeleControl", 
			ENearbyTrackingTexture.PhantomBox => "PhantomBox", 
			ENearbyTrackingTexture.DungeonKey => "DungeonKey", 
			ENearbyTrackingTexture.FishingSpectrum => "FishingSpectrum", 
			ENearbyTrackingTexture.Gongduola => "Gongduola", 
			ENearbyTrackingTexture.Paver => "Paver", 
			ENearbyTrackingTexture.DaemonHack => "DaemonHack", 
			ENearbyTrackingTexture.GiantGift => "GiantGift", 
			_ => value.ToString(), 
		};
	}

	public static ENearbyTrackingTexture FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENearbyTrackingTexture 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENearbyTrackingTexture value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENearbyTrackingTexture.BigTeleporter;
			return false;
		}
		switch (name)
		{
		case "BigTeleporter":
			value = ENearbyTrackingTexture.BigTeleporter;
			return true;
		case "SmallTeleporter":
			value = ENearbyTrackingTexture.SmallTeleporter;
			return true;
		case "TreasureBox":
			value = ENearbyTrackingTexture.TreasureBox;
			return true;
		case "TeleControl":
			value = ENearbyTrackingTexture.TeleControl;
			return true;
		case "PhantomBox":
			value = ENearbyTrackingTexture.PhantomBox;
			return true;
		case "DungeonKey":
			value = ENearbyTrackingTexture.DungeonKey;
			return true;
		case "FishingSpectrum":
			value = ENearbyTrackingTexture.FishingSpectrum;
			return true;
		case "Gongduola":
			value = ENearbyTrackingTexture.Gongduola;
			return true;
		case "Paver":
			value = ENearbyTrackingTexture.Paver;
			return true;
		case "DaemonHack":
			value = ENearbyTrackingTexture.DaemonHack;
			return true;
		case "GiantGift":
			value = ENearbyTrackingTexture.GiantGift;
			return true;
		default:
			value = ENearbyTrackingTexture.BigTeleporter;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[11]
		{
			"BigTeleporter", "SmallTeleporter", "TreasureBox", "TeleControl", "PhantomBox", "DungeonKey", "FishingSpectrum", "Gongduola", "Paver", "DaemonHack",
			"GiantGift"
		};
	}

	public static ENearbyTrackingTexture[] GetValues()
	{
		return new ENearbyTrackingTexture[11]
		{
			ENearbyTrackingTexture.BigTeleporter,
			ENearbyTrackingTexture.SmallTeleporter,
			ENearbyTrackingTexture.TreasureBox,
			ENearbyTrackingTexture.TeleControl,
			ENearbyTrackingTexture.PhantomBox,
			ENearbyTrackingTexture.DungeonKey,
			ENearbyTrackingTexture.FishingSpectrum,
			ENearbyTrackingTexture.Gongduola,
			ENearbyTrackingTexture.Paver,
			ENearbyTrackingTexture.DaemonHack,
			ENearbyTrackingTexture.GiantGift
		};
	}

	public static string[] GetNames()
	{
		return new string[11]
		{
			"BigTeleporter", "SmallTeleporter", "TreasureBox", "TeleControl", "PhantomBox", "DungeonKey", "FishingSpectrum", "Gongduola", "Paver", "DaemonHack",
			"GiantGift"
		};
	}
}
