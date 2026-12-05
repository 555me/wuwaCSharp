using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.EditorObject;

public class IEditorObjectT
{
	public TEditorObjectType ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public byte NullMask { get; set; }

	public IEditorObjectT()
	{
		ObjType = TEditorObjectType.BehaviorTreeFragment;
		Children = null;
		Reference = null;
		WeakReference = null;
		NullMask = 0;
	}
}
