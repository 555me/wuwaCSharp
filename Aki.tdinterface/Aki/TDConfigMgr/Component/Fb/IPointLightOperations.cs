using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPointLightOperations
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPointLightOperations Instance;

	private IEntityMatch? _MatchCache;

	private bool _MatchInited;

	public virtual IEntityMatch Match
	{
		get
		{
			if (_MatchInited)
			{
				return _MatchCache;
			}
			_MatchInited = true;
			_MatchCache = IEntityMatch.Create(Instance.Match);
			return _MatchCache;
		}
	}

	public virtual string SwitchToTargetState => Instance.SwitchToTargetState;

	public static IPointLightOperations Create(Aki.UniverseEditor.Interface.Fbs.Component.IPointLightOperations? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPointLightOperations
		{
			Instance = instance.Value
		};
	}
}
