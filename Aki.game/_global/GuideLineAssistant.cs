using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Effect.BluePrint.BP_FX_Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Teleport;
using GuideLineProcess;
using UnrealEngine;

public class GuideLineAssistant : ControllerAssistantBase
{
	private const int QUERY_VALUE = 500;

	private const int SPLIT_Z_LIMIT = 2000;

	private readonly IReadOnlyList<BtType> BtTypes = Array.Empty<BtType>();

	private BtType CurBtType;

	private BP_Fx_WayFinding_C? PersistentSpline;

	private TArray<FVectorDouble>? PathPointsPersistent;

	private readonly List<GuideLineProcess.PendingProcess> ProcessList = new List<GuideLineProcess.PendingProcess>();

	private GuideLineProcess.PendingProcess? CurProcess;

	private double GuideLineShowTime;

	private readonly TArray<FVectorDouble> QuestGuidePoints = new TArray<FVectorDouble>();

	private readonly Vector StartVector = Vector.Create();

	private readonly Vector ProjectQueryExtVector = Vector.Create(500.0, 500.0, 500.0);

	private float LerpStartSpawn;

	private float LerpTargetSpawn;

	private float LastTimeElapse;

	private float CurSpawn;

	private float TimeElapse;

	private bool Moving;

	private bool TriggeredSpawn;

	public GuideLineAssistant(IReadOnlyList<BtType> btTypes)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		BtTypes = btTypes;
		CurBtType = (BtType)((BtTypes.Count > 0) ? ((int)BtTypes[0]) : 0);
	}

	protected override void OnInit()
	{
	}

	protected override void OnDestroy()
	{
		ProcessList.Clear();
		DestroyGuideSpline();
		QuestGuidePoints.Empty(true);
	}

	public override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.GeneralLogicTreeWakeUp, (Action)SpawnQuestGuideLine);
		EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnUseSkill);
		EventSystem.Instance.Add<BtType, long?>(EEventName.OnLogicTreeTrackUpdate, OnQuestTrackUpdate);
		EventSystem.Instance.Add<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, OnNodeStatusUpdate);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, RefreshSpawn);
	}

	public override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeWakeUp, (Action)SpawnQuestGuideLine);
		EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnUseSkill);
		EventSystem.Instance.Remove<BtType, long?>(EEventName.OnLogicTreeTrackUpdate, OnQuestTrackUpdate);
		EventSystem.Instance.Remove<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, OnNodeStatusUpdate);
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, RefreshSpawn);
	}

	private void OnUseSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		if (skillId == 210004)
		{
			GeneralLogicTreeModel.Instance.UpdateGuideLineStartShowTime();
		}
	}

	private void OnQuestTrackUpdate(BtType contextType, long? _ = null)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		for (int i = 0; i < BtTypes.Count; i++)
		{
			if (BtTypes[i] == contextType)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			CurBtType = contextType;
			GeneralLogicTreeModel.Instance.UpdateGuideLineStartShowTime();
			if (CheckCanShowGuideLine())
			{
				RefreshSpawn();
			}
		}
	}

	private void OnNodeStatusUpdate(GeneralContext context, NodeStatus oldStatus, NodeStatus newStatus, ENodeStatusUpdateReason reason)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (context.Type == EGeneralContextType.GeneralLogicTree && context is GeneralLogicTreeContext generalLogicTreeContext && (GetCurrentTrack(generalLogicTreeContext.BtType)?.Id ?? 0) == generalLogicTreeContext.TreeConfigId && (int)newStatus == 2)
		{
			OnQuestTrackUpdate(generalLogicTreeContext.BtType);
		}
	}

	public void SpawnQuestGuideLine()
	{
		DestroyGuideSpline();
		ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)6), (Action)(() =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			PersistentSpline = ActorSystem.Instance.Get(BP_Fx_WayFinding_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_Fx_WayFinding_C;
		}), "js_undefined");
		DisableQuestGuideLine();
		PathPointsPersistent = new TArray<FVectorDouble>();
	}

	private void DestroyGuideSpline()
	{
		if (ObjectUtils.IsValid((UObject)(object)PersistentSpline))
		{
			ActorSystem.Instance.Put("GuideLineAssistant.DestroyGuideSpline", (AActor)(object)PersistentSpline, (TClearFunction)null);
		}
		PersistentSpline = null;
	}

	public void Tick(float delta)
	{
		UpdateCurSpawn(delta);
		UpdateProcess();
		if (!CheckCanShowGuideLine())
		{
			if (CurSpawn > 0f && TriggeredSpawn)
			{
				DisableQuestGuideLine();
			}
			TriggeredSpawn = false;
		}
		else
		{
			bool flag = UpdateMovingState();
			if (!TriggeredSpawn || (flag && !Moving))
			{
				RefreshSpawn();
			}
		}
	}

	private void UpdateProcess()
	{
		if (ProcessList.Count != 0 && CurProcess == null)
		{
			CurProcess = ProcessList[0];
			switch (CurProcess.ProcessType)
			{
			case GuideLineProcess.EProcessType.StartShow:
				UpdateQuestGuideline();
				break;
			case GuideLineProcess.EProcessType.EndShow:
				ChangeAnimType(EAnimType.Hide);
				break;
			}
		}
	}

	private void RefreshSpawn(TeleportContext? teleportContext = null)
	{
		CurProcess = null;
		ProcessList.Clear();
		if (CurSpawn > 0f)
		{
			ProcessList.Add(new GuideLineProcess.EndShowProcess());
		}
		ProcessList.Add(new GuideLineProcess.StartShowProcess());
		TriggeredSpawn = true;
	}

	private void DisableQuestGuideLine()
	{
		ProcessList.Add(new GuideLineProcess.EndShowProcess());
		if (ObjectUtils.IsValid((UObject)(object)PersistentSpline))
		{
			PersistentSpline?.StopEffect();
		}
	}

	public bool CheckCanShowGuideLine()
	{
		if (PlotModel.Instance.IsInHighLevelPlot())
		{
			return false;
		}
		LogicTreeContainer currentTrack = GetCurrentTrack();
		if (currentTrack == null || !currentTrack.CanShowGuideLine())
		{
			DisableQuestGuideLine();
			return false;
		}
		if (currentTrack.IsAlwaysShowGuideLine())
		{
			return true;
		}
		double guideLineStartShowTime = GeneralLogicTreeModel.Instance.GetGuideLineStartShowTime();
		if (GuideLineShowTime == 0.0)
		{
			string globalConfig = QuestNewConfig.Instance.GetGlobalConfig("GuideLineShowTime");
			if (!string.IsNullOrEmpty(globalConfig))
			{
				double.TryParse(globalConfig, out GuideLineShowTime);
			}
		}
		return TimeUtil.Instance.GetServerTime() - guideLineStartShowTime <= GuideLineShowTime;
	}

	private bool UpdateMovingState()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseMoveComponent>() : null);
		}
		BaseMoveComponent baseMoveComponent = (BaseMoveComponent)obj;
		if (baseMoveComponent == null)
		{
			SetMovingState(value: false);
			return false;
		}
		return SetMovingState(baseMoveComponent.IsMoving);
	}

	private void UpdateCurSpawn(float delta)
	{
		if (CurProcess != null && ObjectUtils.IsValid((UObject)(object)PersistentSpline))
		{
			TimeElapse = MathUtils.Instance.Clamp(TimeElapse + delta / 50f, 0f, 1f);
			CurSpawn = MathUtils.Instance.Lerp(LerpStartSpawn, LerpTargetSpawn, TimeElapse);
			PersistentSpline.NS_Fx_WayFinding.SetNiagaraVariableFloat("Spawn", CurSpawn);
			if (TimeElapse >= 1f && LastTimeElapse < 1f)
			{
				FinishLerp();
			}
			LastTimeElapse = TimeElapse;
		}
	}

	private void FinishLerp()
	{
		CurProcess.Finished = true;
		ProcessList.RemoveAt(0);
		CurProcess = null;
	}

	private void UpdateQuestGuideline()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected I4, but got Unknown
		if (!ObjectUtils.IsValid((UObject)(object)PersistentSpline))
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "GuideLineAssistant:UE.BP_Fx_WayFinding_C还未加载", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LogicTreeContainer currentTrack = GetCurrentTrack();
		if (currentTrack == null)
		{
			DisableQuestGuideLine();
			return;
		}
		BehaviorNodeBase showGuideLineNode = currentTrack.GetShowGuideLineNode();
		if (showGuideLineNode == null)
		{
			DisableQuestGuideLine();
			return;
		}
		Vector nodeTrackPosition = currentTrack.GetNodeTrackPosition(showGuideLineNode.NodeId);
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (nodeTrackPosition == null || playerLocation == null)
		{
			DisableQuestGuideLine();
			return;
		}
		StartVector.Set(playerLocation.X, playerLocation.Y, playerLocation.Z);
		UWorld? world = GlobalData.World;
		FVector val = StartVector.ToUeVectorOld();
		FVector val2 = nodeTrackPosition.ToUeVectorOld();
		URoadNetNavigationPath val3 = URoadNetNavigationSystem.RoadNet_FindPathToLocationSynchronously((UObject)(object)world, ref val, ref val2);
		if (val3 == null || val3.PathPoints.Num() == 0)
		{
			DisableQuestGuideLine();
			return;
		}
		if ((double)val3.Length <= currentTrack.GetGuideLineHideDistance(showGuideLineNode.NodeId) * 100.0)
		{
			DisableQuestGuideLine();
			return;
		}
		PathPointsPersistent.Empty(true);
		for (int i = 0; i < val3.PathPoints.Num(); i++)
		{
			FVectorDouble val4 = UKismetMathLibrary.Conv_VectorToVectorDouble(val3.PathPoints.Get(i));
			PathPointsPersistent.Add(val4);
		}
		UpdatePersistentSpline(PersistentSpline.Spline, PathPointsPersistent, 4);
		PersistentSpline.EnsureEffect();
		BehaviorNodeBase currentActiveChildQuestNode = currentTrack.GetCurrentActiveChildQuestNode();
		if (currentActiveChildQuestNode != null)
		{
			((UFXSystemComponent)PersistentSpline.NS_Fx_WayFinding).SetIntParameter(FNameUtil.GetDynamicFName("Type") ?? FNameUtil.NONE, (int)currentActiveChildQuestNode.NavigationStyle);
		}
	}

	private void UpdatePersistentSpline(USplineComponent spline, TArray<FVectorDouble> pathPoints, int stepFactor)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		spline.ClearSplinePoints(true);
		TArray<FVectorDouble> val = new TArray<FVectorDouble>();
		for (int i = 0; i < pathPoints.Num() - 1; i++)
		{
			FVectorDouble val2 = pathPoints.Get(i);
			FVectorDouble val3 = pathPoints.Get(i + 1);
			val.Add(val2);
			if (Math.Abs(val3.Z - val2.Z) > 2000.0)
			{
				break;
			}
			if (i + 1 == pathPoints.Num() - 1)
			{
				val.Add(val3);
			}
		}
		spline.D_SetSplinePoints(ref val, (ESplineCoordinateSpace)1, true);
		QuestGuidePoints.Empty(true);
		float splineLength = spline.GetSplineLength();
		for (int j = 0; j < spline.GetNumberOfSplinePoints() - 1; j++)
		{
			float distanceAlongSplineAtSplinePoint = spline.GetDistanceAlongSplineAtSplinePoint(j);
			float distanceAlongSplineAtSplinePoint2 = spline.GetDistanceAlongSplineAtSplinePoint(j + 1);
			float num = (distanceAlongSplineAtSplinePoint2 - distanceAlongSplineAtSplinePoint) / (float)stepFactor;
			for (float num2 = distanceAlongSplineAtSplinePoint; num2 <= distanceAlongSplineAtSplinePoint2 && num2 <= splineLength; num2 += num)
			{
				FVectorDouble val4 = spline.D_GetLocationAtDistanceAlongSpline(num2, (ESplineCoordinateSpace)1);
				FVectorDouble val5 = default;
				bool flag = UNavigationSystemV1.D_K2_ProjectPointToNavigation((UObject)(object)GlobalData.World, ref val4, ref val5, (ANavigationData)null, default(TSubclassOf<UNavigationQueryFilter>), ProjectQueryExtVector.ToUeVector(false), -1.0);
				FVectorDouble val6 = val4;
				if (flag)
				{
					val6 = val5;
				}
				QuestGuidePoints.Add(val6);
			}
		}
		spline.D_SetSplinePoints(ref QuestGuidePoints, (ESplineCoordinateSpace)1, true);
		ChangeAnimType(EAnimType.Show);
	}

	private void ChangeAnimType(EAnimType type)
	{
		LerpStartSpawn = CurSpawn;
		TimeElapse = 0f;
		LastTimeElapse = 0f;
		switch (type)
		{
		case EAnimType.Show:
			LerpTargetSpawn = 2f;
			break;
		case EAnimType.Hide:
			LerpTargetSpawn = 0f;
			break;
		}
	}

	private bool SetMovingState(bool value)
	{
		if (Moving != value)
		{
			Moving = value;
			return true;
		}
		return false;
	}

	private LogicTreeContainer? GetCurrentTrack(Nullable btType = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected I4, but got Unknown
		BtType val = btType ?? CurBtType;
		LogicTreeContainer result = null;
		switch (val - 1)
		{
		case 0:
		case 4:
			result = QuestNewModel.Instance.GetCurTrackedQuest();
			break;
		case 1:
			result = LevelPlayModel.Instance.GetTrackLevelPlayInfo();
			break;
		}
		return result;
	}
}
