using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAttenuatedGamepadShake : IGamepadShakeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IAttenuatedGamepadShake? FbInstance;

	protected new IAttenuatedGamepadShake_SetValue? PocoInterface;

	public override EGamepadShakeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGamepadShakeType.Onetime;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int CenterEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CenterEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CenterEntity;
		}
		set
		{
			GetOrCreatePoco().CenterEntity = value;
		}
	}

	public virtual bool IsFollowEntityMovement
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFollowEntityMovement;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsFollowEntityMovement;
		}
		set
		{
			GetOrCreatePoco().IsFollowEntityMovement = value;
		}
	}

	public virtual string ForceFeedbackAttenuation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForceFeedbackAttenuation;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ForceFeedbackAttenuation;
		}
		set
		{
			GetOrCreatePoco().ForceFeedbackAttenuation = value;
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

	public virtual bool IsLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLoop;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsLoop;
		}
		set
		{
			GetOrCreatePoco().IsLoop = value;
		}
	}

	private IAttenuatedGamepadShake_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAttenuatedGamepadShake 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAttenuatedGamepadShake_SetValue());
	}

	public static IAttenuatedGamepadShake Create(Aki.TDConfigMgr.Action.Fb.IAttenuatedGamepadShake? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAttenuatedGamepadShake
		{
			FbInstance = instance
		};
	}

	public static IAttenuatedGamepadShake CreateFromSetValue(IAttenuatedGamepadShake_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAttenuatedGamepadShake
		{
			PocoInterface = value
		};
	}

	public new IAttenuatedGamepadShake_SetValue ToSetValue()
	{
		return new IAttenuatedGamepadShake_SetValue
		{
			Type = Type,
			CenterEntity = CenterEntity,
			IsFollowEntityMovement = IsFollowEntityMovement,
			ForceFeedbackAttenuation = ForceFeedbackAttenuation,
			Duration = Duration,
			IsLoop = IsLoop
		};
	}
}
