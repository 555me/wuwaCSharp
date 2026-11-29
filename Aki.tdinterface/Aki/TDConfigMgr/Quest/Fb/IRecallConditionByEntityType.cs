using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRecallConditionByEntityType : IRecallConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRecallConditionByEntityType Instance;

	private List<string> _EntityTypesCache;

	private bool _EntityTypesInited;

	private List<int> _AreaIdsCache;

	private bool _AreaIdsInited;

	public override ERecallConditionType Type => (ERecallConditionType)Instance.Type;

	public override ERecallOperation Operation => (ERecallOperation)Instance.Operation;

	public virtual List<string> EntityTypes
	{
		get
		{
			if (_EntityTypesInited)
			{
				return _EntityTypesCache;
			}
			_EntityTypesInited = true;
			int entityTypesLength = Instance.EntityTypesLength;
			_EntityTypesCache = new List<string>(entityTypesLength);
			for (int i = 0; i < entityTypesLength; i++)
			{
				_EntityTypesCache.Add(Instance.EntityTypes(i));
			}
			return _EntityTypesCache;
		}
	}

	public virtual List<int> AreaIds
	{
		get
		{
			if (_AreaIdsInited)
			{
				return _AreaIdsCache;
			}
			_AreaIdsInited = true;
			int areaIdsLength = Instance.AreaIdsLength;
			_AreaIdsCache = new List<int>(areaIdsLength);
			for (int i = 0; i < areaIdsLength; i++)
			{
				_AreaIdsCache.Add(Instance.AreaIds(i));
			}
			return _AreaIdsCache;
		}
	}

	public static IRecallConditionByEntityType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRecallConditionByEntityType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecallConditionByEntityType
		{
			Instance = instance.Value
		};
	}
}
