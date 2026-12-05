using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CaptureElementalBox : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CaptureElementalBox? FbInstance;

	protected CaptureElementalBox_SetValue? PocoInterface;

	public virtual IControlElementalBoxTypeBase CtrlConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CtrlConfig;
			}
			return PocoInterface?.CtrlConfig;
		}
		set
		{
			GetOrCreatePoco().CtrlConfig = value;
		}
	}

	public virtual IElementalBoxTargetPosTypeBase TargetPosConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetPosConfig;
			}
			return PocoInterface?.TargetPosConfig;
		}
		set
		{
			GetOrCreatePoco().TargetPosConfig = value;
		}
	}

	public virtual float MoveSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MoveSpeed;
		}
		set
		{
			GetOrCreatePoco().MoveSpeed = value;
		}
	}

	private CaptureElementalBox_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CaptureElementalBox 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CaptureElementalBox_SetValue());
	}

	public static CaptureElementalBox Create(Aki.TDConfigMgr.Action.Fb.CaptureElementalBox? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CaptureElementalBox
		{
			FbInstance = instance
		};
	}

	public static CaptureElementalBox CreateFromSetValue(CaptureElementalBox_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CaptureElementalBox
		{
			PocoInterface = value
		};
	}

	public CaptureElementalBox_SetValue ToSetValue()
	{
		return new CaptureElementalBox_SetValue
		{
			CtrlConfig = CtrlConfig,
			TargetPosConfig = TargetPosConfig,
			MoveSpeed = MoveSpeed
		};
	}
}
