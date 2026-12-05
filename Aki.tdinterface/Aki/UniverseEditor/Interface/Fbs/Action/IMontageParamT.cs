namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMontageParamT
{
	public IMontageIdT MontageId { get; set; }

	public bool IsLoop { get; set; }

	public bool KeepPose { get; set; }

	public float DelayTime { get; set; }

	public byte NullMask { get; set; }

	public IMontageParamT()
	{
		MontageId = null;
		IsLoop = false;
		KeepPose = false;
		DelayTime = 0f;
		NullMask = 0;
	}
}
