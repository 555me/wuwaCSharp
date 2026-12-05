using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ILogicProgramSpecialProcess
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ILogicProgramSpecialProcess Instance;

	private List<IDisableUro> _SpecialProcessListCache;

	private bool _SpecialProcessListInited;

	public virtual List<IDisableUro> SpecialProcessList
	{
		get
		{
			if (_SpecialProcessListInited)
			{
				return _SpecialProcessListCache;
			}
			_SpecialProcessListInited = true;
			int specialProcessListLength = Instance.SpecialProcessListLength;
			_SpecialProcessListCache = new List<IDisableUro>(specialProcessListLength);
			for (int i = 0; i < specialProcessListLength; i++)
			{
				_SpecialProcessListCache.Add(IDisableUro.Create(Instance.SpecialProcessList(i)));
			}
			return _SpecialProcessListCache;
		}
	}

	public static ILogicProgramSpecialProcess Create(Aki.UniverseEditor.Interface.Fbs.Quest.ILogicProgramSpecialProcess? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILogicProgramSpecialProcess
		{
			Instance = instance.Value
		};
	}
}
