namespace CSharpScript.Game.InputSetting;

public interface ITouchUiEditData
{
	int StorageId { get; set; }

	float OffsetX { get; set; }

	float OffsetY { get; set; }

	float Scale { get; set; }

	float Alpha { get; set; }

	int HierarchyIndex { get; set; }

	bool Editable { get; set; }

	bool DefaultSelect { get; set; }

	bool ShouldCheckOverlap { get; set; }
}
