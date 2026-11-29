namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipT
{
	public TCommonTipOptionUnion TipOption { get; set; }

	public int Duration { get; set; }

	public string Token { get; set; }

	public byte NullMask { get; set; }

	public ICommonTipT()
	{
		TipOption = null;
		Duration = 0;
		Token = null;
		NullMask = 0;
	}
}
