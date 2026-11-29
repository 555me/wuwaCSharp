using System;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowFloaterUseSkillAction : LevelFlowActionBase
{
	private int SkillId;

	public LevelFlowFloaterUseSkillAction Init(int skillId)
	{
		SkillId = skillId;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		Entity entity = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity;
		CharacterDriveVehicleComponent component = entity.GetComponent<CharacterDriveVehicleComponent>();
		if (component == null || component.VehicleEntity == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, $"LevelFlowFloaterUseSkillAction OnExecute entityId: {((ObjectBase)entity).Id} not found CharacterDriveVehicleComponent", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		EntityHandle playerFollowShooter = FollowUtils.GetPlayerFollowShooter(CreatureModel.Instance.GetPlayerId());
		if (playerFollowShooter == null || playerFollowShooter.Entity == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, $"LevelFlowFloaterUseSkillAction OnExecute entityId: {((ObjectBase)component.VehicleEntity).Id} not found FollowerEntity", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		BaseSkillComponent component2 = ((Entity)playerFollowShooter.Entity).GetComponent<BaseSkillComponent>();
		if (component2 == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, $"LevelFlowFloaterUseSkillAction OnExecute entityId: {playerFollowShooter.Id} not found BaseSkillComponent", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
		}
		else
		{
			component2.BeginSkillAsync(SkillId, new SkillParam
			{
				Reason = "LevelFlowUseSkillAction"
			});
			FinishExecute(isSuccess: true);
		}
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("SkillId", SkillId);
		instance.Info((ELogModule)278, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
