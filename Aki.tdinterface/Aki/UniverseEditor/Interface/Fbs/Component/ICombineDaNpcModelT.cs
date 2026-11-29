using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICombineDaNpcModelT
{
	public ENpcModelType Type { get; set; }

	public string Da { get; set; }

	public List<string> InitialHiddenAttachTypes { get; set; }

	public byte NullMask { get; set; }

	public ICombineDaNpcModelT()
	{
		Type = ENpcModelType.Mesh;
		Da = null;
		InitialHiddenAttachTypes = null;
		NullMask = 0;
	}
}
