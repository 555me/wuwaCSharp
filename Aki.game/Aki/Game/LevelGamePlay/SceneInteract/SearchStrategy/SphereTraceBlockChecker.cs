using System;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

public class SphereTraceBlockChecker : SceneInteractBlockChecker
{
	private const int SPHERE_TRACE_RADIUS = 1;

	private readonly Vector AscendMidLocation = Vector.Create();

	private readonly Vector EndLocation = Vector.Create();

	private readonly Vector TmpToDest = Vector.Create();

	private readonly Vector TmpUpDir = Vector.Create();

	private readonly string TraceProfileKey;

	private UTraceSphereElement? SphereTrace;

	public SphereTraceBlockChecker(string TraceProfileKey)
	{
		this.TraceProfileKey = TraceProfileKey;
	}

	public override void Dispose()
	{
		SphereTrace = null;
	}

	public override bool IsBlocked(Vector destLocation, ISceneInteractSearchParams @params, bool useAscendSegment, Func<bool, UTraceBaseElement, bool> filterTraceResult, bool debugDraw, AActor? describeIgnoreActor = null, Vector? startLocation = null, string? debugTargetLabel = null)
	{
		UTraceSphereElement orCreateSphereTrace = GetOrCreateSphereTrace(@params);
		if (orCreateSphereTrace == null)
		{
			return false;
		}
		Vector val = startLocation ?? @params.CurrentRoleLocation;
		AscendMidLocation.DeepCopy(val);
		if (useAscendSegment)
		{
			CalcAscendMidLocation(val, destLocation, @params, AscendMidLocation);
			if (!AscendMidLocation.Equals(val, 9.999999747378752E-05))
			{
				TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)orCreateSphereTrace, (IVector)(object)val);
				EndLocation.DeepCopy(AscendMidLocation);
				TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)orCreateSphereTrace, (IVector)(object)EndLocation);
				bool arg = TraceElementCommon.Instance.SphereTrace(orCreateSphereTrace, TraceProfileKey);
				bool flag = filterTraceResult(arg, (UTraceBaseElement)(object)orCreateSphereTrace);
				if (debugDraw)
				{
					if (flag)
					{
						DescribeBlocker((UTraceBaseElement)(object)orCreateSphereTrace, describeIgnoreActor, drawHitPoint: true, debugTargetLabel);
					}
					else if (debugTargetLabel == null)
					{
						SceneInteractDebugDraw.DrawTraceSegment(val, AscendMidLocation, blocked: false, "");
					}
				}
				if (flag)
				{
					return true;
				}
			}
		}
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)orCreateSphereTrace, (IVector)(object)AscendMidLocation);
		EndLocation.DeepCopy(destLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)orCreateSphereTrace, (IVector)(object)EndLocation);
		bool arg2 = TraceElementCommon.Instance.SphereTrace(orCreateSphereTrace, TraceProfileKey);
		bool flag2 = filterTraceResult(arg2, (UTraceBaseElement)(object)orCreateSphereTrace);
		if (debugDraw)
		{
			if (flag2)
			{
				DescribeBlocker((UTraceBaseElement)(object)orCreateSphereTrace, describeIgnoreActor, drawHitPoint: true, debugTargetLabel);
			}
			else if (debugTargetLabel == null)
			{
				SceneInteractDebugDraw.DrawTraceSegment(AscendMidLocation, destLocation, blocked: false, "");
			}
		}
		return flag2;
	}

	private string DescribeBlocker(UTraceBaseElement element, AActor? ignoreActor, bool drawHitPoint, string? targetLabel = null)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UKuroHitResult hitResult = element.HitResult;
		TArray<TWeakObjectPtr<AActor>> val = ((hitResult != null) ? hitResult.Actors : null);
		if (hitResult == null || val == null)
		{
			return "";
		}
		for (int i = 0; i < val.Num(); i++)
		{
			AActor val2 = val.Get(i).Get();
			if (val2 != null && val2 != ignoreActor)
			{
				float value = ((i < hitResult.DistanceArray.Num()) ? hitResult.DistanceArray.Get(i) : (-1f));
				string text = ((targetLabel == null) ? $"{((UnrealUObject)val2).GetName()} d={value:F0}" : $"遮挡={((UnrealUObject)val2).GetName()} 遮挡后长度={value:F0}\n目标 {targetLabel}");
				if (drawHitPoint)
				{
					Vector val3 = Vector.Create();
					TraceElementCommon.Instance.GetHitLocation(hitResult, i, (IVector)(object)val3);
					SceneInteractDebugDraw.DrawBlockHitPoint(val3, text);
				}
				return text;
			}
		}
		return "";
	}

	private void CalcAscendMidLocation(Vector charLoc, Vector destLocation, ISceneInteractSearchParams @params, Vector outMidLocation)
	{
		outMidLocation.DeepCopy(charLoc);
		EntityHandle? currentRoleEntityHandle = @params.CurrentRoleEntityHandle;
		object obj;
		if (currentRoleEntityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentRoleEntityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		}
		BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
		if (baseActorComponent != null)
		{
			TmpUpDir.DeepCopy(baseActorComponent.ActorGravityDirectProxy);
			TmpUpDir.MultiplyEqual(-1.0);
			TmpUpDir.Normalize(9.99999993922529E-09);
			TmpToDest.DeepCopy(destLocation);
			TmpToDest.SubtractionEqual(charLoc);
			double num = Vector.DotProduct(TmpToDest, TmpUpDir);
			if (!(num <= 0.0))
			{
				TmpUpDir.MultiplyEqual(num);
				outMidLocation.AdditionEqual(TmpUpDir);
			}
		}
	}

	private UTraceSphereElement? GetOrCreateSphereTrace(ISceneInteractSearchParams @params)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (SphereTrace == null)
		{
			SphereTrace = new UTraceSphereElement();
			((UTraceBaseElement)SphereTrace).bIsSingle = false;
			((UTraceBaseElement)SphereTrace).bIgnoreSelf = true;
			((UTraceBaseElement)SphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
			SphereTrace.Radius = 1f;
		}
		EntityHandle? currentRoleEntityHandle = @params.CurrentRoleEntityHandle;
		object obj;
		if (currentRoleEntityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentRoleEntityHandle.Entity;
			obj = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
		}
		AActor val = (AActor)obj;
		if (val != null)
		{
			((UTraceBaseElement)SphereTrace).WorldContextObject = (UObject)(object)val;
		}
		else
		{
			((UTraceBaseElement)SphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		}
		return SphereTrace;
	}
}
