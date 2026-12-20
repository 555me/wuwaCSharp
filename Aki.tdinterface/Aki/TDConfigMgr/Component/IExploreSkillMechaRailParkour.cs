using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillMechaRailParkour : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IExploreSkillMechaRailParkour? FbInstance;

	protected new IExploreSkillMechaRailParkour_SetValue? PocoInterface;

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

	public virtual IMechaRailParkourInteractType InteractType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractType;
			}
			return PocoInterface?.InteractType;
		}
		set
		{
			GetOrCreatePoco().InteractType = value;
		}
	}

	private IExploreSkillMechaRailParkour_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillMechaRailParkour_SetValue());
	}

	public static IExploreSkillMechaRailParkour Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillMechaRailParkour? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillMechaRailParkour
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillMechaRailParkour CreateFromSetValue(IExploreSkillMechaRailParkour_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillMechaRailParkour
		{
			PocoInterface = value
		};
	}

	public new IExploreSkillMechaRailParkour_SetValue ToSetValue()
	{
		return new IExploreSkillMechaRailParkour_SetValue
		{
			Type = Type,
			InteractType = InteractType
		};
	}
}
