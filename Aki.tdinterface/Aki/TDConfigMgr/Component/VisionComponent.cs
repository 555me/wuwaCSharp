using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class VisionComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.VisionComponent? FbInstance;

	protected new VisionComponent_SetValue? PocoInterface;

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

	public virtual int VisionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VisionId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.VisionId;
		}
		set
		{
			GetOrCreatePoco().VisionId = value;
		}
	}

	private VisionComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("VisionComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new VisionComponent_SetValue());
	}

	public static VisionComponent Create(Aki.TDConfigMgr.Component.Fb.VisionComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new VisionComponent
		{
			FbInstance = instance
		};
	}

	public static VisionComponent CreateFromSetValue(VisionComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new VisionComponent
		{
			PocoInterface = value
		};
	}

	public new VisionComponent_SetValue ToSetValue()
	{
		return new VisionComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			VisionId = VisionId
		};
	}
}
