using System;
using Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;
using Aki.Game.NewWorld.Player.Component;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.NewWorld.Player.Ability;

public class PlayerMechaRangedCollectAbility : LevelEntityAbilityBase, IStaticVariableResetter
{
	public static bool TraceDebug;

	public PlayerMechaRangedCollectAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	static PlayerMechaRangedCollectAbility()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TraceDebug = false;
	}

	public static void ResetStaticDefaultValue()
	{
		TraceDebug = false;
	}

	public override bool ShouldActivate(Entity entity)
	{
		return GetBestMechaRangedCollectPoint(entity) != null;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return GetBestMechaRangedCollectPoint(entity) == null;
	}

	public override void OnActivated(Entity entity)
	{
		MechaRangedCollectConfig.Preload();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("PlayerEntityId", ((ObjectBase)entity).Id);
		buffer[1] = ("RoleEntityId", SceneTeamModel.Instance.GetCurrentEntity?.Id);
		instance.Info((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] Ability激活", (ReadOnlySpan<(string, object)>)buffer);
	}

	public override void OnDeactivated(Entity entity)
	{
	}

	private static MechaRangedCollectPoint? GetBestMechaRangedCollectPoint(Entity entity)
	{
		return entity.GetComponent<PlayerSceneInteractComponent>()?.GetBestInteractPoint() as MechaRangedCollectPoint;
	}
}
