using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IUiOperationTypeConverter))]
public class IUiOperationType
{
	protected Aki.TDConfigMgr.Action.Fb.IUiOperationType? FbInstance;

	protected IUiOperationType_SetValue? PocoInterface;

	public virtual EUiOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUiOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IUiOperationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUiOperationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUiOperationType_SetValue());
	}

	public static IUiOperationType Create(Aki.TDConfigMgr.Action.Fb.IUiOperationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUiOperationType
		{
			FbInstance = instance
		};
	}

	public static IUiOperationType CreateFromSetValue(IUiOperationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUiOperationType
		{
			PocoInterface = value
		};
	}

	public IUiOperationType_SetValue ToSetValue()
	{
		return new IUiOperationType_SetValue
		{
			Type = Type
		};
	}
}
