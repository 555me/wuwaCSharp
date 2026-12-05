using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class VisionDefine : IStaticVariableResetter
{
	public const int VISIONRAREGOLD = 3;

	public const int VISIONRAREPURPLE = 2;

	public const int VISIONRAREBLUE = 1;

	public const int CANNOTLEVELSUBQUALITY = 2;

	public static HashSet<string>? tabViewWithLock;

	static VisionDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		tabViewWithLock = new HashSet<string>
		{
			EUiTabViewName.VisionIdentifyView.ToString(),
			EUiTabViewName.VisionRefineTabView.ToString()
		};
	}

	public static void ResetStaticDefaultValue()
	{
		tabViewWithLock = null;
	}
}
