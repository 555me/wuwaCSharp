using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraDepthOfField
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraDepthOfField? FbInstance;

	protected ICameraDepthOfField_SetValue? PocoInterface;

	public virtual float? Fstop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Fstop;
			}
			return PocoInterface?.Fstop;
		}
		set
		{
			GetOrCreatePoco().Fstop = value;
		}
	}

	public virtual float? Distance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Distance;
			}
			return PocoInterface?.Distance;
		}
		set
		{
			GetOrCreatePoco().Distance = value;
		}
	}

	public virtual float? BlurAmount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlurAmount;
			}
			return PocoInterface?.BlurAmount;
		}
		set
		{
			GetOrCreatePoco().BlurAmount = value;
		}
	}

	public virtual float? BlurRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlurRadius;
			}
			return PocoInterface?.BlurRadius;
		}
		set
		{
			GetOrCreatePoco().BlurRadius = value;
		}
	}

	private ICameraDepthOfField_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICameraDepthOfField 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICameraDepthOfField_SetValue());
	}

	public static ICameraDepthOfField Create(Aki.TDConfigMgr.Action.Fb.ICameraDepthOfField? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraDepthOfField
		{
			FbInstance = instance
		};
	}

	public static ICameraDepthOfField CreateFromSetValue(ICameraDepthOfField_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraDepthOfField
		{
			PocoInterface = value
		};
	}

	public ICameraDepthOfField_SetValue ToSetValue()
	{
		return new ICameraDepthOfField_SetValue
		{
			Fstop = Fstop,
			Distance = Distance,
			BlurAmount = BlurAmount,
			BlurRadius = BlurRadius
		};
	}
}
