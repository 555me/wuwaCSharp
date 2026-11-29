using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.MovieMode;

public class MovieModeModel : ModelBase
{
	public int MovieModeHideUiTimeThreshold;

	private readonly HashSet<string> FreezeReason = new HashSet<string>();

	private static MovieModeModel? _Instance;

	public bool IsFreezingUi => FreezeReason.Count > 0;

	public static MovieModeModel Instance => _Instance;

	protected override bool OnInit()
	{
		InitParameters();
		return true;
	}

	private void InitParameters()
	{
		MovieModeHideUiTimeThreshold = ConfigCommonParamById.GetIntConfig("MovieModeHideUiTimeThreshold") ?? 1;
		MovieModeHideUiTimeThreshold *= 1000;
	}

	public void FreezeUi(string reason)
	{
		FreezeReason.Add(reason);
	}

	public void UnFreezeUi(string reason)
	{
		FreezeReason.Remove(reason);
	}

	protected override bool OnClear()
	{
		return true;
	}

	public static MovieModeModel GetOrCreateInstance()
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
		_Instance = new MovieModeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MovieModeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
