namespace CSharpScript.Game.Module.Roguelike;

public class ElementInfo
{
	public int ElementId;

	public int Count;

	public string? Name;

	public bool IsPreview;

	public ElementInfo(int elementId, int count, string? name = null)
	{
		ElementId = elementId;
		Count = count;
		Name = name;
		IsPreview = false;
	}
}
