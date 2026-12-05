namespace CSharpScript.Game.InputSetting;

public static class InputBindingDefine
{
	[StaticVariableRuleIgnore]
	public static readonly EInputBindingType[] inputBindingTypesArray = new EInputBindingType[2]
	{
		EInputBindingType.Original,
		EInputBindingType.Motor
	};
}
