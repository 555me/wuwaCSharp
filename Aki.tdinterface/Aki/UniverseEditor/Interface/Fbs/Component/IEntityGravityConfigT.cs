using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityGravityConfigT
{
	public TGravityDirectionUnion GravityDirection { get; set; }

	public bool SpecifyGravityLoad { get; set; }

	public bool SpecifyGravityLock { get; set; }

	public byte NullMask { get; set; }

	public IEntityGravityConfigT()
	{
		GravityDirection = null;
		SpecifyGravityLoad = false;
		SpecifyGravityLock = false;
		NullMask = 0;
	}
}
