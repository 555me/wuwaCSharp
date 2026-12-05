using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.AdventureGuide;

public class MatTypeDes : IStaticVariableResetter
{
	private static Dictionary<EMatType, string>? _values;

	public static Dictionary<EMatType, string> Values => _values;

	static MatTypeDes()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_values = new Dictionary<EMatType, string>
		{
			[EMatType.All] = "AdventureMatType_All",
			[EMatType.Weapon] = "AdventureMatType_Weapon",
			[EMatType.Character] = "AdventureMatType_Character",
			[EMatType.Experience] = "AdventureMatType_Experience"
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_values = null;
	}
}
