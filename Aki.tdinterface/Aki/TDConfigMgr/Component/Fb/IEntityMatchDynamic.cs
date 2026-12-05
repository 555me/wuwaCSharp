using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityMatchDynamic : IEntityMatchConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityMatchDynamic Instance;

	private List<IDynamicEntityMatch> _MatchEntityCache;

	private bool _MatchEntityInited;

	public override EEntityMatchType Type => (EEntityMatchType)Instance.Type;

	public virtual List<IDynamicEntityMatch> MatchEntity
	{
		get
		{
			if (_MatchEntityInited)
			{
				return _MatchEntityCache;
			}
			_MatchEntityInited = true;
			int matchEntityLength = Instance.MatchEntityLength;
			_MatchEntityCache = new List<IDynamicEntityMatch>(matchEntityLength);
			for (int i = 0; i < matchEntityLength; i++)
			{
				_MatchEntityCache.Add(IDynamicEntityMatch.Create(Instance.MatchEntity(i)));
			}
			return _MatchEntityCache;
		}
	}

	public static IEntityMatchDynamic Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityMatchDynamic? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityMatchDynamic
		{
			Instance = instance.Value
		};
	}
}
