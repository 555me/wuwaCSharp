using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISlideRailFollowConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISlideRailFollowConfig? FbInstance;

	protected ISlideRailFollowConfig_SetValue? PocoInterface;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual string? FollowDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FollowDaPath;
			}
			return PocoInterface?.FollowDaPath;
		}
		set
		{
			GetOrCreatePoco().FollowDaPath = value;
		}
	}

	private ISlideRailFollowConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISlideRailFollowConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISlideRailFollowConfig_SetValue());
	}

	public static ISlideRailFollowConfig Create(Aki.TDConfigMgr.Action.Fb.ISlideRailFollowConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISlideRailFollowConfig
		{
			FbInstance = instance
		};
	}

	public static ISlideRailFollowConfig CreateFromSetValue(ISlideRailFollowConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISlideRailFollowConfig
		{
			PocoInterface = value
		};
	}

	public ISlideRailFollowConfig_SetValue ToSetValue()
	{
		return new ISlideRailFollowConfig_SetValue
		{
			EntityId = EntityId,
			FollowDaPath = FollowDaPath
		};
	}
}
