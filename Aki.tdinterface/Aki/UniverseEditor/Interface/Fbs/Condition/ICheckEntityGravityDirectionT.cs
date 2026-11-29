using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityGravityDirectionT
{
	public ECondition Type { get; set; }

	public TCheckTargetUnion Target { get; set; }

	public TGravityDirectionUnion GravityDirection { get; set; }

	public bool IsNotInTargetDirection { get; set; }

	public byte NullMask { get; set; }

	public ICheckEntityGravityDirectionT()
	{
		Type = ECondition.CompareVar;
		Target = null;
		GravityDirection = null;
		IsNotInTargetDirection = false;
		NullMask = 0;
	}
}
