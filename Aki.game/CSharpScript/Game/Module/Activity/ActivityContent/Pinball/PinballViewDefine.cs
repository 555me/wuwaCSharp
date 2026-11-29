using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Level;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball;

public class PinballViewDefine : IStaticVariableResetter
{
	public static Dictionary<string, (Func<PinballMainChildViewBase>, string)>? pinballMainChildViewCreateInfo;

	static PinballViewDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		pinballMainChildViewCreateInfo = new Dictionary<string, (Func<PinballMainChildViewBase>, string)>
		{
			["PinballMainView"] = (() => new PinballMainView(), "UiView_PinballMain"),
			["PinballLevelView"] = (() => new PinballLevelView(), "UiView_PinballLevel"),
			["PinballTowerLevelView"] = (() => new PinballTowerLevelView(), "UiView_PinballTowerLevel"),
			["PinballDailyLevelView"] = (() => new PinballDailyLevelView(), "UiView_PinballDailyLevel")
		};
	}

	public static void ResetStaticDefaultValue()
	{
		pinballMainChildViewCreateInfo = null;
	}
}
