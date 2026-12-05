using System;
using System.Collections.Generic;

public class PersonalDefine : IStaticVariableResetter
{
	public const int MAX_SIGN_LENGTH = 40;

	public const int MAX_NAME_LENGTH = 12;

	public const string STOP_AUDIO_EVENT_NAME = "stop_gacha_role_audio";

	public static Dictionary<int, string> playerTitleQualityToColor;

	static PersonalDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		playerTitleQualityToColor = new Dictionary<int, string>
		{
			{ 0, "FFF7A0FF" },
			{ 1, "D3DEFFFF" },
			{ 2, "B19370FF" }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		playerTitleQualityToColor = null;
	}
}
