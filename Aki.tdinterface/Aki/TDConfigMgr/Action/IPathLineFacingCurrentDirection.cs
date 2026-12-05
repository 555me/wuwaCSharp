using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPathLineFacingCurrentDirection : IPathLineFacingType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPathLineFacingCurrentDirection? FbInstance;

	protected new IPathLineFacingCurrentDirection_SetValue? PocoInterface;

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

	public virtual float? YawOffset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.YawOffset;
			}
			return PocoInterface?.YawOffset;
		}
		set
		{
			GetOrCreatePoco().YawOffset = value;
		}
	}

	private IPathLineFacingCurrentDirection_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPathLineFacingCurrentDirection 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPathLineFacingCurrentDirection_SetValue());
	}

	public static IPathLineFacingCurrentDirection Create(Aki.TDConfigMgr.Action.Fb.IPathLineFacingCurrentDirection? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPathLineFacingCurrentDirection
		{
			FbInstance = instance
		};
	}

	public static IPathLineFacingCurrentDirection CreateFromSetValue(IPathLineFacingCurrentDirection_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPathLineFacingCurrentDirection
		{
			PocoInterface = value
		};
	}

	public new IPathLineFacingCurrentDirection_SetValue ToSetValue()
	{
		return new IPathLineFacingCurrentDirection_SetValue
		{
			Type = Type,
			YawOffset = YawOffset
		};
	}
}
