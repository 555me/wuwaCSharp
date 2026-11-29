using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAirPassageMoveLimit
{
	protected Aki.TDConfigMgr.Action.Fb.IAirPassageMoveLimit? FbInstance;

	protected IAirPassageMoveLimit_SetValue? PocoInterface;

	public virtual float DirectionAngleLimit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DirectionAngleLimit;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DirectionAngleLimit;
		}
		set
		{
			GetOrCreatePoco().DirectionAngleLimit = value;
		}
	}

	public virtual float EdgeLimitCurveFactor
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EdgeLimitCurveFactor;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.EdgeLimitCurveFactor;
		}
		set
		{
			GetOrCreatePoco().EdgeLimitCurveFactor = value;
		}
	}

	private IAirPassageMoveLimit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAirPassageMoveLimit 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAirPassageMoveLimit_SetValue());
	}

	public static IAirPassageMoveLimit Create(Aki.TDConfigMgr.Action.Fb.IAirPassageMoveLimit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirPassageMoveLimit
		{
			FbInstance = instance
		};
	}

	public static IAirPassageMoveLimit CreateFromSetValue(IAirPassageMoveLimit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirPassageMoveLimit
		{
			PocoInterface = value
		};
	}

	public IAirPassageMoveLimit_SetValue ToSetValue()
	{
		return new IAirPassageMoveLimit_SetValue
		{
			DirectionAngleLimit = DirectionAngleLimit,
			EdgeLimitCurveFactor = EdgeLimitCurveFactor
		};
	}
}
