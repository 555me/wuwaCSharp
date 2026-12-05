using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Controller;

public class PortalRenderCaptureParams(USceneCaptureComponent2D capture, FTransformDouble sourcePortalWorld, FTransformDouble targetPortalWorld, FVector sourcePortalBounds)
{
	public USceneCaptureComponent2D Capture = capture;

	public FTransformDouble SourcePortalWorld = sourcePortalWorld;

	public FTransformDouble TargetPortalWorld = targetPortalWorld;

	public FVector SourcePortalBounds = sourcePortalBounds;
}
