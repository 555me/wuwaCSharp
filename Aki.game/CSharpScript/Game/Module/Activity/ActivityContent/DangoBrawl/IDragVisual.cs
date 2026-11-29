using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public interface IDragVisual
{
	int SourceUid { get; }

	int ConfigId { get; }

	EDragSourceKind Source { get; }

	EDangoBrawlTemplateType TemplateType { get; }

	EDangoBrawlRotate Rotate { get; set; }

	IDangoBrawlDraggableView DraggableItem { get; }

	DragPayloadFollower[] Followers { get; }

	FVector2D DragAnchorOffset { get; set; }

	FVector2D GetLguiTopLeft();

	void MoveTo(FVector2D lguiPos);

	void Destroy();
}
