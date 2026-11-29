using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Cook;

public class CookDefine : IStaticVariableResetter
{
	public const int COOK_SEQUENCE_TIME_LENGTH = 300;

	public const string COOK_TYPE_TEXTURE_KEY = "T_CookingType";

	public const string INVENTORY_ACTIVE_COLOR = "aa9b6a";

	public const string INVENTORY_DEACTIVE_COLOR = "ece5d8";

	private static IReadOnlyList<EUiViewName>? _cookEntityCanChangeArray;

	public static IReadOnlyList<EUiViewName> CookEntityCanChangeArray => _cookEntityCanChangeArray;

	static CookDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_cookEntityCanChangeArray = new List<EUiViewName>
		{
			EUiViewName.CookMechanismRootView,
			EUiViewName.CookSchoolMechanismRootView
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_cookEntityCanChangeArray = null;
	}
}
