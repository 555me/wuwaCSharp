using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILiftFloorSeqMarkConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILiftFloorSeqMarkConfig Instance;

	private List<ILiftFloorSeqMark> _FloorMarksCache;

	private bool _FloorMarksInited;

	public virtual string SequencePath => Instance.SequencePath;

	public virtual List<ILiftFloorSeqMark> FloorMarks
	{
		get
		{
			if (_FloorMarksInited)
			{
				return _FloorMarksCache;
			}
			_FloorMarksInited = true;
			int floorMarksLength = Instance.FloorMarksLength;
			_FloorMarksCache = new List<ILiftFloorSeqMark>(floorMarksLength);
			for (int i = 0; i < floorMarksLength; i++)
			{
				_FloorMarksCache.Add(ILiftFloorSeqMark.Create(Instance.FloorMarks(i)));
			}
			return _FloorMarksCache;
		}
	}

	public static ILiftFloorSeqMarkConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ILiftFloorSeqMarkConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiftFloorSeqMarkConfig
		{
			Instance = instance.Value
		};
	}
}
