using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityPrefabElementT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public IEntityDataT EntityData { get; set; }

	public byte NullMask { get; set; }

	public IEntityPrefabElementT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		EntityData = null;
		NullMask = 0;
	}
}
