using System;

public static class EMapExploreToolUseTipIdExtensions
{
	public static string ToEnumString(this EMapExploreToolUseTipId value)
	{
		return value switch
		{
			EMapExploreToolUseTipId.MapExploreToolDeploySuccess => "ExploreDeploySuccess", 
			EMapExploreToolUseTipId.SoundBoxUseReachLimit => "ShengXiaDetectTip", 
			_ => value.ToString(), 
		};
	}

	public static EMapExploreToolUseTipId FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMapExploreToolUseTipId 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMapExploreToolUseTipId value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMapExploreToolUseTipId.MapExploreToolDeploySuccess;
			return false;
		}
		if (!(name == "ExploreDeploySuccess"))
		{
			if (name == "ShengXiaDetectTip")
			{
				value = EMapExploreToolUseTipId.SoundBoxUseReachLimit;
				return true;
			}
			value = EMapExploreToolUseTipId.MapExploreToolDeploySuccess;
			return false;
		}
		value = EMapExploreToolUseTipId.MapExploreToolDeploySuccess;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ExploreDeploySuccess", "ShengXiaDetectTip" };
	}

	public static EMapExploreToolUseTipId[] GetValues()
	{
		return new EMapExploreToolUseTipId[2]
		{
			EMapExploreToolUseTipId.MapExploreToolDeploySuccess,
			EMapExploreToolUseTipId.SoundBoxUseReachLimit
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "MapExploreToolDeploySuccess", "SoundBoxUseReachLimit" };
	}
}
