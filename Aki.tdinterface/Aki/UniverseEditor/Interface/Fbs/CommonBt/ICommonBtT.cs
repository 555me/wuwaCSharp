using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public int Id { get; set; }

	public string Name { get; set; }

	public int LevelId { get; set; }

	public string AssetPath { get; set; }

	public ICommonBtTreeT Tree { get; set; }

	public List<ICommonBtPlaceholderT> Placeholders { get; set; }

	public bool _IsSelectBt { get; set; }

	public bool _IsShowTaskId { get; set; }

	public List<string> _HighlightDataPaths { get; set; }

	public string _FocusDataPath { get; set; }

	public string _FocusPlaceholderName { get; set; }

	public byte NullMask { get; set; }

	public ICommonBtT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		Id = 0;
		Name = null;
		LevelId = 0;
		AssetPath = null;
		Tree = null;
		Placeholders = null;
		_IsSelectBt = false;
		_IsShowTaskId = false;
		_HighlightDataPaths = null;
		_FocusDataPath = null;
		_FocusPlaceholderName = null;
		NullMask = 0;
	}
}
