using System;
using System.Collections.Generic;

public class UiModelAnsPreHideConfig : IStaticVariableResetter
{
	private static List<string>? _preHideOnAnsEndEffects;

	public static IReadOnlyList<string> PreHideOnAnsEndEffects => _preHideOnAnsEndEffects;

	static UiModelAnsPreHideConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_preHideOnAnsEndEffects = new List<string> { "DA_Fx_Group_Stand_Ring01", "DA_Fx_Group_Stand_Ring02" };
	}

	public static void ResetStaticDefaultValue()
	{
		_preHideOnAnsEndEffects = null;
	}
}
