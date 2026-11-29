using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IKillMonster
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IKillMonster Instance;

	private List<IKillSingleMonster>? _SpecialTimeCache;

	private bool _SpecialTimeInited;

	public virtual int NormalAddTime => Instance.NormalAddTime;

	public virtual List<IKillSingleMonster>? SpecialTime
	{
		get
		{
			if (_SpecialTimeInited)
			{
				return _SpecialTimeCache;
			}
			_SpecialTimeInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int specialTimeLength = Instance.SpecialTimeLength;
			_SpecialTimeCache = new List<IKillSingleMonster>(specialTimeLength);
			for (int i = 0; i < specialTimeLength; i++)
			{
				_SpecialTimeCache.Add(IKillSingleMonster.Create(Instance.SpecialTime(i)));
			}
			return _SpecialTimeCache;
		}
	}

	public static IKillMonster Create(Aki.UniverseEditor.Interface.Fbs.Quest.IKillMonster? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IKillMonster
		{
			Instance = instance.Value
		};
	}
}
