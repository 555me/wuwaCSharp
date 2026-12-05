using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenQuickHackCameraFovConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IOpenQuickHackCameraFovConfig? FbInstance;

	protected IOpenQuickHackCameraFovConfig_SetValue? PocoInterface;

	public virtual int DefaultValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DefaultValue;
		}
		set
		{
			GetOrCreatePoco().DefaultValue = value;
		}
	}

	public virtual int Min
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Min;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Min;
		}
		set
		{
			GetOrCreatePoco().Min = value;
		}
	}

	public virtual int Max
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Max;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Max;
		}
		set
		{
			GetOrCreatePoco().Max = value;
		}
	}

	private IOpenQuickHackCameraFovConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenQuickHackCameraFovConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenQuickHackCameraFovConfig_SetValue());
	}

	public static IOpenQuickHackCameraFovConfig Create(Aki.TDConfigMgr.Action.Fb.IOpenQuickHackCameraFovConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenQuickHackCameraFovConfig
		{
			FbInstance = instance
		};
	}

	public static IOpenQuickHackCameraFovConfig CreateFromSetValue(IOpenQuickHackCameraFovConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenQuickHackCameraFovConfig
		{
			PocoInterface = value
		};
	}

	public IOpenQuickHackCameraFovConfig_SetValue ToSetValue()
	{
		return new IOpenQuickHackCameraFovConfig_SetValue
		{
			DefaultValue = DefaultValue,
			Min = Min,
			Max = Max
		};
	}
}
