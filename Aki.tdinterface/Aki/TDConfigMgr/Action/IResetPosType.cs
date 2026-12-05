using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IResetPosTypeConverter))]
public class IResetPosType
{
	protected Aki.TDConfigMgr.Action.Fb.IResetPosType? FbInstance;

	protected IResetPosType_SetValue? PocoInterface;

	public virtual EResetPosType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EResetPosType.PosEntity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IResetPosType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResetPosType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResetPosType_SetValue());
	}

	public static IResetPosType Create(Aki.TDConfigMgr.Action.Fb.IResetPosType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResetPosType
		{
			FbInstance = instance
		};
	}

	public static IResetPosType CreateFromSetValue(IResetPosType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResetPosType
		{
			PocoInterface = value
		};
	}

	public IResetPosType_SetValue ToSetValue()
	{
		return new IResetPosType_SetValue
		{
			Type = Type
		};
	}
}
