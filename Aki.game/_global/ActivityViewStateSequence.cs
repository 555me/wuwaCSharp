using System;
using System.Collections.Generic;

public class ActivityViewStateSequence : IStaticVariableResetter
{
	public static Dictionary<EActivityViewState, string[]> Value;

	static ActivityViewStateSequence()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Dictionary<EActivityViewState, string[]> dictionary = new Dictionary<EActivityViewState, string[]>();
		dictionary.Add(EActivityViewState.Side, new string[2] { "SideIn", "SideOut" });
		dictionary.Add(EActivityViewState.Global, new string[2] { "GlobalIn", "GlobalOut" });
		Value = dictionary;
	}

	public static void ResetStaticDefaultValue()
	{
		Value = null;
	}
}
