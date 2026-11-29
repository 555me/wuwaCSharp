using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGameplayDataPersistence
{
	protected Aki.TDConfigMgr.Component.Fb.IGameplayDataPersistence? FbInstance;

	protected IGameplayDataPersistence_SetValue? PocoInterface;

	public virtual EDataPersistenceGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDataPersistenceGameplayType.TetrisBoardGame;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IGameplayDataPersistence_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGameplayDataPersistence 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGameplayDataPersistence_SetValue());
	}

	public static IGameplayDataPersistence Create(Aki.TDConfigMgr.Component.Fb.IGameplayDataPersistence? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGameplayDataPersistence
		{
			FbInstance = instance
		};
	}

	public static IGameplayDataPersistence CreateFromSetValue(IGameplayDataPersistence_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGameplayDataPersistence
		{
			PocoInterface = value
		};
	}

	public IGameplayDataPersistence_SetValue ToSetValue()
	{
		return new IGameplayDataPersistence_SetValue
		{
			Type = Type
		};
	}
}
