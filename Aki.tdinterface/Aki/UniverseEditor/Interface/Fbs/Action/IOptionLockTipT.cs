namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOptionLockTipT
{
	public string TidAppendText { get; set; }

	public string TidHintText { get; set; }

	public int AppendTextId { get; set; }

	public int HintTextId { get; set; }

	public byte NullMask { get; set; }

	public IOptionLockTipT()
	{
		TidAppendText = null;
		TidHintText = null;
		AppendTextId = 0;
		HintTextId = 0;
		NullMask = 0;
	}
}
