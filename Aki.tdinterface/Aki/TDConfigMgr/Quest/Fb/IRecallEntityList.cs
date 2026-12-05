using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRecallEntityList
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRecallEntityList Instance;

	private List<int> _EntityListCache;

	private bool _EntityListInited;

	public virtual int LevelId => Instance.LevelId;

	public virtual List<int> EntityList
	{
		get
		{
			if (_EntityListInited)
			{
				return _EntityListCache;
			}
			_EntityListInited = true;
			int entityListLength = Instance.EntityListLength;
			_EntityListCache = new List<int>(entityListLength);
			for (int i = 0; i < entityListLength; i++)
			{
				_EntityListCache.Add(Instance.EntityList(i));
			}
			return _EntityListCache;
		}
	}

	public static IRecallEntityList Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRecallEntityList? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecallEntityList
		{
			Instance = instance.Value
		};
	}
}
