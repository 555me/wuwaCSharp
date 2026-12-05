namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayAttribute : IDropCatchGameplayAttribute
{
	private float FinalValue;

	private readonly string AttrName;

	private readonly float BaseValue;

	public DropCatchGameplayAttribute(string attrName, float baseValue)
	{
		AttrName = attrName;
		BaseValue = baseValue;
		FinalValue = BaseValue;
	}

	public float GetBaseValue()
	{
		return BaseValue;
	}

	public float GetFinalValue()
	{
		return FinalValue;
	}

	public void SetFinalValue(float value)
	{
		FinalValue = value;
	}

	public string GetAttrName()
	{
		return AttrName;
	}

	public void Reset()
	{
		FinalValue = BaseValue;
	}
}
