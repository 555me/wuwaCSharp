using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillRagDollCrushingRock : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IExploreSkillRagDollCrushingRock? FbInstance;

	protected new IExploreSkillRagDollCrushingRock_SetValue? PocoInterface;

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

	private IExploreSkillRagDollCrushingRock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillRagDollCrushingRock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillRagDollCrushingRock_SetValue());
	}

	public static IExploreSkillRagDollCrushingRock Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillRagDollCrushingRock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillRagDollCrushingRock
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillRagDollCrushingRock CreateFromSetValue(IExploreSkillRagDollCrushingRock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillRagDollCrushingRock
		{
			PocoInterface = value
		};
	}

	public new IExploreSkillRagDollCrushingRock_SetValue ToSetValue()
	{
		return new IExploreSkillRagDollCrushingRock_SetValue
		{
			Type = Type
		};
	}
}
