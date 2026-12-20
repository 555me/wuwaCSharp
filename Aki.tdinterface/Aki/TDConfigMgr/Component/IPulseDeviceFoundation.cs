using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPulseDeviceFoundation : IItemFoundationType
{
	protected new Aki.TDConfigMgr.Component.Fb.IPulseDeviceFoundation? FbInstance;

	protected new IPulseDeviceFoundation_SetValue? PocoInterface;

	public override EItemFoundation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EItemFoundation.CategoryMatching;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPulseDeviceFoundation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPulseDeviceFoundation_SetValue());
	}

	public static IPulseDeviceFoundation Create(Aki.TDConfigMgr.Component.Fb.IPulseDeviceFoundation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPulseDeviceFoundation
		{
			FbInstance = instance
		};
	}

	public static IPulseDeviceFoundation CreateFromSetValue(IPulseDeviceFoundation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPulseDeviceFoundation
		{
			PocoInterface = value
		};
	}

	public new IPulseDeviceFoundation_SetValue ToSetValue()
	{
		return new IPulseDeviceFoundation_SetValue
		{
			Type = Type
		};
	}
}
