using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillRagDollDestroySolidRock : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IExploreSkillRagDollDestroySolidRock? FbInstance;

	protected new IExploreSkillRagDollDestroySolidRock_SetValue? PocoInterface;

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

	private IExploreSkillRagDollDestroySolidRock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillRagDollDestroySolidRock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillRagDollDestroySolidRock_SetValue());
	}

	public static IExploreSkillRagDollDestroySolidRock Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillRagDollDestroySolidRock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillRagDollDestroySolidRock
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillRagDollDestroySolidRock CreateFromSetValue(IExploreSkillRagDollDestroySolidRock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillRagDollDestroySolidRock
		{
			PocoInterface = value
		};
	}

	public new IExploreSkillRagDollDestroySolidRock_SetValue ToSetValue()
	{
		return new IExploreSkillRagDollDestroySolidRock_SetValue
		{
			Type = Type
		};
	}
}
