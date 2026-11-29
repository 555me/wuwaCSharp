using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoLevelCenter : IWuWaGoEntityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoLevelCenter? FbInstance;

	protected new IWuWaGoLevelCenter_SetValue? PocoInterface;

	public override EWuWaGoEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string LevelKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.LevelKey;
		}
		set
		{
			GetOrCreatePoco().LevelKey = value;
		}
	}

	public virtual List<int> LevelEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelEntityIds;
			}
			return PocoInterface?.LevelEntityIds;
		}
		set
		{
			GetOrCreatePoco().LevelEntityIds = value;
		}
	}

	public virtual string? EdActorPath
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdActorPath;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdActorPath = value;
		}
	}

	private IWuWaGoLevelCenter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoLevelCenter 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoLevelCenter_SetValue());
	}

	public static IWuWaGoLevelCenter Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoLevelCenter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoLevelCenter
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoLevelCenter CreateFromSetValue(IWuWaGoLevelCenter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoLevelCenter
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoLevelCenter_SetValue ToSetValue()
	{
		return new IWuWaGoLevelCenter_SetValue
		{
			Type = Type,
			LevelKey = LevelKey,
			LevelEntityIds = LevelEntityIds,
			EdActorPath = EdActorPath
		};
	}
}
