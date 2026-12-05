namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IICenterTextTypeWriterT
{
	public ECenterTextShowAnim Type { get; set; }

	public int TextCountPerSecond { get; set; }

	public IICenterTextTypeWriterT()
	{
		Type = ECenterTextShowAnim.ShowAll;
		TextCountPerSecond = 0;
	}
}
