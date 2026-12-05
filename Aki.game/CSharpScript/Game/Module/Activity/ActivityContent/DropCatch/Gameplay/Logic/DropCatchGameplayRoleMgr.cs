using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayRoleMgr : DropCatchGameplayBaseMgr
{
	private IRoleInstance? Role;

	public DropCatchGameplayRoleMgr(IGameplayLogicContext context)
		: base(context)
	{
	}

	public override void Init()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = Context.GetProxy().GetGameplayConfig();
		if (!gameplayConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "GameplayConfig is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (Role == null)
		{
			Role = new DropCatchGameplayRole();
		}
		IRoleInstance? role = Role;
		IDropCatchRoleParams dropCatchRoleParams = new IDropCatchRoleParams();
		DropCatchGameplay value = gameplayConfig.Value;
		dropCatchRoleParams.RoleId = value.RoleId;
		dropCatchRoleParams.Context = Context;
		role.Init(dropCatchRoleParams);
	}

	public override void OnReadyTick(float deltaTime)
	{
		Role?.OnReadyTick(deltaTime);
	}

	public override void OnTick(float deltaTime)
	{
		Role?.OnTick(deltaTime);
	}

	public IRoleInstance? GetRole()
	{
		return Role;
	}

	public override void Destroy()
	{
		Role = null;
	}
}
