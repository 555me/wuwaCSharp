using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExternalFloatParam
{
	protected Aki.TDConfigMgr.Action.Fb.IExternalFloatParam? FbInstance;

	protected IExternalFloatParam_SetValue? PocoInterface;

	public virtual float? Value
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Value;
			}
			return PocoInterface?.Value;
		}
		set
		{
			GetOrCreatePoco().Value = value;
		}
	}

	public virtual bool? IsUseExternal
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsUseExternal;
			}
			return PocoInterface?.IsUseExternal;
		}
		set
		{
			GetOrCreatePoco().IsUseExternal = value;
		}
	}

	private IExternalFloatParam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IExternalFloatParam_SetValue());
	}

	public static IExternalFloatParam Create(Aki.TDConfigMgr.Action.Fb.IExternalFloatParam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExternalFloatParam
		{
			FbInstance = instance
		};
	}

	public static IExternalFloatParam CreateFromSetValue(IExternalFloatParam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExternalFloatParam
		{
			PocoInterface = value
		};
	}

	public IExternalFloatParam_SetValue ToSetValue()
	{
		return new IExternalFloatParam_SetValue
		{
			Value = Value,
			IsUseExternal = IsUseExternal
		};
	}
}
