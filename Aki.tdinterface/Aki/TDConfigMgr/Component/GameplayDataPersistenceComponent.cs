using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class GameplayDataPersistenceComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.GameplayDataPersistenceComponent? FbInstance;

	protected new GameplayDataPersistenceComponent_SetValue? PocoInterface;

	private IGameplayDataPersistenceTetrisBoardGame _DataPersistenceGameplayCache;

	private bool _DataPersistenceGameplayInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IGameplayDataPersistenceTetrisBoardGame DataPersistenceGameplay
	{
		get
		{
			if (_DataPersistenceGameplayInited)
			{
				return _DataPersistenceGameplayCache;
			}
			_DataPersistenceGameplayInited = true;
			if (FbInstance != null)
			{
				_DataPersistenceGameplayCache = IGameplayDataPersistenceTetrisBoardGame.Create(FbInstance.DataPersistenceGameplay);
			}
			else
			{
				_DataPersistenceGameplayCache = PocoInterface?.DataPersistenceGameplay;
			}
			return _DataPersistenceGameplayCache;
		}
		set
		{
			GetOrCreatePoco().DataPersistenceGameplay = value;
			_DataPersistenceGameplayInited = false;
		}
	}

	private GameplayDataPersistenceComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("GameplayDataPersistenceComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new GameplayDataPersistenceComponent_SetValue());
	}

	public static GameplayDataPersistenceComponent Create(Aki.TDConfigMgr.Component.Fb.GameplayDataPersistenceComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new GameplayDataPersistenceComponent
		{
			FbInstance = instance
		};
	}

	public static GameplayDataPersistenceComponent CreateFromSetValue(GameplayDataPersistenceComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new GameplayDataPersistenceComponent
		{
			PocoInterface = value
		};
	}

	public new GameplayDataPersistenceComponent_SetValue ToSetValue()
	{
		return new GameplayDataPersistenceComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			DataPersistenceGameplay = DataPersistenceGameplay
		};
	}
}
