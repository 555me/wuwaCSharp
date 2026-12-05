using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEditorConnectionConfigT
{
	public List<IConnectionGroupT> ConnectionGroups { get; set; }

	public IEditorConnectionConfigT()
	{
		ConnectionGroups = null;
	}
}
