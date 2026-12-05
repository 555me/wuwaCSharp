using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IModifySelfSceneItemAttributeTag : ModifySceneItemAttributeTag
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IModifySelfSceneItemAttributeTag Instance;

	private List<int> _PerformanceTagCache;

	private bool _PerformanceTagInited;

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

	public static IModifySelfSceneItemAttributeTag Create(Aki.UniverseEditor.Interface.Fbs.Action.IModifySelfSceneItemAttributeTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IModifySelfSceneItemAttributeTag
		{
			Instance = instance.Value
		};
	}
}
