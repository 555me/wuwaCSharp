using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockBlockTemplateT
{
	public ERollBlockBlockType BlockType { get; set; }

	public string TemplateId { get; set; }

	public string PhantomTemplateId { get; set; }

	public IVectorInfoT Size { get; set; }

	public IRollBlockBlockTemplateT()
	{
		BlockType = ERollBlockBlockType.Block1;
		TemplateId = null;
		PhantomTemplateId = null;
		Size = null;
	}
}
