using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRadioSystemAdjust
{
	protected Aki.TDConfigMgr.Action.Fb.IRadioSystemAdjust? FbInstance;

	protected IRadioSystemAdjust_SetValue? PocoInterface;

	public virtual ERadioSystemAdjustType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERadioSystemAdjustType.Resume;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRadioSystemAdjust_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRadioSystemAdjust_SetValue());
	}

	public static IRadioSystemAdjust Create(Aki.TDConfigMgr.Action.Fb.IRadioSystemAdjust? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRadioSystemAdjust
		{
			FbInstance = instance
		};
	}

	public static IRadioSystemAdjust CreateFromSetValue(IRadioSystemAdjust_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRadioSystemAdjust
		{
			PocoInterface = value
		};
	}

	public IRadioSystemAdjust_SetValue ToSetValue()
	{
		return new IRadioSystemAdjust_SetValue
		{
			Type = Type
		};
	}
}
