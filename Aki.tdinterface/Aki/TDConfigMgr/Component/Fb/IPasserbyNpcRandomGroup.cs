using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcRandomGroup
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcRandomGroup Instance;

	private List<IPasserbyNpcStandPos> _StandPositionsCache;

	private bool _StandPositionsInited;

	public virtual int Weight => Instance.Weight;

	public virtual int NpcCount => Instance.NpcCount;

	public virtual List<IPasserbyNpcStandPos> StandPositions
	{
		get
		{
			if (_StandPositionsInited)
			{
				return _StandPositionsCache;
			}
			_StandPositionsInited = true;
			int standPositionsLength = Instance.StandPositionsLength;
			_StandPositionsCache = new List<IPasserbyNpcStandPos>(standPositionsLength);
			for (int i = 0; i < standPositionsLength; i++)
			{
				_StandPositionsCache.Add(IPasserbyNpcStandPos.Create(Instance.StandPositions(i)));
			}
			return _StandPositionsCache;
		}
	}

	public static IPasserbyNpcRandomGroup Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcRandomGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcRandomGroup
		{
			Instance = instance.Value
		};
	}
}
