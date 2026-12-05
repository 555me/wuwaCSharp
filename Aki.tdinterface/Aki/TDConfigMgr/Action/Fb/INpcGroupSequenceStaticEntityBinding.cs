using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcGroupSequenceStaticEntityBinding : INpcGroupSequenceBindingBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequenceStaticEntityBinding Instance;

	private List<int> _ActorsCache;

	private bool _ActorsInited;

	public override ENpcGroupSequenceBindingType Type => (ENpcGroupSequenceBindingType)Instance.Type;

	public virtual List<int> Actors
	{
		get
		{
			if (_ActorsInited)
			{
				return _ActorsCache;
			}
			_ActorsInited = true;
			int actorsLength = Instance.ActorsLength;
			_ActorsCache = new List<int>(actorsLength);
			for (int i = 0; i < actorsLength; i++)
			{
				_ActorsCache.Add(Instance.Actors(i));
			}
			return _ActorsCache;
		}
	}

	public static INpcGroupSequenceStaticEntityBinding Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequenceStaticEntityBinding? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcGroupSequenceStaticEntityBinding
		{
			Instance = instance.Value
		};
	}
}
