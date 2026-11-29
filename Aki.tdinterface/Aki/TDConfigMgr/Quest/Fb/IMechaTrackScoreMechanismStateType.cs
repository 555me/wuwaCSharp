using Aki.TDConfigMgr.Component.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IMechaTrackScoreMechanismStateType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IMechaTrackScoreMechanismStateType Instance;

	private IStaticEntitiyMatch? _EntitiyMatchCache;

	private bool _EntitiyMatchInited;

	public virtual IStaticEntitiyMatch EntitiyMatch
	{
		get
		{
			if (_EntitiyMatchInited)
			{
				return _EntitiyMatchCache;
			}
			_EntitiyMatchInited = true;
			_EntitiyMatchCache = IStaticEntitiyMatch.Create(Instance.EntitiyMatch);
			return _EntitiyMatchCache;
		}
	}

	public virtual string State => Instance.State;

	public virtual int ScoreId => Instance.ScoreId;

	public static IMechaTrackScoreMechanismStateType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IMechaTrackScoreMechanismStateType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaTrackScoreMechanismStateType
		{
			Instance = instance.Value
		};
	}
}
