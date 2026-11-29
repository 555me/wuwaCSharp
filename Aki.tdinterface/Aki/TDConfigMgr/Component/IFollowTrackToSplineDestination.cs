using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFollowTrackToSplineDestination : IFollowTrackEndType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFollowTrackToSplineDestination? FbInstance;

	protected new IFollowTrackToSplineDestination_SetValue? PocoInterface;

	public override EFollowTrackEndType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFollowTrackEndType.ToStart;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string ChangeSelfState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChangeSelfState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ChangeSelfState;
		}
		set
		{
			GetOrCreatePoco().ChangeSelfState = value;
		}
	}

	private IFollowTrackToSplineDestination_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFollowTrackToSplineDestination 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFollowTrackToSplineDestination_SetValue());
	}

	public static IFollowTrackToSplineDestination Create(Aki.TDConfigMgr.Component.Fb.IFollowTrackToSplineDestination? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFollowTrackToSplineDestination
		{
			FbInstance = instance
		};
	}

	public static IFollowTrackToSplineDestination CreateFromSetValue(IFollowTrackToSplineDestination_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFollowTrackToSplineDestination
		{
			PocoInterface = value
		};
	}

	public new IFollowTrackToSplineDestination_SetValue ToSetValue()
	{
		return new IFollowTrackToSplineDestination_SetValue
		{
			Type = Type,
			ChangeSelfState = ChangeSelfState
		};
	}
}
