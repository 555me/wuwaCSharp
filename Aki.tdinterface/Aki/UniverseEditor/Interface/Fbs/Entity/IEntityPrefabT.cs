using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityPrefabT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public int PrefabId { get; set; }

	public string Name { get; set; }

	public List<IEntityPrefabElementT> Entities { get; set; }

	public string BpPath { get; set; }

	public int _SelectedEntityId { get; set; }

	public byte NullMask { get; set; }

	public IEntityPrefabT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		PrefabId = 0;
		Name = null;
		Entities = null;
		BpPath = null;
		_SelectedEntityId = 0;
		NullMask = 0;
	}
}
