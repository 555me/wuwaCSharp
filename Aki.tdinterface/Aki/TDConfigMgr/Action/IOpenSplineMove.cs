using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenSplineMove : ISplineMoveConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IOpenSplineMove? FbInstance;

	protected new IOpenSplineMove_SetValue? PocoInterface;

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

	public virtual ISplineMovePattern Pattern
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Pattern;
			}
			return PocoInterface?.Pattern;
		}
		set
		{
			GetOrCreatePoco().Pattern = value;
		}
	}

	private IOpenSplineMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenSplineMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenSplineMove_SetValue());
	}

	public static IOpenSplineMove Create(Aki.TDConfigMgr.Action.Fb.IOpenSplineMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenSplineMove
		{
			FbInstance = instance
		};
	}

	public static IOpenSplineMove CreateFromSetValue(IOpenSplineMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenSplineMove
		{
			PocoInterface = value
		};
	}

	public new IOpenSplineMove_SetValue ToSetValue()
	{
		return new IOpenSplineMove_SetValue
		{
			Type = Type,
			Target = Target,
			SplineEntityId = SplineEntityId,
			Pattern = Pattern
		};
	}
}
