namespace Aki.TDConfigMgr.Action;

public class TetrisThrowBlock_SetValue
{
	public string ShapeName;

	public int PosIndex;

	public int HeightIndex;

	public ETetrisRotation Rotation;

	public bool? IsDelayFall;

	public int? FallSpeed;

	public int? FallAcceleration;
}
