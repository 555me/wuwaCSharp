using System;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.Module.Map;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

[Model(0)]
public class MotorParkourMapModel : ModelBase
{
	private USplineComponent? SplineComponent;

	private float Scale = 1f;

	private Vector2D CenterOffset = Vector2D.Create();

	private float StartDist;

	private readonly Vector2D SplinePoint2D = Vector2D.Create();

	private readonly Vector2D TmpVector2D = Vector2D.Create();

	public readonly Vector2D EndPointOffset = Vector2D.Create();

	public FRotator EndPointRotator = new FRotator();

	public readonly TArray<FVector2D> SplinePoints = new TArray<FVector2D>();

	public readonly TArray<FVector2D> PathTakenSplinePoints = new TArray<FVector2D>();

	private static MotorParkourMapModel? _Instance;

	public static MotorParkourMapModel Instance => _Instance;

	public void InitSplinePoints(int splineId, float scale, Vector2D centerOffset, int startIndex, int endIndex)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		Scale = scale;
		CenterOffset = centerOffset;
		if (Global.BaseCharacter == null)
		{
			Log.Instance.Error((ELogModule)313, (ELogAuthor)72, "当前角色实体不存在，样条线组件无法绑定角色实体", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SplineComponent = GameSplineModel.Instance.LoadAndGetSplineComponent(splineId, Global.BaseCharacter.EntityId, EIdType.EntityId);
		if (SplineComponent == null)
		{
			Log.Instance.Error((ELogModule)313, (ELogAuthor)72, "摩托车跑酷spline获取失败", new ReadOnlySpan<(string, object)>(("SplineId", (object)splineId)));
			return;
		}
		StartDist = SplineComponent.GetDistanceAlongSplineAtSplinePoint(0);
		StartDist = SplineComponent.GetDistanceAlongSplineAtSplinePoint(startIndex);
		float distanceAlongSplineAtSplinePoint = SplineComponent.GetDistanceAlongSplineAtSplinePoint(endIndex);
		GetSplinePoints(distanceAlongSplineAtSplinePoint, SplinePoints, StartDist == distanceAlongSplineAtSplinePoint);
		FVector2D val = SplinePoints.Get(SplinePoints.Num() - 1);
		EndPointOffset.Set((double)val.X, (double)val.Y);
		FVectorDouble val2 = SplineComponent.D_GetArriveTangentAtSplinePoint(endIndex, (ESplineCoordinateSpace)1);
		EndPointRotator.Yaw = 0f - (float)(Math.Atan2(val2.Y, val2.X) * 57.295780181884766 + 90.0);
	}

	public TArray<FVector2D> GetPathTakenSplinePoints()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (SplineComponent == null)
		{
			return PathTakenSplinePoints;
		}
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (playerLocation == null)
		{
			return PathTakenSplinePoints;
		}
		USplineComponent? splineComponent = SplineComponent;
		FVectorDouble val = playerLocation.ToUeVector(false);
		float num = splineComponent.D_FindInputKeyClosestToWorldLocation(ref val);
		float distanceAlongSplineAtSplineInputKey = SplineComponent.GetDistanceAlongSplineAtSplineInputKey(num);
		GetSplinePoints(distanceAlongSplineAtSplineInputKey, PathTakenSplinePoints);
		return PathTakenSplinePoints;
	}

	public void GetSplinePoints(float endDistance, TArray<FVector2D> array, bool forcePassSplineStartPoint = false)
	{
		if (SplineComponent == null)
		{
			Log.Instance.Error((ELogModule)313, (ELogAuthor)72, "样条线组件不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		array.Empty(true);
		float splineLength = SplineComponent.GetSplineLength();
		bool flag = endDistance < StartDist;
		if (forcePassSplineStartPoint | flag)
		{
			AddPoints(StartDist, splineLength, array);
			AddPoints(0f, endDistance, array);
		}
		else
		{
			AddPoints(StartDist, endDistance, array);
		}
	}

	public void AddPoints(float startDist, float endDist, TArray<FVector2D> array)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (SplineComponent == null)
		{
			Log.Instance.Error((ELogModule)313, (ELogAuthor)72, "样条线组件不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		for (float num = startDist; num != endDist; num = Math.Min(num + 1000f, endDist))
		{
			FVectorDouble val = SplineComponent.D_GetLocationAtDistanceAlongSpline(num, (ESplineCoordinateSpace)1);
			TmpVector2D.Set(val.X, val.Y);
			MapUtil.WorldPosition2UiPosition2D(TmpVector2D).Multiply((double)Scale, SplinePoint2D).Subtraction(CenterOffset, SplinePoint2D);
			array.Add(SplinePoint2D.ToUeVector2D(false));
		}
	}

	public static MotorParkourMapModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MotorParkourMapModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotorParkourMapModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public MotorParkourMapModel()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
	}
}
