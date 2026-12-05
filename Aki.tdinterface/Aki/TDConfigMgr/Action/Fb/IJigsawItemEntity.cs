using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IJigsawItemEntity : IResetEntityConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IJigsawItemEntity Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public override EResetEntityType Type => (EResetEntityType)Instance.Type;

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public static IJigsawItemEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.IJigsawItemEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IJigsawItemEntity
		{
			Instance = instance.Value
		};
	}
}
