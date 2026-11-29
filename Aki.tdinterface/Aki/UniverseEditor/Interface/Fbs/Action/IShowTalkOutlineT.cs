namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowTalkOutlineT
{
	public int TextId { get; set; }

	public string TidOutline { get; set; }

	public string PlotLineKey { get; set; }

	public IShowTalkOutlineT()
	{
		TextId = 0;
		TidOutline = null;
		PlotLineKey = null;
	}
}
