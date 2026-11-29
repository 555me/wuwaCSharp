using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IResetPosByResetPointConverter))]
public class IResetPosByResetPoint : IResetPosType
{
	protected new Aki.TDConfigMgr.Action.Fb.IResetPosByResetPoint? FbInstance;

	protected new IResetPosByResetPoint_SetValue? PocoInterface;

	public override EResetPosType Type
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

	private IResetPosByResetPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResetPosByResetPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResetPosByResetPoint_SetValue());
	}

	public static IResetPosByResetPoint Create(Aki.TDConfigMgr.Action.Fb.IResetPosByResetPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResetPosByResetPoint
		{
			FbInstance = instance
		};
	}

	public static IResetPosByResetPoint CreateFromSetValue(IResetPosByResetPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResetPosByResetPoint
		{
			PocoInterface = value
		};
	}

	public new IResetPosByResetPoint_SetValue ToSetValue()
	{
		return new IResetPosByResetPoint_SetValue
		{
			Type = Type
		};
	}
}
