using System;
using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Game.Module.NetworkDetection;

[Model(0)]
public class NetworkDetectionModel : ModelBase
{
	public ILoginServersData? CurrentSelectServerData;

	public ILoginServersData? CurrentUiSelectSeverData;

	private double LastDoubleCheckTime;

	private static NetworkDetectionModel? _Instance;

	public static NetworkDetectionModel Instance => _Instance;

	public bool NeedInterruptDetectionDoubleCheckTips()
	{
		if ((double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 0.0010000000474974513 - LastDoubleCheckTime >= 5.0)
		{
			return true;
		}
		return false;
	}

	public void ConfirmInterruptDetection()
	{
		double lastDoubleCheckTime = (double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 0.0010000000474974513;
		LastDoubleCheckTime = lastDoubleCheckTime;
	}

	public void ResetInterruptDetectionCheckTime()
	{
		LastDoubleCheckTime = 0.0;
	}

	public string GetFinalErrorCodeString(IReadOnlyList<INetworkDetectionItemData> datas)
	{
		List<string> list = new List<string>();
		foreach (INetworkDetectionItemData data in datas)
		{
			if (!string.IsNullOrEmpty(data.ErrorCodeText))
			{
				list.Add(data.ErrorCodeText);
			}
		}
		return string.Join("\n", list);
	}

	public static NetworkDetectionModel GetOrCreateInstance()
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
		_Instance = new NetworkDetectionModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NetworkDetectionModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
