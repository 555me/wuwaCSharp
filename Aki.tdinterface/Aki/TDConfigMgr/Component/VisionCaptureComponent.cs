using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class VisionCaptureComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.VisionCaptureComponent? FbInstance;

	protected new VisionCaptureComponent_SetValue? PocoInterface;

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

	public virtual int VisionCaptureId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VisionCaptureId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.VisionCaptureId;
		}
		set
		{
			GetOrCreatePoco().VisionCaptureId = value;
		}
	}

	public virtual int? VisionCaptureProb
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VisionCaptureProb;
			}
			return PocoInterface?.VisionCaptureProb;
		}
		set
		{
			GetOrCreatePoco().VisionCaptureProb = value;
		}
	}

	private VisionCaptureComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("VisionCaptureComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new VisionCaptureComponent_SetValue());
	}

	public static VisionCaptureComponent Create(Aki.TDConfigMgr.Component.Fb.VisionCaptureComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new VisionCaptureComponent
		{
			FbInstance = instance
		};
	}

	public static VisionCaptureComponent CreateFromSetValue(VisionCaptureComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new VisionCaptureComponent
		{
			PocoInterface = value
		};
	}

	public new VisionCaptureComponent_SetValue ToSetValue()
	{
		return new VisionCaptureComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			VisionCaptureId = VisionCaptureId,
			VisionCaptureProb = VisionCaptureProb
		};
	}
}
