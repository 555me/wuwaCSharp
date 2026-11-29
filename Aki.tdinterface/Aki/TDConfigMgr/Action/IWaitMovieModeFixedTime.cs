using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IWaitMovieModeFixedTime : IEnterMovieModeDurationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IWaitMovieModeFixedTime? FbInstance;

	protected new IWaitMovieModeFixedTime_SetValue? PocoInterface;

	public override EEnterMovieModeDurationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEnterMovieModeDurationType.BorderAnimFinished;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private IWaitMovieModeFixedTime_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWaitMovieModeFixedTime 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWaitMovieModeFixedTime_SetValue());
	}

	public static IWaitMovieModeFixedTime Create(Aki.TDConfigMgr.Action.Fb.IWaitMovieModeFixedTime? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWaitMovieModeFixedTime
		{
			FbInstance = instance
		};
	}

	public static IWaitMovieModeFixedTime CreateFromSetValue(IWaitMovieModeFixedTime_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWaitMovieModeFixedTime
		{
			PocoInterface = value
		};
	}

	public new IWaitMovieModeFixedTime_SetValue ToSetValue()
	{
		return new IWaitMovieModeFixedTime_SetValue
		{
			Type = Type,
			Duration = Duration
		};
	}
}
