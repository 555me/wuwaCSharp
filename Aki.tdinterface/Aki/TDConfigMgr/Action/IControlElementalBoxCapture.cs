using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IControlElementalBoxCapture : IControlElementalBoxTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IControlElementalBoxCapture? FbInstance;

	protected new IControlElementalBoxCapture_SetValue? PocoInterface;

	public override EControlElementalBoxType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EControlElementalBoxType.Capture;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string? CaptureCompleteSeq
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CaptureCompleteSeq;
			}
			return PocoInterface?.CaptureCompleteSeq;
		}
		set
		{
			GetOrCreatePoco().CaptureCompleteSeq = value;
		}
	}

	private IControlElementalBoxCapture_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IControlElementalBoxCapture 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IControlElementalBoxCapture_SetValue());
	}

	public static IControlElementalBoxCapture Create(Aki.TDConfigMgr.Action.Fb.IControlElementalBoxCapture? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IControlElementalBoxCapture
		{
			FbInstance = instance
		};
	}

	public static IControlElementalBoxCapture CreateFromSetValue(IControlElementalBoxCapture_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IControlElementalBoxCapture
		{
			PocoInterface = value
		};
	}

	public new IControlElementalBoxCapture_SetValue ToSetValue()
	{
		return new IControlElementalBoxCapture_SetValue
		{
			Type = Type,
			CaptureCompleteSeq = CaptureCompleteSeq
		};
	}
}
