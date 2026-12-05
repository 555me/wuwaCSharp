using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class ActivityRoadBookDefine : IStaticVariableResetter
{
	public static Dictionary<int, string> RoadBookPhantomColorText;

	static ActivityRoadBookDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RoadBookPhantomColorText = new Dictionary<int, string>
		{
			{ 0, "#5F5F62" },
			{ 1, "#384BFF" },
			{ 2, "#8A00FF" },
			{ 3, "#A7974D" },
			{ 4, "#BE1327" }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		RoadBookPhantomColorText = null;
	}
}
