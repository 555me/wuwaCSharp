namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterOrbitalCameraControlByMoveT
{
	public EEnterOrbitalCameraType Type { get; set; }

	public string LevelSequence { get; set; }

	public float BlendInTime { get; set; }

	public float BlendOutTime { get; set; }

	public int BegEntity { get; set; }

	public int EndEntity { get; set; }

	public IEnterOrbitalCameraControlByMoveT()
	{
		Type = EEnterOrbitalCameraType.ControlByMove;
		LevelSequence = null;
		BlendInTime = 0f;
		BlendOutTime = 0f;
		BegEntity = 0;
		EndEntity = 0;
	}
}
