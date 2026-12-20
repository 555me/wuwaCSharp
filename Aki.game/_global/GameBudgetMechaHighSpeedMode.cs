using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component;

public sealed class GameBudgetMechaHighSpeedMode : GameBudgetHighSpeedMode
{
	public GameBudgetMechaHighSpeedMode(bool useOnceBuckets)
		: base("EGameBudgetMode.Mecha", (EGameBudgetMode)5, useOnceBuckets)
	{
		Active("roleChange", () =>
		{
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		}, () =>
		{
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		});
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		RestorePositionSync();
		ApplyPositionSync();
	}

	protected override BaseMovementSyncComponent? GetMovementSync()
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return null;
		}
		CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			return null;
		}
		Entity entity = ((EntityComponent)characterActorComponent).Entity;
		if (entity == null)
		{
			return null;
		}
		return entity.GetComponent<CharacterMovementSyncComponent>();
	}
}
