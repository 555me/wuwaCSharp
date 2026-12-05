using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAllRefreshContent : IRefreshContent
{
	protected new Aki.TDConfigMgr.Component.Fb.IAllRefreshContent? FbInstance;

	protected new IAllRefreshContent_SetValue? PocoInterface;

	public override ERefreshContent Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERefreshContent.All;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	public virtual bool? EdEnableSyncCamp
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdEnableSyncCamp;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdEnableSyncCamp = value;
		}
	}

	private IAllRefreshContent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAllRefreshContent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAllRefreshContent_SetValue());
	}

	public static IAllRefreshContent Create(Aki.TDConfigMgr.Component.Fb.IAllRefreshContent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAllRefreshContent
		{
			FbInstance = instance
		};
	}

	public static IAllRefreshContent CreateFromSetValue(IAllRefreshContent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAllRefreshContent
		{
			PocoInterface = value
		};
	}

	public new IAllRefreshContent_SetValue ToSetValue()
	{
		return new IAllRefreshContent_SetValue
		{
			Type = Type,
			EntityIds = EntityIds,
			EdEnableSyncCamp = EdEnableSyncCamp
		};
	}
}
