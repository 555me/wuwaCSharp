using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay;

public class ActionSetSeqCameraTransform : ActionParams
{
	public Transform? Transform;

	public float? Fov;

	public float? Aperture;

	public float? FocalLength;

	public float? FocusDistance;
}
