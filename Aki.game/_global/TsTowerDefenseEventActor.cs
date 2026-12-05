using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/TowerDefenseEvent/Item/TsTowerDefenseEventActor.TsTowerDefenseEventActor_C")]
public class TsTowerDefenseEventActor : AKuroGridLevelActor, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TClearFunction _003C0_003E__ClearPooledActor;
	}

	private static Stat UpdateBuildStateStat;

	private static FName NormalLayer;

	private static FName Preview;

	private static FName Idle;

	private static FName Hidden;

	private static FName MaterialLayer;

	private static FName Normal;

	private static FName HaveMoney;

	private static FName NoMoney;

	private static FName PreviewRemove;

	private static FName RangeLayer;

	private static FName Attack;

	private static FName HaveMoneyRange;

	private static FName NoMoneyRange;

	[StaticVariableRuleIgnore]
	private static FKuroBuildingGridCellVector BuildingGridCellVectorTemp;

	private static Vector2D GridSizeTemp;

	private static Dictionary<int, TsTowerDefenseEventActor> AllTrapActors;

	private ITowerDefenseEventTrapBaseInfo? TrapData;

	private string PrefabPath = "";

	private readonly Vector2D TrapSize = Vector2D.Create(0.0, 0.0);

	private readonly Vector2D Coords = Vector2D.Create(0.0, 0.0);

	private readonly Dictionary<FName, FName> CurrentLayerStates = new Dictionary<FName, FName>();

	private bool IsVisibleInternal;

	private bool IsPreRemove;

	private ULTweener? PositionTweener;

	private ULTweener? RotationTweener;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/TowerDefenseEvent/Item/TsTowerDefenseEventActor.TsTowerDefenseEventActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public bool IsVisible => IsVisibleInternal;

	static TsTowerDefenseEventActor()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		UpdateBuildStateStat = Stat.Create("TsTowerDefenseEventActor.UpdateBuildState", "", "");
		NormalLayer = FNameUtil.GetCheckDynamicFName("NormalLayer");
		Preview = FNameUtil.GetCheckDynamicFName("Preview");
		Idle = FNameUtil.GetCheckDynamicFName("Idle");
		Hidden = FNameUtil.GetCheckDynamicFName("Hidden");
		MaterialLayer = FNameUtil.GetCheckDynamicFName("MaterialLayer");
		Normal = FNameUtil.GetCheckDynamicFName("Normal");
		HaveMoney = FNameUtil.GetCheckDynamicFName("HaveMoney");
		NoMoney = FNameUtil.GetCheckDynamicFName("NoMoney");
		PreviewRemove = FNameUtil.GetCheckDynamicFName("PreviewRemove");
		RangeLayer = FNameUtil.GetCheckDynamicFName("RangeLayer");
		Attack = FNameUtil.GetCheckDynamicFName("Attack");
		HaveMoneyRange = FNameUtil.GetCheckDynamicFName("HaveMoneyRange");
		NoMoneyRange = FNameUtil.GetCheckDynamicFName("NoMoneyRange");
		GridSizeTemp = Vector2D.Create(0.0, 0.0);
		AllTrapActors = new Dictionary<int, TsTowerDefenseEventActor>();
	}

	public static void ResetStaticDefaultValue()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		UpdateBuildStateStat = null;
		NormalLayer = FName.op_Implicit((string)null);
		Preview = FName.op_Implicit((string)null);
		Idle = FName.op_Implicit((string)null);
		Hidden = FName.op_Implicit((string)null);
		MaterialLayer = FName.op_Implicit((string)null);
		Normal = FName.op_Implicit((string)null);
		HaveMoney = FName.op_Implicit((string)null);
		NoMoney = FName.op_Implicit((string)null);
		PreviewRemove = FName.op_Implicit((string)null);
		RangeLayer = FName.op_Implicit((string)null);
		Attack = FName.op_Implicit((string)null);
		HaveMoneyRange = FName.op_Implicit((string)null);
		NoMoneyRange = FName.op_Implicit((string)null);
		GridSizeTemp = null;
		AllTrapActors = null;
	}

	public ITowerDefenseEventTrapBaseInfo? GetTapModel()
	{
		return TrapData;
	}

	public string? Init(ITowerDefenseEventTrapBaseInfo trapModel, AKuroBuildingGrid? grid = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		TrapData = trapModel;
		UpdateGridLevel();
		ITowerDefenseEventTrapInfo towerDefenseEventTrapInfo = trapModel as ITowerDefenseEventTrapInfo;
		AKuroBuildingGrid val = ((AKuroGridLevelActor)this).OccupiedGrid.Get();
		bool flag = val != null && ((UnrealObject)val).IsValid();
		if (flag && (!trapModel.IsValid() || !TrapSize.Equals(trapModel.GridSize, 9.999999747378752E-05) || ((AKuroGridLevelActor)this).OccupiedGrid.Get() != grid || (towerDefenseEventTrapInfo != null && !Coords.Equals(towerDefenseEventTrapInfo.Coords, 9.999999747378752E-05))))
		{
			AKuroBuildingGrid val2 = ((AKuroGridLevelActor)this).OccupiedGrid.Get();
			if (val2 != null)
			{
				val2.UnoccupyTarget((UObject)(object)this);
			}
			flag = false;
		}
		if (!trapModel.IsValid())
		{
			Hide();
		}
		else
		{
			if (!flag && grid != null && towerDefenseEventTrapInfo != null)
			{
				BuildingGridCellVectorTemp.X = (int)towerDefenseEventTrapInfo.Coords.X;
				BuildingGridCellVectorTemp.Y = (int)towerDefenseEventTrapInfo.Coords.Y;
				float num = trapModel.Degree;
				if (!grid.OccupyTarget(ref BuildingGridCellVectorTemp, (UObject)(object)this, ref num))
				{
					return "占用格子失败";
				}
				Coords.Set(towerDefenseEventTrapInfo.Coords.X, towerDefenseEventTrapInfo.Coords.Y);
			}
			Built();
			AllTrapActors[(int)trapModel.Uid] = this;
		}
		return null;
	}

	public void Destroy(string reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		AKuroBuildingGrid val = ((AKuroGridLevelActor)this).OccupiedGrid.Get();
		if (val != null && ((UnrealObject)val).IsValid())
		{
			((AKuroGridLevelActor)this).OccupiedGrid.Get().UnoccupyTarget((UObject)(object)this);
		}
		ITowerDefenseEventTrapBaseInfo? trapData = TrapData;
		if (trapData != null && trapData.IsValid())
		{
			AllTrapActors.Remove((int)TrapData.Uid);
		}
		TrapData = null;
		UpdateGridLevel();
		Coords.Set(0.0, 0.0);
		ActorSystem instance = ActorSystem.Instance;
		TClearFunction val2 = _003C_003EO._003C0_003E__ClearPooledActor;
		if (val2 == null)
		{
			TClearFunction val3 = ClearPooledActor;
			_003C_003EO._003C0_003E__ClearPooledActor = val3;
			val2 = val3;
		}
		instance.Put(reason, (AActor)(object)this, val2);
	}

	private static void ClearPooledActor(AActor actor)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		UKuroActorManager.ClearAcquiredComponents(actor);
		UKuroActorManager.ResetDelegates(actor);
		actor.K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		actor.SetActorHiddenInGame(true);
		TArray<UActorComponent> val = actor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UActorComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			if (!((UnrealObject)val.Get(i)).IsValid())
			{
				Log.Instance.Error((ELogModule)6, (ELogAuthor)94, "ActorPoolGuard.CleanActorBeforeEnPool: component is invalid", new ReadOnlySpan<(string, object)>(("actor", (object)((UnrealUObject)actor).GetName())));
			}
			else
			{
				UKuroActorManager.UnregisterComponent(val.Get(i));
			}
		}
		actor.SetActorTickEnabled(false);
		actor.SetActorEnableCollision(false);
	}

	private void UpdateGridLevel()
	{
		string text = "";
		float num = 0f;
		float num2 = 0f;
		if (TrapData != null)
		{
			text = TrapData.PrefabPath ?? "";
			num = (int)TrapData.GridSize.X;
			num2 = (int)TrapData.GridSize.Y;
		}
		if (!(PrefabPath == text) || TrapSize.X != (double)num || TrapSize.Y != (double)num2)
		{
			PrefabPath = text;
			TrapSize.Set((double)num, (double)num2);
			BuildingGridCellVectorTemp.X = (int)num;
			BuildingGridCellVectorTemp.Y = (int)num2;
			FSoftObjectPath val = UKismetSystemLibrary.MakeSoftObjectPath(text);
			TSoftObjectPtr<UObject> val2 = UKismetSystemLibrary.Conv_SoftObjPathToSoftObjRef(ref val);
			((AKuroGridLevelActor)this).Initialize(val2.As<UWorld>(), ref BuildingGridCellVectorTemp);
		}
	}

	public ETowerDefenseEventBuildState UpdateBuildState(AKuroBuildingGrid grid, Vector2D coords, float degree, Vector location, Rotator rotation, OutPollutedNum outPollutedNum)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		UpdateBuildPosition(location, rotation);
		ETowerDefenseEventBuildState eTowerDefenseEventBuildState = ETowerDefenseEventBuildState.Invalid;
		if (TowerDefenseEventModel.Instance.ValidateBuildTrap(TrapData))
		{
			int num = (outPollutedNum.PollutedNum = GetPollutedCellNum(grid, coords, degree));
			if (num > 0)
			{
				eTowerDefenseEventBuildState = ETowerDefenseEventBuildState.Polluted;
				if (TrapDefenseModel.Instance.BattleData.GetCurrentPurificationItemCount() >= num)
				{
					eTowerDefenseEventBuildState |= ETowerDefenseEventBuildState.Valid;
				}
			}
			else
			{
				eTowerDefenseEventBuildState = ETowerDefenseEventBuildState.Valid;
			}
		}
		bool flag = (eTowerDefenseEventBuildState & ETowerDefenseEventBuildState.Valid) == ETowerDefenseEventBuildState.Valid;
		FName materialState = (flag ? HaveMoney : NoMoney);
		SetMaterialState(materialState);
		SetNormalState(Preview);
		FName rangeState = (flag ? HaveMoneyRange : NoMoneyRange);
		SetRangeState(rangeState);
		return eTowerDefenseEventBuildState;
	}

	private void UpdateBuildPosition(Vector location, Rotator rotation)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (TrapData == null)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (IsVisibleInternal)
		{
			flag = !TrapData.Position.Equals(location, 9.999999747378752E-05);
			flag2 = !TrapData.Rotation.Equals(rotation, 0.0001f);
			if (!flag && !flag2)
			{
				return;
			}
		}
		if (!IsVisibleInternal)
		{
			((AActor)this).D_K2_SetActorLocationAndRotation(location.ToUeVector(false), rotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
			return;
		}
		if (flag)
		{
			ULTweener? positionTweener = PositionTweener;
			if (positionTweener != null)
			{
				positionTweener.Kill(false);
			}
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			WorldController.Instance.ToWorldRelativeLocation((IVector)(object)location, (IVector)(object)commonTempVector);
			PositionTweener = ULTweenBPLibrary.WorldPositionTo(((AActor)this).RootComponent, commonTempVector.ToUeVectorOld(), 0.1f, 0f, (LTweenEase)5);
		}
		if (flag2)
		{
			ULTweener? rotationTweener = RotationTweener;
			if (rotationTweener != null)
			{
				rotationTweener.Kill(false);
			}
			RotationTweener = ULTweenBPLibrary.WorldRotatorTo(((AActor)this).RootComponent, rotation.ToUeRotator(), true, 0.1f, 0f, (LTweenEase)5);
		}
	}

	private int GetPollutedCellNum(AKuroBuildingGrid grid, Vector2D coords, float degree)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		string buildingGridGuidString = grid.GetBuildingGridGuidString();
		Vector2D gridSizeTemp = GridSizeTemp;
		UpdateSizeByDegree(gridSizeTemp, degree);
		FKuroBuildingGridCellVector buildingGridCellVectorTemp = BuildingGridCellVectorTemp;
		HashSet<int> hashSet = new HashSet<int>();
		int num = (int)gridSizeTemp.Y;
		int num2 = (int)gridSizeTemp.X;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				buildingGridCellVectorTemp.X = (int)coords.X + j;
				buildingGridCellVectorTemp.Y = (int)coords.Y + i;
				int index = 0;
				if (grid.GetCellIndex(ref buildingGridCellVectorTemp, ref index))
				{
					int num3 = BuildingGridModel.Instance.IsCellPolluted(buildingGridGuidString, index);
					if (num3 > 0)
					{
						hashSet.Add(num3);
					}
				}
			}
		}
		return hashSet.Count;
	}

	private void UpdateSizeByDegree(Vector2D outGridSize, float degree)
	{
		Vector2D gridSize = TrapData.GridSize;
		if ((degree > 45f && degree < 135f) || (degree > -135f && degree < -45f))
		{
			outGridSize.X = gridSize.Y;
			outGridSize.Y = gridSize.X;
		}
		else
		{
			outGridSize.X = gridSize.X;
			outGridSize.Y = gridSize.Y;
		}
	}

	public void PrepareRemove()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		IsPreRemove = true;
		if (((AKuroGridLevelActor)this).IsLevelShown())
		{
			SetMaterialState(PreviewRemove);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnLevelShown()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTowerDefenseEventActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnLevelShown"), StaticClass(), ref num, ref num2))
		{
			((AKuroGridLevelActor)this).OnLevelShown_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected override void OnLevelShown_Implementation()
	{
		((AKuroGridLevelActor)this).OnLevelShown_Implementation();
		if (IsPreRemove)
		{
			PrepareRemove();
		}
	}

	public void ResetRemove()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		IsPreRemove = false;
		SetMaterialState(Normal);
	}

	public void Hide()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SetRangeState(Attack);
		SetMaterialState(Normal);
		SetNormalState(Hidden);
	}

	private void Built()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		SetMaterialState(Normal);
		SetNormalState(Idle);
		UpdateRangeState();
	}

	private void SetNormalState(FName state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		CurrentLayerStates[NormalLayer] = state;
		((AKuroGridLevelActor)this).SetLayerState(NormalLayer, state, 1f);
		IsVisibleInternal = state != Hidden;
		if (!IsVisibleInternal)
		{
			ULTweener? positionTweener = PositionTweener;
			if (positionTweener != null)
			{
				positionTweener.Kill(false);
			}
			PositionTweener = null;
			ULTweener? rotationTweener = RotationTweener;
			if (rotationTweener != null)
			{
				rotationTweener.Kill(false);
			}
			RotationTweener = null;
		}
	}

	private void SetMaterialState(FName state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentLayerStates.ContainsKey(MaterialLayer) || !(CurrentLayerStates[MaterialLayer] == state))
		{
			CurrentLayerStates[MaterialLayer] = state;
			((AKuroGridLevelActor)this).SetLayerState(MaterialLayer, state, 1f);
		}
	}

	private void UpdateRangeState()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ITowerDefenseEventTrapBaseInfo? trapData = TrapData;
		if (trapData != null && trapData.IsValid())
		{
			FName rangeState = (TowerDefenseEventController.Instance.IsFighting() ? Attack : HaveMoneyRange);
			SetRangeState(rangeState);
		}
	}

	private void SetRangeState(FName state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentLayerStates.ContainsKey(RangeLayer) || !(CurrentLayerStates[RangeLayer] == state))
		{
			CurrentLayerStates[RangeLayer] = state;
			((AKuroGridLevelActor)this).SetLayerState(RangeLayer, state, 1f);
		}
	}

	public static TsTowerDefenseEventActor? GetTrapActor(int uid)
	{
		if (!AllTrapActors.TryGetValue(uid, out TsTowerDefenseEventActor value))
		{
			return null;
		}
		return value;
	}

	public static void UpdateTrapRangeState()
	{
		foreach (TsTowerDefenseEventActor value in AllTrapActors.Values)
		{
			value.UpdateRangeState();
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/TowerDefenseEvent/Item/TsTowerDefenseEventActor.TsTowerDefenseEventActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTowerDefenseEventActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTowerDefenseEventActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTowerDefenseEventActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_OnLevelShown_Implementation()
	{
		((AKuroGridLevelActor)this).OnLevelShown_Implementation();
	}
}
