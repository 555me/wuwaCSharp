using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class ISubBehaviorTreeFile_SetValue
{
	public int Id;

	public string ParentUid;

	public IBehaviorTree Tree;

	public List<string>? Children;

	public List<string>? Reference;

	public List<string>? WeakReference;

	public string _name;

	public string _path;

	public List<string>? EdTextRef;
}
