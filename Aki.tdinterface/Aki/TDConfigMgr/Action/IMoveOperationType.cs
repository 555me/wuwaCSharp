using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IMoveOperationTypeConverter))]
public class IMoveOperationType
{
	protected Aki.TDConfigMgr.Action.Fb.IMoveOperationType? FbInstance;

	protected IMoveOperationType_SetValue? PocoInterface;

	public virtual EMoveOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMoveOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IMoveOperationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMoveOperationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMoveOperationType_SetValue());
	}

	public static IMoveOperationType Create(Aki.TDConfigMgr.Action.Fb.IMoveOperationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMoveOperationType
		{
			FbInstance = instance
		};
	}

	public static IMoveOperationType CreateFromSetValue(IMoveOperationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMoveOperationType
		{
			PocoInterface = value
		};
	}

	public IMoveOperationType_SetValue ToSetValue()
	{
		return new IMoveOperationType_SetValue
		{
			Type = Type
		};
	}
}
