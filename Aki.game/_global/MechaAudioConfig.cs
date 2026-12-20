using System;
using Aki.Config;

[Config(0)]
public class MechaAudioConfig : ConfigBase
{
	private const int DEFAULT_AUDIO_ID = 1;

	private static MechaAudioConfig? _Instance;

	public static MechaAudioConfig Instance => _Instance;

	public Nullable GetAudioConfig()
	{
		return ConfigMechaAudioById.GetConfig(1, true);
	}

	public Nullable GetAudioRule(EMechaAudioType type)
	{
		return ConfigMechaAudioRulesById.GetConfig((int)type, true);
	}

	public string? GetVoiceEvent(MechaAudio config, EMechaAudioType type)
	{
		return type switch
		{
			EMechaAudioType.Dodge => config.DodgeEvent, 
			EMechaAudioType.Death => config.DeathEvent, 
			EMechaAudioType.EnterWater => config.EnterWaterEvent, 
			EMechaAudioType.LeaveWater => config.LeaveWaterEvent, 
			EMechaAudioType.HoverUp => config.HoverUpEvent, 
			EMechaAudioType.HoverDown => config.HoverDownEvent, 
			EMechaAudioType.Stunt => config.StuntEvent, 
			EMechaAudioType.OpenTreasureBox => config.OpenTreasureBoxEvent, 
			EMechaAudioType.ForbiddenArea => config.ForbiddenAreaEvent, 
			EMechaAudioType.MechaOnlyArea => config.MechaOnlyAreaEvent, 
			EMechaAudioType.SpeedLimitArea => config.SpeedLimitAreaEvent, 
			EMechaAudioType.EnterBattle => config.EnterBattleEvent, 
			EMechaAudioType.KillTarget => config.KillTargetEvent, 
			EMechaAudioType.RedNameArea => config.RedNameAreaEvent, 
			_ => null, 
		};
	}

	public static MechaAudioConfig GetOrCreateInstance()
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
		_Instance = new MechaAudioConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechaAudioConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
