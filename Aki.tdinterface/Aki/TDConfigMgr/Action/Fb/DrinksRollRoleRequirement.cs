using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DrinksRollRoleRequirement : ActionParams
{
	private IDrinksRollRoleRequirement Instance;

	public virtual int RoleId => Instance.RoleId;

	public virtual int? RequirementId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.RequirementId;
		}
	}

	public static DrinksRollRoleRequirement Create(IDrinksRollRoleRequirement? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DrinksRollRoleRequirement
		{
			Instance = instance.Value
		};
	}
}
