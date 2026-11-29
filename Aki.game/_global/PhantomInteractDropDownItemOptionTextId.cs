using System;

public class PhantomInteractDropDownItemOptionTextId : IStaticVariableResetter
{
	public static string[] TextIds;

	static PhantomInteractDropDownItemOptionTextId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TextIds = new string[3] { "PhantomDisplay_SelectAll", "PhantomDisplay_SelectSpecial", "PhantomDisplay_SelectCommon" };
	}

	public static void ResetStaticDefaultValue()
	{
		TextIds = null;
	}
}
