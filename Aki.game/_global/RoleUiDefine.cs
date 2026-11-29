using System;
using System.Collections.Generic;

public class RoleUiDefine : IStaticVariableResetter
{
	public static Dictionary<ERoleSystemMode, IRoleSystemUiParams>? roleSystemModeUiParam;

	static RoleUiDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		roleSystemModeUiParam = new Dictionary<ERoleSystemMode, IRoleSystemUiParams>
		{
			{
				ERoleSystemMode.Trial,
				new RoleSystemUiParams
				{
					RoleListButton = true,
					RoleListButtonRedDot = false,
					RoleList = true,
					RoleListNeedTrial = true,
					RoleListRedDot = false,
					TabRedDot = false,
					TeachBtn = true,
					SwitchSkin = false,
					BackgroundMusicSwitch = false
				}
			},
			{
				ERoleSystemMode.Normal,
				new RoleSystemUiParams
				{
					RoleListButton = true,
					RoleListButtonRedDot = true,
					RoleList = true,
					RoleListNeedTrial = true,
					RoleListRedDot = true,
					TabRedDot = true,
					TeachBtn = true,
					SwitchSkin = true,
					BackgroundMusicSwitch = true
				}
			},
			{
				ERoleSystemMode.Preview,
				new RoleSystemUiParams
				{
					RoleListButton = true,
					RoleListButtonRedDot = false,
					RoleList = true,
					RoleListNeedTrial = false,
					RoleListRedDot = false,
					TabRedDot = false,
					TeachBtn = false,
					SwitchSkin = false,
					BackgroundMusicSwitch = false
				}
			},
			{
				ERoleSystemMode.RoleNewJoin,
				new RoleSystemUiParams
				{
					RoleListButton = false,
					RoleListButtonRedDot = false,
					RoleList = true,
					RoleListNeedTrial = false,
					RoleListRedDot = false,
					TabRedDot = false,
					TeachBtn = false,
					SwitchSkin = false,
					BackgroundMusicSwitch = false
				}
			},
			{
				ERoleSystemMode.SpecialTrial,
				new RoleSystemUiParams
				{
					RoleListButton = true,
					RoleListButtonRedDot = false,
					RoleList = true,
					RoleListNeedTrial = true,
					RoleListRedDot = false,
					TabRedDot = false,
					TeachBtn = true,
					SwitchSkin = false,
					BackgroundMusicSwitch = false
				}
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		roleSystemModeUiParam = null;
	}
}
