using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRadioSystemAdjustClose : IRadioSystemAdjust
{
	protected new Aki.TDConfigMgr.Action.Fb.IRadioSystemAdjustClose? FbInstance;

	protected new IRadioSystemAdjustClose_SetValue? PocoInterface;

	public override ERadioSystemAdjustType Type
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

	private IRadioSystemAdjustClose_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRadioSystemAdjustClose_SetValue());
	}

	public static IRadioSystemAdjustClose Create(Aki.TDConfigMgr.Action.Fb.IRadioSystemAdjustClose? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRadioSystemAdjustClose
		{
			FbInstance = instance
		};
	}

	public static IRadioSystemAdjustClose CreateFromSetValue(IRadioSystemAdjustClose_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRadioSystemAdjustClose
		{
			PocoInterface = value
		};
	}

	public new IRadioSystemAdjustClose_SetValue ToSetValue()
	{
		return new IRadioSystemAdjustClose_SetValue
		{
			Type = Type
		};
	}
}
