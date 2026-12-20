using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRadioSystemAdjustResume : IRadioSystemAdjust
{
	protected new Aki.TDConfigMgr.Action.Fb.IRadioSystemAdjustResume? FbInstance;

	protected new IRadioSystemAdjustResume_SetValue? PocoInterface;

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

	private IRadioSystemAdjustResume_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRadioSystemAdjustResume_SetValue());
	}

	public static IRadioSystemAdjustResume Create(Aki.TDConfigMgr.Action.Fb.IRadioSystemAdjustResume? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRadioSystemAdjustResume
		{
			FbInstance = instance
		};
	}

	public static IRadioSystemAdjustResume CreateFromSetValue(IRadioSystemAdjustResume_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRadioSystemAdjustResume
		{
			PocoInterface = value
		};
	}

	public new IRadioSystemAdjustResume_SetValue ToSetValue()
	{
		return new IRadioSystemAdjustResume_SetValue
		{
			Type = Type
		};
	}
}
