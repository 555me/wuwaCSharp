using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableExploreSkillConverter))]
public class IDisableExploreSkill
{
	protected Aki.TDConfigMgr.Action.Fb.IDisableExploreSkill? FbInstance;

	protected IDisableExploreSkill_SetValue? PocoInterface;

	public virtual bool? PlaceTemporaryTeleport
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlaceTemporaryTeleport;
			}
			return PocoInterface?.PlaceTemporaryTeleport;
		}
		set
		{
			GetOrCreatePoco().PlaceTemporaryTeleport = value;
		}
	}

	public virtual bool? IsComplementary
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsComplementary;
			}
			return PocoInterface?.IsComplementary;
		}
		set
		{
			GetOrCreatePoco().IsComplementary = value;
		}
	}

	public virtual List<EExploreSkillType>? ExploreSkillList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExploreSkillList;
			}
			return PocoInterface?.ExploreSkillList;
		}
		set
		{
			GetOrCreatePoco().ExploreSkillList = value;
		}
	}

	private IDisableExploreSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableExploreSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableExploreSkill_SetValue());
	}

	public static IDisableExploreSkill Create(Aki.TDConfigMgr.Action.Fb.IDisableExploreSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableExploreSkill
		{
			FbInstance = instance
		};
	}

	public static IDisableExploreSkill CreateFromSetValue(IDisableExploreSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableExploreSkill
		{
			PocoInterface = value
		};
	}

	public IDisableExploreSkill_SetValue ToSetValue()
	{
		return new IDisableExploreSkill_SetValue
		{
			PlaceTemporaryTeleport = PlaceTemporaryTeleport,
			IsComplementary = IsComplementary,
			ExploreSkillList = ExploreSkillList
		};
	}
}
