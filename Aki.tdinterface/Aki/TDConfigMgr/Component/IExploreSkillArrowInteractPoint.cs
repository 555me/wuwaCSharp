using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillArrowInteractPoint : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IExploreSkillArrowInteractPoint? FbInstance;

	protected new IExploreSkillArrowInteractPoint_SetValue? PocoInterface;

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

	public virtual float MinDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinDistance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinDistance;
		}
		set
		{
			GetOrCreatePoco().MinDistance = value;
		}
	}

	public virtual float InteractWaitTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractWaitTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.InteractWaitTime;
		}
		set
		{
			GetOrCreatePoco().InteractWaitTime = value;
		}
	}

	public virtual float ShootWaitTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShootWaitTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ShootWaitTime;
		}
		set
		{
			GetOrCreatePoco().ShootWaitTime = value;
		}
	}

	private IExploreSkillArrowInteractPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillArrowInteractPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillArrowInteractPoint_SetValue());
	}

	public static IExploreSkillArrowInteractPoint Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillArrowInteractPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillArrowInteractPoint
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillArrowInteractPoint CreateFromSetValue(IExploreSkillArrowInteractPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillArrowInteractPoint
		{
			PocoInterface = value
		};
	}

	public new IExploreSkillArrowInteractPoint_SetValue ToSetValue()
	{
		return new IExploreSkillArrowInteractPoint_SetValue
		{
			Type = Type,
			MinDistance = MinDistance,
			InteractWaitTime = InteractWaitTime,
			ShootWaitTime = ShootWaitTime
		};
	}
}
