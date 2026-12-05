using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcTemplateSourceT
{
	public EPasserbyNpcSource Type { get; set; }

	public List<string> TemplateIds { get; set; }

	public IPasserbyNpcTemplateSourceT()
	{
		Type = EPasserbyNpcSource.Template;
		TemplateIds = null;
	}
}
