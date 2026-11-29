using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Module.WuwaGo.Model.Role;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role.Capability;

public abstract class CapabilityBase(WuWaGoRole role)
{
	protected readonly WuWaGoRole Role = role;

	protected EWuWaGoRoleType RoleType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Role.Type;
		}
	}
}
