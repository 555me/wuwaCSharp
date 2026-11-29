using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IProgressBarControl
{
	protected Aki.TDConfigMgr.Component.Fb.IProgressBarControl? FbInstance;

	protected IProgressBarControl_SetValue? PocoInterface;

	public virtual EProgressBarControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EProgressBarControlType.CaptureStrategicPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int MaxValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxValue;
		}
		set
		{
			GetOrCreatePoco().MaxValue = value;
		}
	}

	public virtual int InitValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.InitValue;
		}
		set
		{
			GetOrCreatePoco().InitValue = value;
		}
	}

	public virtual int? ProgressPerformanceAttribute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProgressPerformanceAttribute;
			}
			return PocoInterface?.ProgressPerformanceAttribute;
		}
		set
		{
			GetOrCreatePoco().ProgressPerformanceAttribute = value;
		}
	}

	private IProgressBarControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IProgressBarControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IProgressBarControl_SetValue());
	}

	public static IProgressBarControl Create(Aki.TDConfigMgr.Component.Fb.IProgressBarControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IProgressBarControl
		{
			FbInstance = instance
		};
	}

	public static IProgressBarControl CreateFromSetValue(IProgressBarControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IProgressBarControl
		{
			PocoInterface = value
		};
	}

	public IProgressBarControl_SetValue ToSetValue()
	{
		return new IProgressBarControl_SetValue
		{
			Type = Type,
			MaxValue = MaxValue,
			InitValue = InitValue,
			ProgressPerformanceAttribute = ProgressPerformanceAttribute
		};
	}
}
