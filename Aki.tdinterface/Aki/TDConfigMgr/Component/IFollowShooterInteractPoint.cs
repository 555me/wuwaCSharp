using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFollowShooterInteractPoint : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFollowShooterInteractPoint? FbInstance;

	protected new IFollowShooterInteractPoint_SetValue? PocoInterface;

	private IThrowFollowShooterInteractConfig _ThrowInteractConfigCache;

	private bool _ThrowInteractConfigInited;

	public override EExploreSkillInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IThrowFollowShooterInteractConfig? ThrowInteractConfig
	{
		get
		{
			if (_ThrowInteractConfigInited)
			{
				return _ThrowInteractConfigCache;
			}
			_ThrowInteractConfigInited = true;
			if (FbInstance != null)
			{
				_ThrowInteractConfigCache = IThrowFollowShooterInteractConfig.Create(FbInstance.ThrowInteractConfig);
			}
			else
			{
				_ThrowInteractConfigCache = PocoInterface?.ThrowInteractConfig;
			}
			return _ThrowInteractConfigCache;
		}
		set
		{
			GetOrCreatePoco().ThrowInteractConfig = value;
			_ThrowInteractConfigInited = false;
		}
	}

	private IFollowShooterInteractPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFollowShooterInteractPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFollowShooterInteractPoint_SetValue());
	}

	public static IFollowShooterInteractPoint Create(Aki.TDConfigMgr.Component.Fb.IFollowShooterInteractPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFollowShooterInteractPoint
		{
			FbInstance = instance
		};
	}

	public static IFollowShooterInteractPoint CreateFromSetValue(IFollowShooterInteractPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFollowShooterInteractPoint
		{
			PocoInterface = value
		};
	}

	public new IFollowShooterInteractPoint_SetValue ToSetValue()
	{
		return new IFollowShooterInteractPoint_SetValue
		{
			Type = Type,
			ThrowInteractConfig = ThrowInteractConfig
		};
	}
}
