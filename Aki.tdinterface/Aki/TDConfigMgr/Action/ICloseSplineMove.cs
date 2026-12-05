using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICloseSplineMove : ISplineMoveConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ICloseSplineMove? FbInstance;

	protected new ICloseSplineMove_SetValue? PocoInterface;

	public override ESplineMoveConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMoveConfigType.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override ITargetEntityType Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public override int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	private ICloseSplineMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICloseSplineMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICloseSplineMove_SetValue());
	}

	public static ICloseSplineMove Create(Aki.TDConfigMgr.Action.Fb.ICloseSplineMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICloseSplineMove
		{
			FbInstance = instance
		};
	}

	public static ICloseSplineMove CreateFromSetValue(ICloseSplineMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICloseSplineMove
		{
			PocoInterface = value
		};
	}

	public new ICloseSplineMove_SetValue ToSetValue()
	{
		return new ICloseSplineMove_SetValue
		{
			Type = Type,
			Target = Target,
			SplineEntityId = SplineEntityId
		};
	}
}
