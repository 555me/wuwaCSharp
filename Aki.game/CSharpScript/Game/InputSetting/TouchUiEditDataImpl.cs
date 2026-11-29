namespace CSharpScript.Game.InputSetting;

public class TouchUiEditDataImpl : ITouchUiEditData
{
	public int StorageId { get; set; }

	public float OffsetX { get; set; }

	public float OffsetY { get; set; }

	public float Scale { get; set; }

	public float Alpha { get; set; }

	public int HierarchyIndex { get; set; }

	public bool Editable { get; set; }

	public bool DefaultSelect { get; set; }

	public bool ShouldCheckOverlap { get; set; }
}
