using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;
using Aki.UniverseEditor.Interface.Fbs.SyncBlock;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IBehaviorTreeFragmentT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public EFragmentType Type { get; set; }

	public int Id { get; set; }

	public string Description { get; set; }

	public int DungeonId { get; set; }

	public bool AutoUnbind { get; set; }

	public IBehaviorTreeT Tree { get; set; }

	public bool _IsSelectBt { get; set; }

	public List<string> _HighlightDataPaths { get; set; }

	public string _FocusDataPath { get; set; }

	public List<IPlaceholderT> _RemovedPlaceholders { get; set; }

	public byte NullMask { get; set; }

	public IBehaviorTreeFragmentT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		Type = EFragmentType.LevelPlay;
		Id = 0;
		Description = null;
		DungeonId = 0;
		AutoUnbind = false;
		Tree = null;
		_IsSelectBt = false;
		_HighlightDataPaths = null;
		_FocusDataPath = null;
		_RemovedPlaceholders = null;
		NullMask = 0;
	}
}
