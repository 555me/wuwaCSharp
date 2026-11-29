namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowTrackComponentT
{
	public bool Disabled { get; set; }

	public float Range { get; set; }

	public int SplineEntityId { get; set; }

	public TFollowTrackEndOptionUnion EndType { get; set; }

	public byte NullMask { get; set; }

	public IFollowTrackComponentT()
	{
		Disabled = false;
		Range = 0f;
		SplineEntityId = 0;
		EndType = null;
		NullMask = 0;
	}
}
