using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGuideLineCreatorScanOption
{
	protected Aki.TDConfigMgr.Component.Fb.IGuideLineCreatorScanOption? FbInstance;

	protected IGuideLineCreatorScanOption_SetValue? PocoInterface;

	public virtual int ResponseRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResponseRange;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ResponseRange;
		}
		set
		{
			GetOrCreatePoco().ResponseRange = value;
		}
	}

	private IGuideLineCreatorScanOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGuideLineCreatorScanOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGuideLineCreatorScanOption_SetValue());
	}

	public static IGuideLineCreatorScanOption Create(Aki.TDConfigMgr.Component.Fb.IGuideLineCreatorScanOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGuideLineCreatorScanOption
		{
			FbInstance = instance
		};
	}

	public static IGuideLineCreatorScanOption CreateFromSetValue(IGuideLineCreatorScanOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGuideLineCreatorScanOption
		{
			PocoInterface = value
		};
	}

	public IGuideLineCreatorScanOption_SetValue ToSetValue()
	{
		return new IGuideLineCreatorScanOption_SetValue
		{
			ResponseRange = ResponseRange
		};
	}
}
