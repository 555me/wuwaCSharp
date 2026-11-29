namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICaptureElementalBoxT
{
	public TControlElementalBoxTypeUnion CtrlConfig { get; set; }

	public TElementalBoxTargetPosTypeUnion TargetPosConfig { get; set; }

	public float MoveSpeed { get; set; }

	public ICaptureElementalBoxT()
	{
		CtrlConfig = null;
		TargetPosConfig = null;
		MoveSpeed = 0f;
	}
}
