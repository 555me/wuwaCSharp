using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class Record_Int_ITalkSequenceTransitions
{
	private Aki.UniverseEditor.Interface.Fbs.Action.Record_Int_ITalkSequenceTransitions Instance;

	private List<ITalkSequenceTransition> _ValuesCache;

	private bool _ValuesInited;

	public virtual int Key => Instance.Key;

	public virtual List<ITalkSequenceTransition> Values
	{
		get
		{
			if (_ValuesInited)
			{
				return _ValuesCache;
			}
			_ValuesInited = true;
			int valuesLength = Instance.ValuesLength;
			_ValuesCache = new List<ITalkSequenceTransition>(valuesLength);
			for (int i = 0; i < valuesLength; i++)
			{
				_ValuesCache.Add(ITalkSequenceTransition.Create(Instance.Values(i)));
			}
			return _ValuesCache;
		}
	}

	public static Record_Int_ITalkSequenceTransitions Create(Aki.UniverseEditor.Interface.Fbs.Action.Record_Int_ITalkSequenceTransitions? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new Record_Int_ITalkSequenceTransitions
		{
			Instance = instance.Value
		};
	}
}
