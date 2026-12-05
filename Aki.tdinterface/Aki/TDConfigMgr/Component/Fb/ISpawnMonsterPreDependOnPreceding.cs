using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpawnMonsterPreDependOnPreceding : ISpawnMonsterPreConditonType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterPreDependOnPreceding Instance;

	private List<int> _IdsCache;

	private bool _IdsInited;

	public override ESpawnMonsterPreCondition Type => (ESpawnMonsterPreCondition)Instance.Type;

	public virtual List<int> Ids
	{
		get
		{
			if (_IdsInited)
			{
				return _IdsCache;
			}
			_IdsInited = true;
			int idsLength = Instance.IdsLength;
			_IdsCache = new List<int>(idsLength);
			for (int i = 0; i < idsLength; i++)
			{
				_IdsCache.Add(Instance.Ids(i));
			}
			return _IdsCache;
		}
	}

	public static ISpawnMonsterPreDependOnPreceding Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterPreDependOnPreceding? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpawnMonsterPreDependOnPreceding
		{
			Instance = instance.Value
		};
	}
}
