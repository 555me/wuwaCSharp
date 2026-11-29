using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;
using UnrealEngine;

public class TowerDefenseEventRaycastResult
{
	private FKuroBuildingGridRaycastResult BuildingGridRaycastResult = new FKuroBuildingGridRaycastResult();

	public Vector Start = Vector.Create();

	public Vector End = Vector.Create();

	public TsTowerDefenseEventActor? Target;

	public TsTowerDefenseEventActor? RaycastTarget;

	public AKuroBuildingGrid? Grid;

	public Vector Location = Vector.Create();

	public Rotator Rotation = Rotator.Create();

	public Vector2D Coords = Vector2D.Create(0.0, 0.0);

	public float Degree;

	public Vector Normal = Vector.Create();

	public ETowerDefenseEventTrapPlacementType PlacementType = ETowerDefenseEventTrapPlacementType.Ground;

	public bool IsStateDirty;

	public bool IsInvalidPlacement;

	public bool IsCanPlace;

	public bool IsCanBuild;

	public bool IsPolluted;

	public int PollutedNum;

	public bool IsCanRecycle;

	public bool Raycast(TsTowerDefenseEventActor? target, ETowerDefenseEventTrapPlacementType placementType, float degree, bool canRecycle)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		Start.DeepCopy(CameraModel.Instance.MainModel.CameraLocation);
		CameraModel.Instance.MainModel.CameraRotator.Vector(End);
		End.MultiplyEqual(10000.0);
		End.AdditionEqual(Start);
		PlacementType = placementType;
		BuildingGridRaycastResult.Target = new TWeakObjectPtr<UObject>((UObject)(object)target);
		BuildingGridRaycastResult.DegreeAlongNormal = degree;
		BuildingGridRaycastResult.RaycastTarget = new TWeakObjectPtr<UObject>((UObject)null);
		UWorld? world = GlobalData.World;
		FVectorDouble val = Start.ToUeVector(false);
		FVectorDouble val2 = End.ToUeVector(false);
		bool flag = UKuroBuildingGridSubsystem.K2_RaycastGrid((UObject)(object)world, ref val, ref val2, ref BuildingGridRaycastResult);
		if (flag)
		{
			Target = BuildingGridRaycastResult.Target.Get() as TsTowerDefenseEventActor;
			RaycastTarget = BuildingGridRaycastResult.RaycastTarget.Get() as TsTowerDefenseEventActor;
			Grid = TWeakObjectPtr<AKuroBuildingGrid>.op_Implicit(BuildingGridRaycastResult.Grid);
			Vector location = Location;
			val = BuildingGridRaycastResult.Location;
			location.DeepCopy(ref val);
			Rotator rotation = Rotation;
			FQuat rotation2 = BuildingGridRaycastResult.Rotation;
			FRotator val3 = rotation2.Rotator();
			rotation.DeepCopy(ref val3);
			Coords.Set((double)BuildingGridRaycastResult.Coords.X, (double)BuildingGridRaycastResult.Coords.Y);
			Degree = BuildingGridRaycastResult.DegreeAlongNormal;
			Vector normal = Normal;
			FVector normal2 = BuildingGridRaycastResult.Normal;
			val = FVectorDouble.op_Implicit(ref normal2);
			normal.DeepCopy(ref val);
			IsStateDirty = UpdateRaycastState(target, canRecycle);
			return flag;
		}
		Reset();
		return flag;
	}

	public void Reset()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BuildingGridRaycastResult.Target = new TWeakObjectPtr<UObject>((UObject)null);
		BuildingGridRaycastResult.RaycastTarget = new TWeakObjectPtr<UObject>((UObject)null);
		Target = null;
		RaycastTarget = null;
		Grid = null;
		Location.Set(0.0, 0.0, 0.0);
		Rotation.Set(0f, 0f, 0f);
		Coords.Set(0.0, 0.0);
		Degree = 0f;
		Normal.Set(0.0, 0.0, 0.0);
		IsStateDirty = UpdateRaycastState(Target, canRecycle: false);
	}

	private bool UpdateRaycastState(TsTowerDefenseEventActor? target, bool canRecycle)
	{
		bool flag = UpdateBuildState(target);
		bool flag2 = UpdateRecycleState(canRecycle);
		return flag | flag2;
	}

	private bool UpdateBuildState(TsTowerDefenseEventActor? target)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		PollutedNum = 0;
		if (target != null && target == Target)
		{
			if (TowerDefenseEventUtility.ValidatePlacementWithGridNormal(PlacementType, Normal))
			{
				flag2 = true;
				OutPollutedNum outPollutedNum = new OutPollutedNum();
				ETowerDefenseEventBuildState eTowerDefenseEventBuildState = target.UpdateBuildState(Grid, Coords, Degree, Location, Rotation, outPollutedNum);
				PollutedNum = outPollutedNum.PollutedNum;
				flag3 = (eTowerDefenseEventBuildState & ETowerDefenseEventBuildState.Valid) == ETowerDefenseEventBuildState.Valid;
				flag4 = (eTowerDefenseEventBuildState & ETowerDefenseEventBuildState.Polluted) == ETowerDefenseEventBuildState.Polluted;
			}
			else
			{
				flag = true;
			}
		}
		bool result = IsInvalidPlacement != flag || IsCanPlace != flag2 || IsCanBuild != flag3 || IsPolluted != flag4;
		IsInvalidPlacement = flag;
		IsCanPlace = flag2;
		IsCanBuild = flag3;
		IsPolluted = flag4;
		return result;
	}

	private bool UpdateRecycleState(bool canRecycle)
	{
		bool flag = canRecycle && RaycastTarget != null;
		bool result = IsCanRecycle != flag;
		IsCanRecycle = flag;
		return result;
	}

	public TowerDefenseEventRaycastResult()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
