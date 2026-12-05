using System.Collections.Generic;

namespace Aki.TDConfigMgr.EditorObject;

public class IEditorObject_SetValue
{
	public TEditorObjectType ObjType;

	public List<string>? Children;

	public List<string>? Reference;

	public List<string>? WeakReference;

	public string? EdPlannedBranch;

	public List<string>? EdTextRef;

	public List<string>? _children;

	public List<string>? _reference;
}
