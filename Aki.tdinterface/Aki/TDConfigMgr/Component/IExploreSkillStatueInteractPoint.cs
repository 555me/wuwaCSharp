using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillStatueInteractPoint : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IExploreSkillStatueInteractPoint? FbInstance;

	protected new IExploreSkillStatueInteractPoint_SetValue? PocoInterface;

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

	public virtual float PullTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PullTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.PullTime;
		}
		set
		{
			GetOrCreatePoco().PullTime = value;
		}
	}

	public virtual List<string> HangingPointList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HangingPointList;
			}
			return PocoInterface?.HangingPointList;
		}
		set
		{
			GetOrCreatePoco().HangingPointList = value;
		}
	}

	private IExploreSkillStatueInteractPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExploreSkillStatueInteractPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExploreSkillStatueInteractPoint_SetValue());
	}

	public static IExploreSkillStatueInteractPoint Create(Aki.TDConfigMgr.Component.Fb.IExploreSkillStatueInteractPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExploreSkillStatueInteractPoint
		{
			FbInstance = instance
		};
	}

	public static IExploreSkillStatueInteractPoint CreateFromSetValue(IExploreSkillStatueInteractPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExploreSkillStatueInteractPoint
		{
			PocoInterface = value
		};
	}

	public new IExploreSkillStatueInteractPoint_SetValue ToSetValue()
	{
		return new IExploreSkillStatueInteractPoint_SetValue
		{
			Type = Type,
			PullTime = PullTime,
			HangingPointList = HangingPointList
		};
	}
}
