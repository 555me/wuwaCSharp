using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowDecorationChairConfigT
{
	public EFollowDecorationType Type { get; set; }

	public string Config { get; set; }

	public TTriggerShapeUnion CollisionDetectionRange { get; set; }

	public IFollowDecorationChairConfigT()
	{
		Type = EFollowDecorationType.Chair;
		Config = null;
		CollisionDetectionRange = null;
	}
}
