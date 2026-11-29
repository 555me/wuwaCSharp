namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhoneMessageConfigT
{
	public bool IsJumpToFirstOption { get; set; }

	public byte NullMask { get; set; }

	public IPhoneMessageConfigT()
	{
		IsJumpToFirstOption = false;
		NullMask = 0;
	}
}
