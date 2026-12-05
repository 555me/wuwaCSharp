using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRecallEntityGroup
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRecallEntityGroup Instance;

	private List<int> _EntitiesCache;

	private bool _EntitiesInited;

	public virtual int Index => Instance.Index;

	public virtual string Source => Instance.Source;

	public virtual int LevelId => Instance.LevelId;

	public virtual List<int> Entities
	{
		get
		{
			if (_EntitiesInited)
			{
				return _EntitiesCache;
			}
			_EntitiesInited = true;
			int entitiesLength = Instance.EntitiesLength;
			_EntitiesCache = new List<int>(entitiesLength);
			for (int i = 0; i < entitiesLength; i++)
			{
				_EntitiesCache.Add(Instance.Entities(i));
			}
			return _EntitiesCache;
		}
	}

	public static IRecallEntityGroup Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRecallEntityGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecallEntityGroup
		{
			Instance = instance.Value
		};
	}
}
