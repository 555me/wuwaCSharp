using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ModifySceneItemAttributeTag : ActionParams
{
	private IModifySceneItemAttributeTag Instance;

	private List<int> _PerformanceTagCache;

	private bool _PerformanceTagInited;

	public virtual EChangeEntityPrefabPerformanceType Type => (EChangeEntityPrefabPerformanceType)Instance.Type;

	public virtual bool IsAddTag => Instance.IsAddTag;

	public virtual List<int> PerformanceTag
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

	public static ModifySceneItemAttributeTag Create(IModifySceneItemAttributeTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ModifySceneItemAttributeTag
		{
			Instance = instance.Value
		};
	}
}
