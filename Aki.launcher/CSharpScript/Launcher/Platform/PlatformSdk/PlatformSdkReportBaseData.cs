using System;
using System.Text.Json;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformSdkReportBaseData : IStaticVariableResetter
{
	private const string PROJECT_ID = "Aki";

	private const int GLOBALSDKTYPEVALUE = 2;

	private static string BasePkgId;

	private static string BasePkgName;

	private static string BaseChannelId;

	private static string BaseChannelName;

	private static string BaseChannelOp;

	private static string BaseLanguage;

	private static string BaseRoleName;

	private static string BaseServerName;

	private static string BaseServerId;

	private static string BaseRoleId;

	private static string LoginId;

	private static string BaseGameVersion;

	private static string BaseSdkVersion;

	private static string BaseDid;

	private static string BaseUserId;

	private static string BaseInitTime;

	private static string BaseGameId;

	private static string BaseAccessId;

	private static long BasePuid;

	public long event_time_ms;

	public int event_id;

	public string event_name = "";

	public string event_uuid = "";

	public string did = "";

	public string language = "";

	public string timezone = "";

	public string user_id = "";

	public string game_id = "";

	public string game_name = "Aki";

	public string pkg_id = "";

	public string pkg_name = "";

	public string channel_id = "";

	public string channel_name = "";

	public string channel_op = "";

	public string role_id = "";

	public string role_name = "";

	public string server_id = "";

	public string server_name = "";

	public string sdk_version = "";

	public string game_version = "";

	public string login_id = "";

	public string os = "PS5";

	public string last_phone_open_ts = "";

	public int sdk_type = 2;

	public string psn_access_id = "";

	public long puid;

	static PlatformSdkReportBaseData()
	{
		BasePkgId = "";
		BasePkgName = "";
		BaseChannelId = "";
		BaseChannelName = "";
		BaseChannelOp = "";
		BaseLanguage = "";
		BaseRoleName = "";
		BaseServerName = "";
		BaseServerId = "";
		BaseRoleId = "";
		LoginId = "";
		BaseGameVersion = "";
		BaseSdkVersion = "";
		BaseDid = "";
		BaseUserId = "";
		BaseInitTime = "";
		BaseGameId = "";
		BaseAccessId = "";
		BasePuid = 0L;
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		BasePkgId = "";
		BasePkgName = "";
		BaseChannelId = "";
		BaseChannelName = "";
		BaseChannelOp = "";
		BaseLanguage = "";
		BaseRoleName = "";
		BaseServerName = "";
		BaseServerId = "";
		BaseRoleId = "";
		LoginId = "";
		BaseGameVersion = "";
		BaseSdkVersion = "";
		BaseDid = "";
		BaseUserId = "";
		BaseInitTime = "";
		BaseGameId = "";
		BaseAccessId = "";
		BasePuid = 0L;
	}

	public PlatformSdkReportBaseData()
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		event_uuid = ((object)UKismetGuidLibrary.NewGuid()/*cast due to constrained. prefix*/).ToString();
		language = BaseLanguage;
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		double totalHours = TimeZoneInfo.Local.GetUtcOffset(utcNow).TotalHours;
		timezone = ((totalHours >= 0.0) ? $"+{totalHours}" : $"{totalHours}");
		pkg_id = BasePkgId;
		pkg_name = BasePkgName;
		channel_id = BaseChannelId;
		channel_name = BaseChannelName;
		channel_op = BaseChannelOp;
		role_id = BaseRoleId;
		role_name = BaseRoleName;
		server_id = BaseServerId;
		server_name = BaseServerName;
		login_id = LoginId;
		game_version = BaseGameVersion;
		sdk_version = BaseSdkVersion;
		did = BaseDid;
		event_time_ms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		last_phone_open_ts = BaseInitTime;
		user_id = BaseUserId;
		game_id = BaseGameId;
		psn_access_id = BaseAccessId;
		puid = BasePuid;
	}

	public virtual string GetReportEventName()
	{
		return event_name;
	}

	public virtual string GetCpReportEventName()
	{
		return "cp_" + event_name;
	}

	public virtual string GetReportData()
	{
		return LauncherJson.Stringify(this, new JsonSerializerOptions
		{
			IncludeFields = true
		});
	}

	public static void InitSdkBaseValue(string pkg_id, string pkg_name, string channel_id, string channel_name, string channel_op, string language, string loginId, string gameVersion, string sdkVersion, string did, string initTime, string gameId, string accessId)
	{
		BasePkgId = pkg_id;
		BasePkgName = pkg_name;
		BaseChannelId = channel_id;
		BaseChannelName = channel_name;
		BaseChannelOp = channel_op;
		LoginId = loginId;
		BaseGameVersion = gameVersion;
		BaseSdkVersion = sdkVersion;
		BaseDid = did;
		BaseInitTime = initTime;
		BaseGameId = gameId;
		BaseAccessId = accessId;
		ChangeLanguage(language);
	}

	public static void SetCuid(string cuid)
	{
		BaseUserId = cuid;
	}

	public static void SetPuid(long puid)
	{
		BasePuid = puid;
	}

	public static long GetPuid()
	{
		return BasePuid;
	}

	public static void ChangeLanguage(string language)
	{
		BaseLanguage = language;
	}

	public static void InitSdkRoleValue(string role_id, string role_name, string server_id, string server_name)
	{
		BaseRoleId = role_id;
		BaseRoleName = role_name;
		BaseServerId = server_id;
		BaseServerName = server_name;
	}
}
