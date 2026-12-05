using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IModifyTargetSceneItemAttributeTag : ModifySceneItemAttributeTag
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IModifyTargetSceneItemAttributeTag Instance;

	private List<int> _PerformanceTagCache;

	private bool _PerformanceTagInited;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public override EChangeEntityPrefabPerformanceType Type => (EChangeEntityPrefabPerformanceType)Instance.Type;

	public override bool IsAddTag => Instance.IsAddTag;

	public override List<int> PerformanceTag
	{
		get
		{
			if (_PerformanceTagInited)
			{
				return _PerformanceTagCache;
			}
			_PerformanceTagInited = true;
			int performanceTagLength = Instance.PerformanceTagLength;
			_PerformanceTagCache = new List<int>(performanceTagLength);
			for (int i = 0; i < performanceTagLength; i++)
			{
				_PerformanceTagCache.Add(Instance.PerformanceTag(i));
			}
			return _PerformanceTagCache;
		}
	}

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

	public static IModifyTargetSceneItemAttributeTag Create(Aki.UniverseEditor.Interface.Fbs.Action.IModifyTargetSceneItemAttributeTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IModifyTargetSceneItemAttributeTag
		{
			Instance = instance.Value
		};
	}
}
