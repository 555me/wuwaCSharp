using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPathLineFacingCustomDirection : IPathLineFacingType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPathLineFacingCustomDirection? FbInstance;

	protected new IPathLineFacingCustomDirection_SetValue? PocoInterface;

	public override EPathLineFacingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPathLineFacingType.Current;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Yaw
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Yaw;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Yaw;
		}
		set
		{
			GetOrCreatePoco().Yaw = value;
		}
	}

	private IPathLineFacingCustomDirection_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPathLineFacingCustomDirection 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPathLineFacingCustomDirection_SetValue());
	}

	public static IPathLineFacingCustomDirection Create(Aki.TDConfigMgr.Action.Fb.IPathLineFacingCustomDirection? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPathLineFacingCustomDirection
		{
			FbInstance = instance
		};
	}

	public static IPathLineFacingCustomDirection CreateFromSetValue(IPathLineFacingCustomDirection_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPathLineFacingCustomDirection
		{
			PocoInterface = value
		};
	}

	public new IPathLineFacingCustomDirection_SetValue ToSetValue()
	{
		return new IPathLineFacingCustomDirection_SetValue
		{
			Type = Type,
			Yaw = Yaw
		};
	}
}
