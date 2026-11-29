using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractCameraOffsetConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IInteractCameraOffsetConfig? FbInstance;

	protected IInteractCameraOffsetConfig_SetValue? PocoInterface;

	public virtual int? CenterOffsetPercent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CenterOffsetPercent;
			}
			return PocoInterface?.CenterOffsetPercent;
		}
		set
		{
			GetOrCreatePoco().CenterOffsetPercent = value;
		}
	}

	public virtual float? OffsetZ
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OffsetZ;
			}
			return PocoInterface?.OffsetZ;
		}
		set
		{
			GetOrCreatePoco().OffsetZ = value;
		}
	}

	private IInteractCameraOffsetConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractCameraOffsetConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractCameraOffsetConfig_SetValue());
	}

	public static IInteractCameraOffsetConfig Create(Aki.TDConfigMgr.Component.Fb.IInteractCameraOffsetConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractCameraOffsetConfig
		{
			FbInstance = instance
		};
	}

	public static IInteractCameraOffsetConfig CreateFromSetValue(IInteractCameraOffsetConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractCameraOffsetConfig
		{
			PocoInterface = value
		};
	}

	public IInteractCameraOffsetConfig_SetValue ToSetValue()
	{
		return new IInteractCameraOffsetConfig_SetValue
		{
			CenterOffsetPercent = CenterOffsetPercent,
			OffsetZ = OffsetZ
		};
	}
}
