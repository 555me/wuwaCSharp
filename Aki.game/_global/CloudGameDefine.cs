using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class CloudGameDefine : IStaticVariableResetter
{
	private static Regex? _cloudGamePlatformRegex;

	private static Regex? _cloudGameDeviceRegex;

	private static Regex? _cloudGameDpiRegex;

	private static Regex? _cloudGameDeviceScreenResolution;

	private static Regex? _cloudGameScreenResolution;

	private static Regex? _cloudGameIsWeb;

	public const int CLOUD_GAME_DEFAULT_DPI = 180;

	private static Dictionary<string, float[]>? _deviceMarginMap;

	private static IReadOnlyList<float>? _defaultDeviceMargin;

	public const int CLOUD_GAME_DEFAULT_SCREEN_WIDTH = 1920;

	public const int CLOUD_GAME_DEFAULT_SCREEN_HEIGHT = 1080;

	public static Regex CloudGamePlatformRegex => _cloudGamePlatformRegex;

	public static Regex CloudGameDeviceRegex => _cloudGameDeviceRegex;

	public static Regex CloudGameDpiRegex => _cloudGameDpiRegex;

	public static Regex CloudGameDeviceScreenResolution => _cloudGameDeviceScreenResolution;

	public static Regex CloudGameScreenResolution => _cloudGameScreenResolution;

	public static Regex CloudGameIsWeb => _cloudGameIsWeb;

	public static Dictionary<string, float[]> DeviceMarginMap => _deviceMarginMap;

	public static IReadOnlyList<float> DefaultDeviceMargin => _defaultDeviceMargin;

	static CloudGameDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_cloudGamePlatformRegex = new Regex("-CloudGamePlatform=([^\\s]+)");
		_cloudGameDeviceRegex = new Regex("-Device=([^\\s]+)");
		_cloudGameDpiRegex = new Regex("-Dpi=([^\\s]+)");
		_cloudGameDeviceScreenResolution = new Regex("-DeviceScreenResolution=(\\d+)x(\\d+)");
		_cloudGameScreenResolution = new Regex("Res=(\\d+)x(\\d+)");
		_cloudGameIsWeb = new Regex("-IsWeb=([^\\s]+)");
		Dictionary<string, float[]> dictionary = new Dictionary<string, float[]>();
		dictionary["iPhone15,2"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["iPhone15,3"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["ELS-AN00"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["PGU110"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["iPhone16,1"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["iPhone16,2"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["ANA-AN00"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["ELS-AN10"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["JER-TN20"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["WLZ-AN00"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["OXF-AN00"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["OXF-AN10"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["iPhone17,1"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["iPhone17,2"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["iPhone17,3"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["iPhone17,4"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		dictionary["iPhone17,5"] = new float[4] { 5.4f, 0f, 4f, 0.8f };
		_deviceMarginMap = dictionary;
		_defaultDeviceMargin = new _003C_003Ez__ReadOnlyArray<float>(new float[4] { 3f, 0f, 2.7f, 0.8f });
	}

	public static void ResetStaticDefaultValue()
	{
		_cloudGamePlatformRegex = null;
		_cloudGameDeviceRegex = null;
		_cloudGameDpiRegex = null;
		_cloudGameDeviceScreenResolution = null;
		_cloudGameScreenResolution = null;
		_cloudGameIsWeb = null;
		_deviceMarginMap = null;
		_defaultDeviceMargin = null;
	}
}
