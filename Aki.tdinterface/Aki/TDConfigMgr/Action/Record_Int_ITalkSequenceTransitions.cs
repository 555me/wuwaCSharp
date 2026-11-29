using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class Record_Int_ITalkSequenceTransitions
{
	private Aki.TDConfigMgr.Action.Fb.Record_Int_ITalkSequenceTransitions FbInstance;

	private List<ITalkSequenceTransition> _ValuesCache;

	private bool _ValuesInited;

	public virtual int Key => FbInstance.Key;

	public virtual List<ITalkSequenceTransition> Values
	{
		get
		{
			if (_ValuesInited)
			{
				return _ValuesCache;
			}
			_ValuesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ITalkSequenceTransition> values = FbInstance.Values;
				if (values != null)
				{
					_ValuesCache = new List<ITalkSequenceTransition>(values.Count);
					for (int i = 0; i < values.Count; i++)
					{
						_ValuesCache.Add(ITalkSequenceTransition.Create(values[i]));
					}
				}
			}
			return _ValuesCache;
		}
	}

	public static Record_Int_ITalkSequenceTransitions Create(Aki.TDConfigMgr.Action.Fb.Record_Int_ITalkSequenceTransitions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new Record_Int_ITalkSequenceTransitions
		{
			FbInstance = instance
		};
	}
}
