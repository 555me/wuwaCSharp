using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using Aki.Game.NewWorld.Player.Ability;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

public class MechaRangedCollectSearchStrategy : SceneInteractHookSearchStrategyBase
{
	private const string PROFILE_KEY = "MechaRangedCollectSearchStrategy_SelectBest";

	private readonly UTraceLineElement LineTrace = new UTraceLineElement();

	protected override ESceneInteractHookDiagnosticType DiagnosticType => ESceneInteractHookDiagnosticType.MechaRangedCollect;

	public MechaRangedCollectSearchStrategy()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		((UTraceBaseElement)LineTrace).bIsSingle = true;
		((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
		((UTraceBaseElement)LineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
	}

	public override void Dispose()
	{
	}

	protected override bool CanSearch(ISceneInteractSearchParams searchParams)
	{
		if (MechaHookDetectRestriction.Instance.IsInteractTypeDisabled(ESceneInteractType.MechaRangedCollect))
		{
			return false;
		}
		EntityHandle? currentRoleEntityHandle = searchParams.CurrentRoleEntityHandle;
		if (currentRoleEntityHandle == null)
		{
			return false;
		}
		WorldEntity? entity = currentRoleEntityHandle.Entity;
		return ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.IsMecha()) == true;
	}

	public bool IsTraceClear(MechaRangedCollectPoint point, EntityHandle currentRole, Vector currentRoleLocation)
	{
		return IsTraceClearCore(point, currentRole, currentRoleLocation);
	}

	protected override bool TryMatch(ISceneInteractPoint point, out ISceneInteractHookSelectable? hook)
	{
		if (point is MechaRangedCollectPoint mechaRangedCollectPoint && mechaRangedCollectPoint.GetInteractType() == ESceneInteractType.MechaRangedCollect)
		{
			hook = mechaRangedCollectPoint;
			return true;
		}
		hook = null;
		return false;
	}

	protected override bool IsBlocked(ISceneInteractHookSelectable point, Vector location, ISceneInteractSearchParams searchParams)
	{
		GrapplingHookPointComponent compatibilityBackend = point.GetCompatibilityBackend();
		if (compatibilityBackend == null || !((EntityComponent)compatibilityBackend).Valid)
		{
			return false;
		}
		AActor ownerActor = point.GetOwnerActor();
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)ownerActor;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)searchParams.CurrentRoleLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)compatibilityBackend.TriggerLocation);
		if (ownerActor != null)
		{
			((UTraceBaseElement)LineTrace).ActorsToIgnore.Add(ownerActor);
		}
		bool flag = TraceElementCommon.Instance.LineTrace(LineTrace, "MechaRangedCollectSearchStrategy_SelectBest");
		((UTraceBaseElement)LineTrace).ActorsToIgnore.Empty(true);
		if (PlayerMechaRangedCollectAbility.TraceDebug)
		{
			SceneInteractDebugDraw.DrawTraceSegment(searchParams.CurrentRoleLocation, compatibilityBackend.TriggerLocation, flag, "机甲远程采集射线被阻挡");
		}
		return flag;
	}
}
