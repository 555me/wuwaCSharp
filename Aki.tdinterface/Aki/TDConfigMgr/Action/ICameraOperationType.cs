using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(ICameraOperationTypeConverter))]
public class ICameraOperationType
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraOperationType? FbInstance;

	protected ICameraOperationType_SetValue? PocoInterface;

	public virtual ECameraOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECameraOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICameraOperationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICameraOperationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICameraOperationType_SetValue());
	}

	public static ICameraOperationType Create(Aki.TDConfigMgr.Action.Fb.ICameraOperationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraOperationType
		{
			FbInstance = instance
		};
	}

	public static ICameraOperationType CreateFromSetValue(ICameraOperationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraOperationType
		{
			PocoInterface = value
		};
	}

	public ICameraOperationType_SetValue ToSetValue()
	{
		return new ICameraOperationType_SetValue
		{
			Type = Type
		};
	}
}
