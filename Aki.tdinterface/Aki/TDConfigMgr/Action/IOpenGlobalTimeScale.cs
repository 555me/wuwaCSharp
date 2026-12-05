using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenGlobalTimeScale : ISetGlobalTimeScaleType
{
	protected new Aki.TDConfigMgr.Action.Fb.IOpenGlobalTimeScale? FbInstance;

	protected new IOpenGlobalTimeScale_SetValue? PocoInterface;

	public override ESetTimeScaleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetTimeScaleType.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float TimeScale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeScale;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TimeScale;
		}
		set
		{
			GetOrCreatePoco().TimeScale = value;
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

	private IOpenGlobalTimeScale_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenGlobalTimeScale 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenGlobalTimeScale_SetValue());
	}

	public static IOpenGlobalTimeScale Create(Aki.TDConfigMgr.Action.Fb.IOpenGlobalTimeScale? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenGlobalTimeScale
		{
			FbInstance = instance
		};
	}

	public static IOpenGlobalTimeScale CreateFromSetValue(IOpenGlobalTimeScale_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenGlobalTimeScale
		{
			PocoInterface = value
		};
	}

	public new IOpenGlobalTimeScale_SetValue ToSetValue()
	{
		return new IOpenGlobalTimeScale_SetValue
		{
			Type = Type,
			TimeScale = TimeScale,
			Duration = Duration
		};
	}
}
