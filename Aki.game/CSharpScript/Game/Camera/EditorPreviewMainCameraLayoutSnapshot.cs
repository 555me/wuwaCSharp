namespace CSharpScript.Game.Camera;

internal class EditorPreviewMainCameraLayoutSnapshot
{
	public readonly Vector2D ViewLocation;

	public readonly Vector2D ViewSize;

	public readonly bool EnableScissorOffset;

	public EditorPreviewMainCameraLayoutSnapshot(Vector2D viewLocation, Vector2D viewSize, bool enableScissorOffset)
	{
		ViewLocation = viewLocation;
		ViewSize = viewSize;
		EnableScissorOffset = enableScissorOffset;
	}
}
