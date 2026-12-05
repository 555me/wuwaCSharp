using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IPresentationTypeConverter))]
public class IPresentationType
{
	protected Aki.TDConfigMgr.Action.Fb.IPresentationType? FbInstance;

	protected IPresentationType_SetValue? PocoInterface;

	public virtual EResetPresentationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EResetPresentationType.Failure;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPresentationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPresentationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPresentationType_SetValue());
	}

	public static IPresentationType Create(Aki.TDConfigMgr.Action.Fb.IPresentationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPresentationType
		{
			FbInstance = instance
		};
	}

	public static IPresentationType CreateFromSetValue(IPresentationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPresentationType
		{
			PocoInterface = value
		};
	}

	public IPresentationType_SetValue ToSetValue()
	{
		return new IPresentationType_SetValue
		{
			Type = Type
		};
	}
}
