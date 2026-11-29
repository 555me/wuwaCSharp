using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.View;
using Aki.Game.NewWorld.Player.Component;
using Aki.Game.NewWorld.Player.Define;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Character.Role.Mecha.Utils;

namespace Aki.Game.NewWorld.Player.Ability;

public class PlayerSceneInteractPointViewAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : LevelEntityAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly DefaultSceneInteractPointViewProvider DefaultProvider = new DefaultSceneInteractPointViewProvider();

	private ISceneInteractPointViewProvider? CurrentProvider;

	private EPlayerInteractType PlayerInteractType;

	public override bool NeedTickInternal => true;

	public override bool ShouldActivate(Entity entity)
	{
		return ShouldShowBestInteractPoint(entity);
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !ShouldShowBestInteractPoint(entity);
	}

	public override void OnActivated(Entity entity)
	{
		RefreshBestPointView(entity);
	}

	public override void OnDeactivated(Entity entity)
	{
		HideCurrentBestPoint();
		PlayerInteractType = EPlayerInteractType.None;
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		RefreshBestPointView(entity);
	}

	public override void OnDestroy(Entity entity)
	{
		HideCurrentBestPoint();
		DefaultProvider.ClearBestPoint();
	}

	private static ISceneInteractPoint? GetBestInteractPoint(Entity entity)
	{
		return entity.GetComponent<PlayerSceneInteractComponent>()?.GetBestInteractPoint();
	}

	private static bool ShouldShowBestInteractPoint(Entity entity)
	{
		return GetBestInteractPoint(entity)?.ShouldCreateView() ?? false;
	}

	private void RefreshBestPointView(Entity entity)
	{
		ISceneInteractPoint bestInteractPoint = GetBestInteractPoint(entity);
		if (bestInteractPoint == null)
		{
			HideCurrentBestPoint();
			return;
		}
		if (!bestInteractPoint.ShouldCreateView())
		{
			HideCurrentBestPoint();
			return;
		}
		ISceneInteractPointViewProvider sceneInteractPointViewProvider = SceneInteractPointViewProviderRegistry.Get(bestInteractPoint.GetInteractType()) ?? DefaultProvider;
		if (CurrentProvider != sceneInteractPointViewProvider)
		{
			CurrentProvider?.ClearBestPoint();
			CurrentProvider = sceneInteractPointViewProvider;
		}
		PlayerInteractType = GetPlayerInteractType();
		sceneInteractPointViewProvider.UpdateBestPoint(bestInteractPoint, PlayerInteractType);
	}

	private void HideCurrentBestPoint()
	{
		CurrentProvider?.ClearBestPoint();
		CurrentProvider = null;
	}

	private static EPlayerInteractType GetPlayerInteractType()
	{
		if (MechaFunctionUtils.CurrentIsOnMecha())
		{
			return EPlayerInteractType.Mecha;
		}
		if (!BattleUiModel.Instance.MotorcycleData.IsDriving)
		{
			return EPlayerInteractType.Player;
		}
		return EPlayerInteractType.Motorcycle;
	}
}
