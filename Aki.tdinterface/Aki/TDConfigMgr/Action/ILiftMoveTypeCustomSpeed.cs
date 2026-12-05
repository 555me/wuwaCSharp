using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiftMoveTypeCustomSpeed : ILiftMoveType
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiftMoveTypeCustomSpeed? FbInstance;

	protected new ILiftMoveTypeCustomSpeed_SetValue? PocoInterface;

	public override ELiftMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiftMoveType.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float TotalTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TotalTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TotalTime;
		}
		set
		{
			GetOrCreatePoco().TotalTime = value;
		}
	}

	public virtual string TimePathCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimePathCurve;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TimePathCurve;
		}
		set
		{
			GetOrCreatePoco().TimePathCurve = value;
		}
	}

	private ILiftMoveTypeCustomSpeed_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiftMoveTypeCustomSpeed 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiftMoveTypeCustomSpeed_SetValue());
	}

	public static ILiftMoveTypeCustomSpeed Create(Aki.TDConfigMgr.Action.Fb.ILiftMoveTypeCustomSpeed? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiftMoveTypeCustomSpeed
		{
			FbInstance = instance
		};
	}

	public static ILiftMoveTypeCustomSpeed CreateFromSetValue(ILiftMoveTypeCustomSpeed_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiftMoveTypeCustomSpeed
		{
			PocoInterface = value
		};
	}

	public new ILiftMoveTypeCustomSpeed_SetValue ToSetValue()
	{
		return new ILiftMoveTypeCustomSpeed_SetValue
		{
			Type = Type,
			TotalTime = TotalTime,
			TimePathCurve = TimePathCurve
		};
	}
}
