using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISubBehaviorTreeFileT
{
	public int Id { get; set; }

	public string ParentUid { get; set; }

	public IBehaviorTreeT Tree { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public string _Name { get; set; }

	public string _Path { get; set; }

	public byte NullMask { get; set; }

	public ISubBehaviorTreeFileT()
	{
		Id = 0;
		ParentUid = null;
		Tree = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		_Name = null;
		_Path = null;
		NullMask = 0;
	}
}
