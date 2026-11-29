namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICenterTextShowTypeT
{
	public ECenterTextShowAnim Type { get; set; }

	public ICenterTextShowTypeT()
	{
		Type = ECenterTextShowAnim.ShowAll;
	}
}
