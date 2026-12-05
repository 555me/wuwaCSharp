using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class GameplayDataPersistenceComponent : IComponentBase
{
	private IGameplayDataPersistenceComponent Instance;

	private IGameplayDataPersistenceTetrisBoardGame? _DataPersistenceGameplayCache;

	private bool _DataPersistenceGameplayInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual IGameplayDataPersistenceTetrisBoardGame DataPersistenceGameplay
	{
		get
		{
			if (_DataPersistenceGameplayInited)
			{
				return _DataPersistenceGameplayCache;
			}
			_DataPersistenceGameplayInited = true;
			_DataPersistenceGameplayCache = IGameplayDataPersistenceTetrisBoardGame.Create(Instance.DataPersistenceGameplay);
			return _DataPersistenceGameplayCache;
		}
	}

	public static GameplayDataPersistenceComponent Create(IGameplayDataPersistenceComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new GameplayDataPersistenceComponent
		{
			Instance = instance.Value
		};
	}
}
