using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class MotorcycleMusicPlayerConfig : ConfigBase
{
	private static MotorcycleMusicPlayerConfig? _Instance;

	public static MotorcycleMusicPlayerConfig Instance => _Instance;

	public int GetFavoriteAlbumId()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomMusicCollectAlbum").Value;
	}

	public int GetDefaultAlbumId()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomMusicDefaultAlbum").Value;
	}

	public int GetFavoriteCountLimit()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomMusicCollectMaxCount").Value;
	}

	public float GetAlbumVelocity()
	{
		return ConfigCommonParamById.GetFloatConfig("MotorMusicUIVelocity") ?? 1f;
	}

	public float GetDragSwapSpeed()
	{
		return ConfigCommonParamById.GetFloatConfig("MotorMusicDragSwapSpeed") ?? 10f;
	}

	public (float, float) GetDragScrollSpeedRange()
	{
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("MotorMusicSortScrollSpeedRange");
		if (floatArrayConfig != null && floatArrayConfig.Count >= 2)
		{
			return (floatArrayConfig[0], floatArrayConfig[1]);
		}
		return (0.001f, 0.01f);
	}

	public int GetStartDelay()
	{
		return (int)Math.Round((ConfigCommonParamById.GetFloatConfig("MotorMusicStartDelay") ?? 1f) * 1000f);
	}

	public int GetFadeInTime()
	{
		return (int)Math.Round((ConfigCommonParamById.GetFloatConfig("MotorMusicStartFadein") ?? 1f) * 1000f);
	}

	public int GetFadeOutTime()
	{
		return (int)Math.Round((ConfigCommonParamById.GetFloatConfig("MotorMusicStartFadeout") ?? 1f) * 1000f);
	}

	public int GetMusicUnlockTipTime()
	{
		return (int)Math.Round((ConfigCommonParamById.GetFloatConfig("MotorMusicUnlockTipTime") ?? 3f) * 1000f);
	}

	public int GetInterruptDelay()
	{
		return (int)Math.Round(ConfigCommonParamById.GetFloatConfig("MotorMusicInterruptDelay").GetValueOrDefault() * 1000f);
	}

	public int GetRestartDelay()
	{
		return (int)Math.Round(ConfigCommonParamById.GetFloatConfig("MotorMusicRestartDelay").GetValueOrDefault() * 1000f);
	}

	public int GetRestartFadeInTime()
	{
		return (int)Math.Round((ConfigCommonParamById.GetFloatConfig("MotorMusicRestartFadein") ?? 1f) * 1000f);
	}

	public int GetInterruptFadeOutTime()
	{
		return (int)Math.Round((ConfigCommonParamById.GetFloatConfig("MotorMusicInterruptFadeout") ?? 1f) * 1000f);
	}

	public string GetScaleCurvePath()
	{
		return UiResourceConfig.Instance.GetResourcePath("AlbumScaleCurve");
	}

	public string GetAlphaCurvePath()
	{
		return UiResourceConfig.Instance.GetResourcePath("AlbumAlphaCurve");
	}

	public string GetRotateCurvePath()
	{
		return UiResourceConfig.Instance.GetResourcePath("AlbumRotateCurve");
	}

	public static MotorcycleMusicPlayerConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MotorcycleMusicPlayerConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorcycleMusicPlayerConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
