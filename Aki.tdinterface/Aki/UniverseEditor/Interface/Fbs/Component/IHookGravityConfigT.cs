using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookGravityConfigT
{
	public TGravityDirectionUnion GravityDirection { get; set; }

	public int SafePointId { get; set; }

	public int CameraLookAtPointId { get; set; }

	public byte NullMask { get; set; }

	public IHookGravityConfigT()
	{
		GravityDirection = null;
		SafePointId = 0;
		CameraLookAtPointId = 0;
		NullMask = 0;
	}
}
