using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILinearOverRangeCameraShake : ICameraShakeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILinearOverRangeCameraShake? FbInstance;

	protected new ILinearOverRangeCameraShake_SetValue? PocoInterface;

	public override ECameraShakeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECameraShakeType.Constant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int CenterEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CenterEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CenterEntityId;
		}
		set
		{
			GetOrCreatePoco().CenterEntityId = value;
		}
	}

	public virtual int MinRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinRange;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MinRange;
		}
		set
		{
			GetOrCreatePoco().MinRange = value;
		}
	}

	public virtual int MaxRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxRange;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxRange;
		}
		set
		{
			GetOrCreatePoco().MaxRange = value;
		}
	}

	private ILinearOverRangeCameraShake_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILinearOverRangeCameraShake 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILinearOverRangeCameraShake_SetValue());
	}

	public static ILinearOverRangeCameraShake Create(Aki.TDConfigMgr.Action.Fb.ILinearOverRangeCameraShake? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILinearOverRangeCameraShake
		{
			FbInstance = instance
		};
	}

	public static ILinearOverRangeCameraShake CreateFromSetValue(ILinearOverRangeCameraShake_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILinearOverRangeCameraShake
		{
			PocoInterface = value
		};
	}

	public new ILinearOverRangeCameraShake_SetValue ToSetValue()
	{
		return new ILinearOverRangeCameraShake_SetValue
		{
			Type = Type,
			CenterEntityId = CenterEntityId,
			MinRange = MinRange,
			MaxRange = MaxRange
		};
	}
}
