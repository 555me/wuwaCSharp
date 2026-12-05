using System;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowFollowShooterReloadConfig : LevelFlowActionBase
{
	private string ConfigPath = string.Empty;

	public LevelFlowFollowShooterReloadConfig Init(string configPath)
	{
		ConfigPath = configPath;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		Entity entity = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity;
		CharacterDriveVehicleComponent characterDriveVehicleComponent = ((entity != null) ? entity.GetComponent<CharacterDriveVehicleComponent>() : null);
		if (characterDriveVehicleComponent == null || characterDriveVehicleComponent.VehicleEntity == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, $"LevelFlowFollowShooterReloadConfig OnExecute entityId: {((ObjectBase)(entity?)).Id} not found CharacterDriveVehicleComponent", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		EntityHandle? playerFollowShooter = FollowUtils.GetPlayerFollowShooter(CreatureModel.Instance.GetPlayerId());
		object obj;
		if (playerFollowShooter == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity2 = playerFollowShooter.Entity;
			obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<FollowShooterComponent>() : null);
		}
		FollowShooterComponent followShooterComponent = (FollowShooterComponent)obj;
		if (followShooterComponent == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "LevelFlowFollowShooterReloadConfig: shooterComp is null", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
		}
		else
		{
			followShooterComponent.AsyncReloadConfig(ConfigPath);
			FinishExecute(isSuccess: true);
		}
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("ConfigPath", ConfigPath);
		instance.Info((ELogModule)275, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
