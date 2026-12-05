using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRandomEntityRefreshContent : IRefreshContent
{
	protected new Aki.TDConfigMgr.Component.Fb.IRandomEntityRefreshContent? FbInstance;

	protected new IRandomEntityRefreshContent_SetValue? PocoInterface;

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

	private IRandomEntityRefreshContent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRandomEntityRefreshContent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRandomEntityRefreshContent_SetValue());
	}

	public static IRandomEntityRefreshContent Create(Aki.TDConfigMgr.Component.Fb.IRandomEntityRefreshContent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRandomEntityRefreshContent
		{
			FbInstance = instance
		};
	}

	public static IRandomEntityRefreshContent CreateFromSetValue(IRandomEntityRefreshContent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRandomEntityRefreshContent
		{
			PocoInterface = value
		};
	}

	public new IRandomEntityRefreshContent_SetValue ToSetValue()
	{
		return new IRandomEntityRefreshContent_SetValue
		{
			Type = Type,
			EntityIds = EntityIds,
			EdEnableSyncCamp = EdEnableSyncCamp
		};
	}
}
