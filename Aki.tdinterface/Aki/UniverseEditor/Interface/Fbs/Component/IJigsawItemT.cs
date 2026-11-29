namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IJigsawItemT
{
	public bool Disabled { get; set; }

	public TFillConfigUnion FillCfg { get; set; }

	public byte NullMask { get; set; }

	public IJigsawItemT()
	{
		Disabled = false;
		FillCfg = null;
		NullMask = 0;
	}
}
