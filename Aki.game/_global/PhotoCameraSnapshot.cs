using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoCameraSnapshot
{
	public int ModeId;

	public PhotoLensPart? Lens;

	public PhotoOptionPart? Options;

	public PhotoTemplatePart? Template;

	public static PhotoCameraSnapshot Create(int modeId, EPhotoSnapshotParts parts)
	{
		return new PhotoCameraSnapshot
		{
			ModeId = modeId,
			Lens = (parts.HasFlag(EPhotoSnapshotParts.Lens) ? new PhotoLensPart() : null),
			Options = (parts.HasFlag(EPhotoSnapshotParts.Options) ? new PhotoOptionPart() : null),
			Template = (parts.HasFlag(EPhotoSnapshotParts.Template) ? new PhotoTemplatePart() : null)
		};
	}

	public void Capture()
	{
		Lens?.Capture();
		Options?.Capture();
		Template?.Capture();
	}

	public void Apply()
	{
		Template?.Apply();
	}

	public PhotoCameraLensState? GetPendingLens()
	{
		return Lens?.ToLensState();
	}
}
