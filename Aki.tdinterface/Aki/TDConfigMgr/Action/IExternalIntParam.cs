using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExternalIntParam
{
	protected Aki.TDConfigMgr.Action.Fb.IExternalIntParam? FbInstance;

	protected IExternalIntParam_SetValue? PocoInterface;

	public virtual int? Value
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

	private IExternalIntParam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IExternalIntParam_SetValue());
	}

	public static IExternalIntParam Create(Aki.TDConfigMgr.Action.Fb.IExternalIntParam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExternalIntParam
		{
			FbInstance = instance
		};
	}

	public static IExternalIntParam CreateFromSetValue(IExternalIntParam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExternalIntParam
		{
			PocoInterface = value
		};
	}

	public IExternalIntParam_SetValue ToSetValue()
	{
		return new IExternalIntParam_SetValue
		{
			Value = Value,
			IsUseExternal = IsUseExternal
		};
	}
}
