namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITextStyleT
{
	public TCenterTextShowAnimUnion ShowAnim { get; set; }

	public EFontSize FontSize { get; set; }

	public ETextAlign TextAlign { get; set; }

	public ETextHorizontal TextHorizontal { get; set; }

	public byte NullMask { get; set; }

	public ITextStyleT()
	{
		ShowAnim = null;
		FontSize = EFontSize.Small;
		TextAlign = ETextAlign.Top;
		TextHorizontal = ETextHorizontal.Left;
		NullMask = 0;
	}
}
