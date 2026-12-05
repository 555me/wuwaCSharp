using System;
using System.Collections.Generic;
using Aki.Config;

public class ReportConfig : Singleton
{
	private static ReportConfig? _instance;

	public static ReportConfig Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ReportConfig();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public IReadOnlyList<ReportPlayerInfo> GetReportConfigList()
	{
		return ConfigReportPlayerInfoAll.GetConfigList(true);
	}

	public Nullable GetBanInfoById(int id)
	{
		return ConfigBanInfoById.GetConfig(id, true);
	}

	public Nullable GetBanInfoByTypeAndReason(int typeId, int reasonId)
	{
		return ConfigBanInfoByTypeAndReason.GetConfig(typeId, reasonId, true);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ReportConfig? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ReportConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
