using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class GameSettingsLevelRender : Singleton
{
	private readonly Dictionary<int, string> LevelRenderSettingCommands = new Dictionary<int, string>
	{
		{ 1, "r.Shadow.EnableCSMStable" },
		{ 2, "r.MotionBlur.OuterScale" },
		{ 3, "r.AllowHardwareOcclusion" },
		{ 4, "r.Kuro.HideLandscape" }
	};

	private readonly Dictionary<int, float> LevelRenderSettingCommandsDefaultValue = new Dictionary<int, float>
	{
		{ 1, 1f },
		{ 2, 1f },
		{ 3, 1f },
		{ 4, 0f }
	};

	public Stat? SetLevelRenderSettingsStat;

	public Stat? RevertLevelRenderSettingsStat;

	private static GameSettingsLevelRender? _instance;

	public static GameSettingsLevelRender Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameSettingsLevelRender();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	protected override bool OnInit()
	{
		SetLevelRenderSettingsStat = Stat.Create("Render_LevelRenderSettingsManager_SetLevelRenderSettings", "", "");
		RevertLevelRenderSettingsStat = Stat.Create("Render_LevelRenderSettingsManager_RevertLevelRenderSettings", "", "");
		return true;
	}

	public void SetLevelRenderSettings()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		object obj;
		InstanceDungeon val;
		if (!instanceDungeon.HasValue)
		{
			obj = null;
		}
		else
		{
			val = instanceDungeon.GetValueOrDefault();
			obj = val.RenderSettings();
		}
		if (obj == null)
		{
			return;
		}
		val = GameModeModel.Instance.InstanceDungeon.Value;
		foreach (int key in val.RenderSettings().Keys)
		{
			val = GameModeModel.Instance.InstanceDungeon.Value;
			if (val.RenderSettings().TryGetValue(key, out var value) && LevelRenderSettingCommands.TryGetValue(key, out string value2))
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"{value2} {value}", (APlayerController)null);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("设置", value2);
				buffer[1] = ("为", value);
				instance.Info((ELogModule)24, (ELogAuthor)60, "进入特殊副本-调整渲染参数", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public void RevertLevelRenderSetting()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		object obj;
		InstanceDungeon val;
		if (!instanceDungeon.HasValue)
		{
			obj = null;
		}
		else
		{
			val = instanceDungeon.GetValueOrDefault();
			obj = val.RenderSettings();
		}
		if (obj == null)
		{
			return;
		}
		val = GameModeModel.Instance.InstanceDungeon.Value;
		foreach (int key in val.RenderSettings().Keys)
		{
			if (LevelRenderSettingCommandsDefaultValue.TryGetValue(key, out var value) && LevelRenderSettingCommands.TryGetValue(key, out string value2))
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"{value2} {value}", (APlayerController)null);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("设置", value2);
				buffer[1] = ("为", value);
				instance.Info((ELogModule)24, (ELogAuthor)60, "退出特殊副本-调整渲染参数", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		GameSettingsLevelRender? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static GameSettingsLevelRender()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
