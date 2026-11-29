using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClosePathLineMove : ICloseSplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.IClosePathLineMove? FbInstance;

	protected new IClosePathLineMove_SetValue? PocoInterface;

	public override ESplineMovePattern Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMovePattern.PathLine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override float? GravitySwitchAngularVelocity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GravitySwitchAngularVelocity;
			}
			return PocoInterface?.GravitySwitchAngularVelocity;
		}
		set
		{
			GetOrCreatePoco().GravitySwitchAngularVelocity = value;
		}
	}

	private IClosePathLineMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClosePathLineMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClosePathLineMove_SetValue());
	}

	public static IClosePathLineMove Create(Aki.TDConfigMgr.Action.Fb.IClosePathLineMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClosePathLineMove
		{
			FbInstance = instance
		};
	}

	public static IClosePathLineMove CreateFromSetValue(IClosePathLineMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClosePathLineMove
		{
			PocoInterface = value
		};
	}

	public new IClosePathLineMove_SetValue ToSetValue()
	{
		return new IClosePathLineMove_SetValue
		{
			Type = Type,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity
		};
	}
}
