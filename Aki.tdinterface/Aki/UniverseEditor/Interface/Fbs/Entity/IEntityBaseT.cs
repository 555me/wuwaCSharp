using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityBaseT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public string Name { get; set; }

	public string BlueprintType { get; set; }

	public TComponentsDataT ComponentsData { get; set; }

	public byte NullMask { get; set; }

	public IEntityBaseT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		Name = null;
		BlueprintType = null;
		ComponentsData = null;
		NullMask = 0;
	}
}
