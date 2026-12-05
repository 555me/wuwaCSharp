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

public class PerfExceedReporter
{
	public bool Report(PerfExceedSubMetric subMetric, PerfExceedPayload payload, double durationMs)
	{
		if (!UKuroAnalytics.HasInstanceInitialized(0))
		{
			Log.Instance.Info((ELogModule)137, (ELogAuthor)37, "性能超标上报跳过：KuroData实例未初始化", new ReadOnlySpan<(string, object)>(("eventName", (object)payload.EventName)));
			return false;
		}
		string text = Json.Stringify((object)AssembleData(subMetric, payload, durationMs), (JsonSerializerOptions)null);
		if (string.IsNullOrEmpty(text))
		{
			Log.Instance.Error((ELogModule)137, (ELogAuthor)37, "性能超标上报序列化失败", new ReadOnlySpan<(string, object)>(("eventName", (object)payload.EventName)));
			return false;
		}
		bool flag = FKuroAnalyticsForCSharp.Track(payload.EventName, text, 0);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("eventName", payload.EventName);
		buffer[1] = ("result", flag);
		buffer[2] = ("json", (text.Length > 2000) ? (text.Substring(0, 2000) + "...") : text);
		instance.Info((ELogModule)137, (ELogAuthor)37, "性能超标上报", (ReadOnlySpan<(string, object)>)buffer);
		return flag;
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
			Log.Instance.Warn((ELogModule)137, (ELogAuthor)37, "性能超标上报未知字段忽略", new ReadOnlySpan<(string, object)>(("field", (object)key)));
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
