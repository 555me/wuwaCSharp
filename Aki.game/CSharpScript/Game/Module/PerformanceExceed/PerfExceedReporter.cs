using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.Area;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Game.Module.PerformanceExceed;

public class PerfExceedReporter : IStaticVariableResetter
{
	public const int INSTANCE_INDEX = 299;

	public const string APP_ID = "773a58b321b8462e8431e0b3010bb3d3";

	public const string SERVER_URL = "https://aki-cn-sdklog.kurogames.com";

	private bool OwnsInstance;

	[StaticVariableRuleIgnore]
	private static readonly string[] IgnoredMapPrefixes;

	[StaticVariableRuleIgnore]
	private static readonly string[] IgnoredMapPaths;

	private static string? CachedMapPath;

	private static bool CachedMapIgnored;

	static PerfExceedReporter()
	{
		IgnoredMapPrefixes = new string[3] { "/Game/Aki/Map/WPMapTest/", "/Game/Aki/Map/FightTest/", "/Game/Aki/Map/NotInFinalPackage/" };
		IgnoredMapPaths = new string[3] { "/Game/Aki/Map/Startup/NetTest", "/Game/Aki/Map/LevelWB/FightPlayTest", "/Game/Aki/Map/NPCTestMap" };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CachedMapPath = null;
		CachedMapIgnored = false;
	}

	public static void ResetStaticDefaultValue()
	{
		CachedMapPath = null;
		CachedMapIgnored = false;
	}

	public static bool IsIgnoredMap(string? mapPath)
	{
		if (string.Equals(mapPath, CachedMapPath, StringComparison.Ordinal))
		{
			return CachedMapIgnored;
		}
		CachedMapPath = mapPath;
		CachedMapIgnored = MatchesIgnoredMap(mapPath);
		return CachedMapIgnored;
	}

	private static bool MatchesIgnoredMap(string? mapPath)
	{
		if (string.IsNullOrWhiteSpace(mapPath))
		{
			return false;
		}
		string text = mapPath.Trim().Replace('\\', '/');
		int num = text.IndexOf('\'');
		string text2;
		int num2;
		if (num >= 0)
		{
			text2 = text;
			num2 = num + 1;
			text = text2.Substring(num2, text2.Length - num2).TrimEnd('\'');
		}
		int num3 = text.LastIndexOf('/');
		text2 = text;
		num2 = num3 + 1;
		string text3 = text2.Substring(num2, text2.Length - num2).Split('.')[0];
		if (text3.StartsWith("UEDPIE_", StringComparison.OrdinalIgnoreCase))
		{
			int num4 = text3.IndexOf('_', "UEDPIE_".Length);
			if (num4 >= 0)
			{
				string text4 = text3;
				int length = "UEDPIE_".Length;
				if (int.TryParse(text4.Substring(length, num4 - length), out num2))
				{
					text2 = text3;
					num2 = num4 + 1;
					text3 = text2.Substring(num2, text2.Length - num2);
				}
			}
		}
		text = text.Substring(0, num3 + 1) + text3;
		string[] ignoredMapPrefixes = IgnoredMapPrefixes;
		foreach (string value in ignoredMapPrefixes)
		{
			if (text.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		ignoredMapPrefixes = IgnoredMapPaths;
		foreach (string value2 in ignoredMapPrefixes)
		{
			if (text.Equals(value2, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public bool Report(PerfExceedSubMetric subMetric, PerfExceedPayload payload, double durationMs)
	{
		if (!PerfExceedDefaults.IsEnabled || IsIgnoredMap(GameModeModel.Instance.MapPath) || !EnsureInstance())
		{
			return false;
		}
		string text = Json.Stringify((object)AssembleData(subMetric, payload, durationMs), (JsonSerializerOptions)null);
		if (string.IsNullOrEmpty(text))
		{
			Log.Instance.Error((ELogModule)140, (ELogAuthor)37, "性能超标上报序列化失败", new ReadOnlySpan<(string, object)>(("eventName", (object)payload.EventName)));
			return false;
		}
		bool flag = FKuroAnalyticsForCSharp.Track(payload.EventName, text, 299);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("eventName", payload.EventName);
		buffer[1] = ("result", flag);
		buffer[2] = ("instanceIndex", 299);
		buffer[3] = ("appId", "773a58b321b8462e8431e0b3010bb3d3");
		buffer[4] = ("json", (text.Length > 2000) ? (text.Substring(0, 2000) + "...") : text);
		instance.Info((ELogModule)140, (ELogAuthor)37, "性能超标上报提交SDK", (ReadOnlySpan<(string, object)>)buffer);
		return flag;
	}

	private bool EnsureInstance()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		if (!UKuroAnalytics.HasInstanceInitialized(299))
		{
			FKACreateInstanceParam val = new FKACreateInstanceParam
			{
				Index = 299,
				ServerUrl = "https://aki-cn-sdklog.kurogames.com",
				AppId = "773a58b321b8462e8431e0b3010bb3d3",
				DistinctId = UKuroAnalytics.GetMachineID(),
				LogDisplayName = "PerfExceed",
				Mode = (KAMode)0,
				SaveMode = (EKASaveMode)0,
				MaxNumInBatch = 20,
				FlushTimeInterval = 30f,
				bUseUtf8 = true,
				bLogInitEnable = true,
				bRuntimeInstance = true,
				ExitWaitTime = 1f,
				MaxPendingLog = 1000,
				SendHttpTimeout = 10000f,
				bExitFlush = true,
				CalibrateIntervalTime = 10f,
				bCalibratedStopTimer = true,
				bEnableCompressPlusOneLen = false
			};
			if (!UKuroAnalytics.CreateSimpleInstance(ref val))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("instanceIndex", 299);
				buffer[1] = ("appId", "773a58b321b8462e8431e0b3010bb3d3");
				instance.Error((ELogModule)140, (ELogAuthor)37, "性能超标KuroData实例创建失败", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			OwnsInstance = true;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("instanceIndex", 299);
			buffer2[1] = ("appId", "773a58b321b8462e8431e0b3010bb3d3");
			buffer2[2] = ("serverUrl", "https://aki-cn-sdklog.kurogames.com");
			instance2.Info((ELogModule)140, (ELogAuthor)37, "性能超标KuroData实例已创建", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (!MatchesDestination())
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
			buffer3[0] = ("instanceIndex", 299);
			buffer3[1] = ("expectedAppId", "773a58b321b8462e8431e0b3010bb3d3");
			buffer3[2] = ("actualAppId", UKuroAnalytics.GetAppId(299));
			buffer3[3] = ("actualServerUrl", UKuroAnalytics.GetServerUrl(299));
			instance3.Error((ELogModule)140, (ELogAuthor)37, "性能超标上报跳过：KuroData实例目标冲突", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		return true;
	}

	private static bool MatchesDestination()
	{
		if (UKuroAnalytics.GetAppId(299) == "773a58b321b8462e8431e0b3010bb3d3")
		{
			return UKuroAnalytics.GetServerUrl(299) == "https://aki-cn-sdklog.kurogames.com";
		}
		return false;
	}

	public void Clear()
	{
		if (OwnsInstance && UKuroAnalytics.HasInstanceInitialized(299) && MatchesDestination())
		{
			UKuroAnalytics.DestroyInstance(299, true);
		}
		OwnsInstance = false;
	}

	public static PerfExceedDataBase AssembleData(PerfExceedSubMetric subMetric, PerfExceedPayload payload, double durationMs)
	{
		PerfExceedDataBase perfExceedDataBase = CreateData(subMetric);
		FillCommonFields(perfExceedDataBase, durationMs);
		foreach (KeyValuePair<string, object> field in payload.Fields)
		{
			FillField(perfExceedDataBase, field.Key, field.Value);
		}
		return perfExceedDataBase;
	}

	public static PerfExceedDataBase CreateData(PerfExceedSubMetric subMetric)
	{
		return subMetric switch
		{
			PerfExceedSubMetric.Particles => (PerfExceedDataBase)new PerfExceedParticlesData(), 
			PerfExceedSubMetric.Emitters => new PerfExceedEmittersData(), 
			PerfExceedSubMetric.Active => new PerfExceedActiveData(), 
			PerfExceedSubMetric.Scalability => new PerfExceedScalabilityData(), 
			_ => new PerfExceedParticlesData(), 
		};
	}

	private static void FillCommonFields(PerfExceedDataBase data, double durationMs)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		string s_metric;
		if (data is PerfExceedParticlesData)
		{
			s_metric = "niagara_particles";
		}
		else if (data is PerfExceedEmittersData)
		{
			s_metric = "niagara_emitters";
		}
		else if (data is PerfExceedActiveData)
		{
			s_metric = "niagara_active";
		}
		else
		{
			s_metric = ((!(data is PerfExceedScalabilityData)) ? "niagara_unknown" : "niagara_scalability");
		}
		data.s_metric = s_metric;
		data.s_player_id = PlayerInfoModel.Instance.GetId()?.ToString() ?? "0";
		data.s_unique_id = PlayerInfoModel.Instance.GetAccountName() ?? "";
		data.s_world_level = WorldLevelModel.Instance.CurWorldLevel.ToString();
		data.s_player_level = "";
		data.s_region = "";
		data.s_client_platform = KuroApplication.IniPlatformName();
		data.s_net_status = ((object)PlatformModel.Instance.GetNetStatus()/*cast due to constrained. prefix*/).ToString();
		data.s_client_version = BaseConfigController.Instance.GetVersionString();
		data.s_platform = LoginModel.Instance.Platform;
		data.s_device_id = GetDeviceId();
		data.i_duration_ms = (long)durationMs;
		data.s_report_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		data.i_role_id = PlayerInfoModel.Instance.GetPlayerRoleId();
		FillMapFields(data);
		FillPositionFields(data);
		FillCameraFields(data);
	}

	private static string GetDeviceId()
	{
		try
		{
			if (KuroSdkController.Instance.CanUseSdk())
			{
				return UKuroSDKManager.GetBasicInfo().DeviceId ?? "";
			}
		}
		catch
		{
		}
		return "";
	}

	private static void FillMapFields(PerfExceedDataBase data)
	{
		string mapPath = GameModeModel.Instance.MapPath;
		data.s_map_id = mapPath ?? "";
		data.s_map_name = ResolveMapName(mapPath);
		data.s_area_name = "";
		try
		{
			data.s_area_name = AreaModel.Instance.AreaName ?? "";
		}
		catch
		{
		}
	}

	public static string ResolveMapName(string? mapPath)
	{
		if (!string.IsNullOrEmpty(mapPath))
		{
			string[] array = mapPath.Split(new char[2] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 0)
			{
				return Path.GetFileNameWithoutExtension(array[^1]);
			}
		}
		return "";
	}

	private static void FillCameraFields(PerfExceedDataBase data)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		try
		{
			Rotator cameraRotation = CameraController.Instance.GetCameraRotation(new Rotator());
			data.f_cam_yaw = cameraRotation.Yaw;
			data.f_cam_pitch = cameraRotation.Pitch;
		}
		catch
		{
		}
	}

	private static void FillPositionFields(PerfExceedDataBase data)
	{
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val != null)
		{
			data.f_pos_x = (float)val.X;
			data.f_pos_y = (float)val.Y;
			data.f_pos_z = (float)val.Z;
		}
	}

	public static void FillField(PerfExceedDataBase data, string key, object value)
	{
		switch (key)
		{
		case "s_metric":
			data.s_metric = value.ToString() ?? "";
			break;
		case "i_total_active":
			data.i_total_active = ToInt(value);
			break;
		case "i_total_scalability":
			data.i_total_scalability = ToInt(value);
			break;
		case "i_total_particles":
			data.i_total_particles = ToInt(value);
			break;
		case "i_total_emitters":
			data.i_total_emitters = ToInt(value);
			break;
		case "i_threshold":
			data.i_threshold = ToInt(value);
			break;
		case "s_top1_asset":
			data.s_top1_asset = value.ToString() ?? "";
			break;
		case "i_top1_count":
			data.i_top1_count = ToInt(value);
			break;
		case "s_top10_json":
			data.s_top10_json = value.ToString() ?? "";
			break;
		default:
			Log.Instance.Warn((ELogModule)140, (ELogAuthor)37, "性能超标上报未知字段忽略", new ReadOnlySpan<(string, object)>(("field", (object)key)));
			break;
		}
	}

	private static int ToInt(object value)
	{
		if (value is int)
		{
			return (int)value;
		}
		if (!int.TryParse(value.ToString(), out var result))
		{
			return 0;
		}
		return result;
	}
}
