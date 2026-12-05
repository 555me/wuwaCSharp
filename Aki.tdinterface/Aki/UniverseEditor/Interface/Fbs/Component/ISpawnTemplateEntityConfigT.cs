using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnTemplateEntityConfigT
{
	public string TemplateBpType { get; set; }

	public IVectorInfoT PosOffset { get; set; }

	public IVectorInfoT RotOffset { get; set; }

	public List<ETemplateEntityGroupType> GroupTypes { get; set; }

	public byte NullMask { get; set; }

	public ISpawnTemplateEntityConfigT()
	{
		TemplateBpType = null;
		PosOffset = null;
		RotOffset = null;
		GroupTypes = null;
		NullMask = 0;
	}
}
