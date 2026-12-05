using System;
using System.Collections.Generic;

public class MotorcycleMusicPlayerDefine : IStaticVariableResetter
{
	public static Dictionary<EMotorMusicPlayMode, string> motorMusicPlayModeIcon;

	public static Dictionary<EMotorMusicPlayMode, string> motorPlayModeName;

	static MotorcycleMusicPlayerDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		motorMusicPlayModeIcon = new Dictionary<EMotorMusicPlayMode, string>
		{
			{
				EMotorMusicPlayMode.Order,
				"SP_BtnPlayerFuncSequential"
			},
			{
				EMotorMusicPlayMode.Random,
				"SP_BtnPlayerFuncRandom"
			},
			{
				EMotorMusicPlayMode.Repeat,
				"SP_BtnPlayerFuncSingle"
			}
		};
		motorPlayModeName = new Dictionary<EMotorMusicPlayMode, string>
		{
			{
				EMotorMusicPlayMode.Order,
				"MotorMusicTips04"
			},
			{
				EMotorMusicPlayMode.Random,
				"MotorMusicTips03"
			},
			{
				EMotorMusicPlayMode.Repeat,
				"MotorMusicTips02"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		motorMusicPlayModeIcon = null;
		motorPlayModeName = null;
	}
}
