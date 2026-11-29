namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ITurntableConnectorTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public string MeshPath { get; set; }

	public byte NullMask { get; set; }

	public ITurntableConnectorTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		MeshPath = null;
		NullMask = 0;
	}
}
