namespace CSharpScript.Game.Camera;

internal class EditorPreviewCameraOwnership
{
	public string? OwnerId;

	public CameraModelInstance? CameraModel;

	public EditorPreviewCameraOwnership(string ownerId, CameraModelInstance cameraModel)
	{
		OwnerId = ownerId;
		CameraModel = cameraModel;
	}
}
