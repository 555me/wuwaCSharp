namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISpringArmFixConfigT
{
	public bool LeftRightFix { get; set; }

	public bool ForwardBackFix { get; set; }

	public bool UpDownFix { get; set; }

	public byte NullMask { get; set; }

	public ISpringArmFixConfigT()
	{
		LeftRightFix = false;
		ForwardBackFix = false;
		UpDownFix = false;
		NullMask = 0;
	}
}
