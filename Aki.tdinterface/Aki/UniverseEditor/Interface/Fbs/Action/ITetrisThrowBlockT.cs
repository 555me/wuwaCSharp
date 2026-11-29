namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITetrisThrowBlockT
{
	public string ShapeName { get; set; }

	public int PosIndex { get; set; }

	public int HeightIndex { get; set; }

	public ETetrisRotation Rotation { get; set; }

	public bool IsDelayFall { get; set; }

	public int FallSpeed { get; set; }

	public int FallAcceleration { get; set; }

	public byte NullMask { get; set; }

	public ITetrisThrowBlockT()
	{
		ShapeName = null;
		PosIndex = 0;
		HeightIndex = 0;
		Rotation = ETetrisRotation.Origin;
		IsDelayFall = false;
		FallSpeed = 0;
		FallAcceleration = 0;
		NullMask = 0;
	}
}
