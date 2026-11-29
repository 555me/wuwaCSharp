using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInhalationMatching
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInhalationMatching Instance;

	private ICategoryMatchingCondition? _EntityMatchCache;

	private bool _EntityMatchInited;

	public virtual int InhalationStrength => Instance.InhalationStrength;

	public virtual ICategoryMatchingCondition EntityMatch
	{
		get
		{
			if (_EntityMatchInited)
			{
				return _EntityMatchCache;
			}
			_EntityMatchInited = true;
			_EntityMatchCache = ICategoryMatchingCondition.Create(Instance.EntityMatch);
			return _EntityMatchCache;
		}
	}

	public static IInhalationMatching Create(Aki.UniverseEditor.Interface.Fbs.Component.IInhalationMatching? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInhalationMatching
		{
			Instance = instance.Value
		};
	}
}
