using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISnapAngleConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ISnapAngleConfig? FbInstance;

	protected ISnapAngleConfig_SetValue? PocoInterface;

	public virtual float Angle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Angle;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Angle;
		}
		set
		{
			GetOrCreatePoco().Angle = value;
		}
	}

	public virtual float Range
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Range;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Range;
		}
		set
		{
			GetOrCreatePoco().Range = value;
		}
	}

	private ISnapAngleConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISnapAngleConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISnapAngleConfig_SetValue());
	}

	public static ISnapAngleConfig Create(Aki.TDConfigMgr.Component.Fb.ISnapAngleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISnapAngleConfig
		{
			FbInstance = instance
		};
	}

	public static ISnapAngleConfig CreateFromSetValue(ISnapAngleConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISnapAngleConfig
		{
			PocoInterface = value
		};
	}

	public ISnapAngleConfig_SetValue ToSetValue()
	{
		return new ISnapAngleConfig_SetValue
		{
			Angle = Angle,
			Range = Range
		};
	}
}
