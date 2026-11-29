using System;
using System.Collections.Generic;

public class RoleSpecialCaseConfig : IStaticVariableResetter
{
	private static Dictionary<int, RoleSpecialCaseData>? _roleSpecialCaseMap;

	public static IReadOnlyDictionary<int, RoleSpecialCaseData> RoleSpecialCaseMap => _roleSpecialCaseMap;

	static RoleSpecialCaseConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Dictionary<int, RoleSpecialCaseData> dictionary = new Dictionary<int, RoleSpecialCaseData>();
		dictionary[1309] = new RoleSpecialCaseData
		{
			Tags = new string[1] { "角色.R2T1ThunderNanzhuMd10011.角色ui.雷漂泊者.男" }
		};
		dictionary[1310] = new RoleSpecialCaseData
		{
			Tags = new string[1] { "角色.R2T1ThunderNanzhuMd10011.角色ui.雷漂泊者.女" }
		};
		_roleSpecialCaseMap = dictionary;
	}

	public static void ResetStaticDefaultValue()
	{
		_roleSpecialCaseMap = null;
	}
}
