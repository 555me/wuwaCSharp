using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientFollowShooterPlayAnimation : IClientFollowShooterLeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientFollowShooterPlayAnimation? FbInstance;

	protected new IClientFollowShooterPlayAnimation_SetValue? PocoInterface;

	public override EClientFollowShooterLeisureInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientFollowShooterLeisureInteractType.PlayAnimation;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Montage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Montage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Montage;
		}
		set
		{
			GetOrCreatePoco().Montage = value;
		}
	}

	private IClientFollowShooterPlayAnimation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientFollowShooterPlayAnimation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientFollowShooterPlayAnimation_SetValue());
	}

	public static IClientFollowShooterPlayAnimation Create(Aki.TDConfigMgr.Action.Fb.IClientFollowShooterPlayAnimation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientFollowShooterPlayAnimation
		{
			FbInstance = instance
		};
	}

	public static IClientFollowShooterPlayAnimation CreateFromSetValue(IClientFollowShooterPlayAnimation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientFollowShooterPlayAnimation
		{
			PocoInterface = value
		};
	}

	public new IClientFollowShooterPlayAnimation_SetValue ToSetValue()
	{
		return new IClientFollowShooterPlayAnimation_SetValue
		{
			Type = Type,
			Montage = Montage
		};
	}
}
