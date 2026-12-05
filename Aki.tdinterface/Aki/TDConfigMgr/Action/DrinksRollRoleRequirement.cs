using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DrinksRollRoleRequirement : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DrinksRollRoleRequirement? FbInstance;

	protected DrinksRollRoleRequirement_SetValue? PocoInterface;

	public virtual int RoleId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RoleId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RoleId;
		}
		set
		{
			GetOrCreatePoco().RoleId = value;
		}
	}

	public virtual int? RequirementId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RequirementId;
			}
			return PocoInterface?.RequirementId;
		}
		set
		{
			GetOrCreatePoco().RequirementId = value;
		}
	}

	private DrinksRollRoleRequirement_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DrinksRollRoleRequirement 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DrinksRollRoleRequirement_SetValue());
	}

	public static DrinksRollRoleRequirement Create(Aki.TDConfigMgr.Action.Fb.DrinksRollRoleRequirement? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DrinksRollRoleRequirement
		{
			FbInstance = instance
		};
	}

	public static DrinksRollRoleRequirement CreateFromSetValue(DrinksRollRoleRequirement_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DrinksRollRoleRequirement
		{
			PocoInterface = value
		};
	}

	public DrinksRollRoleRequirement_SetValue ToSetValue()
	{
		return new DrinksRollRoleRequirement_SetValue
		{
			RoleId = RoleId,
			RequirementId = RequirementId
		};
	}
}
