using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMovementPlatformConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMovementPlatformConfig? FbInstance;

	protected IMovementPlatformConfig_SetValue? PocoInterface;

	public virtual List<int>? PlayerAttachTags
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerAttachTags;
			}
			return PocoInterface?.PlayerAttachTags;
		}
		set
		{
			GetOrCreatePoco().PlayerAttachTags = value;
		}
	}

	public virtual int? SafePointId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SafePointId;
			}
			return PocoInterface?.SafePointId;
		}
		set
		{
			GetOrCreatePoco().SafePointId = value;
		}
	}

	private IMovementPlatformConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMovementPlatformConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMovementPlatformConfig_SetValue());
	}

	public static IMovementPlatformConfig Create(Aki.TDConfigMgr.Component.Fb.IMovementPlatformConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMovementPlatformConfig
		{
			FbInstance = instance
		};
	}

	public static IMovementPlatformConfig CreateFromSetValue(IMovementPlatformConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMovementPlatformConfig
		{
			PocoInterface = value
		};
	}

	public IMovementPlatformConfig_SetValue ToSetValue()
	{
		return new IMovementPlatformConfig_SetValue
		{
			PlayerAttachTags = PlayerAttachTags,
			SafePointId = SafePointId
		};
	}
}
