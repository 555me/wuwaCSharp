namespace CSharpScript.Game.Camera;

internal class EditorPreviewOwnedCamera
{
	public string? CameraName;

	public CameraModelInstance? CameraModel;

	public EditorPreviewOwnedCamera(string cameraName, CameraModelInstance cameraModel)
	{
		CameraName = cameraName;
		CameraModel = cameraModel;
	}
}
