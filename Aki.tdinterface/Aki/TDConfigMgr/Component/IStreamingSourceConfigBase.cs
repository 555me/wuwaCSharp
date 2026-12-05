using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStreamingSourceConfigBase
{
	protected Aki.TDConfigMgr.Component.Fb.IStreamingSourceConfigBase? FbInstance;

	protected IStreamingSourceConfigBase_SetValue? PocoInterface;

	public virtual EStreamingSourceMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EStreamingSourceMode.Fixed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IStreamingSourceConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStreamingSourceConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStreamingSourceConfigBase_SetValue());
	}

	public static IStreamingSourceConfigBase Create(Aki.TDConfigMgr.Component.Fb.IStreamingSourceConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStreamingSourceConfigBase
		{
			FbInstance = instance
		};
	}

	public static IStreamingSourceConfigBase CreateFromSetValue(IStreamingSourceConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStreamingSourceConfigBase
		{
			PocoInterface = value
		};
	}

	public IStreamingSourceConfigBase_SetValue ToSetValue()
	{
		return new IStreamingSourceConfigBase_SetValue
		{
			Type = Type
		};
	}
}
