using System;
using UnrealEngine;

public class TraceElementCommon : Singleton
{
	private const bool OPEN_PROFILE_TEST = true;

	private const string NO_PROFILE_KEY = "";

	private int LineTraceFrame;

	private int LineTraceIndex;

	private int BoxTraceFrame;

	private int BoxTraceIndex;

	private int CapsuleTraceFrame;

	private int CapsuleTraceIndex;

	private int SphereTraceFrame;

	private int SphereTraceIndex;

	private static TraceElementCommon? _instance;

	public static TraceElementCommon Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TraceElementCommon();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool LineTrace(UTraceLineElement element, string profileKey)
	{
		return UKuroTraceLibrary.LineTrace(element, profileKey);
	}

	public bool BoxTrace(UTraceBoxElement element, string profileKey)
	{
		return UKuroTraceLibrary.BoxTrace(element, profileKey);
	}

	public bool CapsuleTrace(UTraceCapsuleElement element, string profileKey)
	{
		return UKuroTraceLibrary.CapsuleTrace(element, profileKey);
	}

	public bool SphereTrace(UTraceSphereElement element, string profileKey)
	{
		return UKuroTraceLibrary.SphereTrace(element, profileKey);
	}

	public bool ShapeTrace(UShapeComponent? inShapeComp, UTraceBaseElement element, string traceTagName, string profileKey)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicFName = FNameUtil.GetDynamicFName(traceTagName);
		FName value = dynamicFName.Value;
		return UKuroTraceLibrary.ShapeTrace(inShapeComp, element, ref value, profileKey);
	}

	public TraceHandle AsyncLineTrace(UTraceLineElement element, string profileKey, FAsyncTraceDelegate @delegate)
	{
		if (Time.Instance.Frame != LineTraceFrame)
		{
			LineTraceIndex = 0;
		}
		else
		{
			LineTraceIndex++;
		}
		LineTraceFrame = Time.Instance.Frame;
		TraceHandle result = new TraceHandle(LineTraceFrame, LineTraceIndex);
		UKuroTraceLibrary.AsyncLineTrace(element, profileKey, ref @delegate, (double)LineTraceFrame, (double)LineTraceIndex);
		return result;
	}

	public TraceHandle AsyncBoxTrace(UTraceBoxElement element, string profileKey, FAsyncTraceDelegate @delegate)
	{
		if (Time.Instance.Frame > BoxTraceFrame)
		{
			BoxTraceIndex = 0;
		}
		else
		{
			BoxTraceIndex++;
		}
		BoxTraceFrame = Time.Instance.Frame;
		TraceHandle result = new TraceHandle(BoxTraceFrame, BoxTraceIndex);
		UKuroTraceLibrary.AsyncBoxTrace(element, profileKey, ref @delegate, (double)BoxTraceFrame, (double)BoxTraceIndex);
		return result;
	}

	public TraceHandle AsyncCapsuleTrace(UTraceCapsuleElement element, string profileKey, FAsyncTraceDelegate @delegate)
	{
		if (Time.Instance.Frame > CapsuleTraceFrame)
		{
			CapsuleTraceIndex = 0;
		}
		else
		{
			CapsuleTraceIndex++;
		}
		CapsuleTraceFrame = Time.Instance.Frame;
		TraceHandle result = new TraceHandle(CapsuleTraceFrame, CapsuleTraceIndex);
		UKuroTraceLibrary.AsyncCapsuleTrace(element, profileKey, ref @delegate, (double)CapsuleTraceFrame, (double)CapsuleTraceIndex);
		return result;
	}

	public TraceHandle AsyncSphereTrace(UTraceSphereElement element, string profileKey, FAsyncTraceDelegate @delegate)
	{
		if (Time.Instance.Frame > SphereTraceFrame)
		{
			SphereTraceIndex = 0;
		}
		else
		{
			SphereTraceIndex++;
		}
		SphereTraceFrame = Time.Instance.Frame;
		TraceHandle result = new TraceHandle(SphereTraceFrame, SphereTraceIndex);
		UKuroTraceLibrary.AsyncSphereTrace(element, profileKey, ref @delegate, (double)SphereTraceFrame, (double)SphereTraceIndex);
		return result;
	}

	public void SetStartLocation(UTraceBaseElement element, IVector location)
	{
		element.SetStartLocation(((IVector2D)location).X, ((IVector2D)location).Y, location.Z);
	}

	public void SetEndLocation(UTraceBaseElement element, IVector location)
	{
		element.SetEndLocation(((IVector2D)location).X, ((IVector2D)location).Y, location.Z);
	}

	public void SetTraceColor(UTraceBaseElement element, FLinearColor color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		element.SetTraceColor(color.R, color.G, color.B, color.A);
	}

	public void SetTraceHitColor(UTraceBaseElement element, FLinearColor color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		element.SetTraceHitColor(color.R, color.G, color.B, color.A);
	}

	public void SetBoxHalfSize(UTraceBoxElement boxElement, IVector size)
	{
		boxElement.SetBoxHalfSize((float)((IVector2D)size).X, (float)((IVector2D)size).Y, (float)size.Z);
	}

	public void SetBoxOrientation(UTraceBoxElement boxElement, IRotator rotator)
	{
		boxElement.SetBoxOrientation(rotator.Pitch, rotator.Yaw, rotator.Roll);
	}

	public void SetCapsuleOrientation(UTraceCapsuleElement capsuleElement, IRotator rotator)
	{
		capsuleElement.SetCapsuleOrientation(rotator.Pitch, rotator.Yaw, rotator.Roll);
	}

	public void GetHitLocation(UKuroHitResult? hitResult, int index, IVector @out)
	{
		if (hitResult != null && hitResult.bBlockingHit)
		{
			((IVector2D)@out).X = hitResult.LocationX_Array.Get(index);
			((IVector2D)@out).Y = hitResult.LocationY_Array.Get(index);
			@out.Z = hitResult.LocationZ_Array.Get(index);
		}
	}

	public void GetImpactPoint(UKuroHitResult hitResult, int index, IVector @out)
	{
		if (hitResult.bBlockingHit)
		{
			((IVector2D)@out).X = hitResult.ImpactPointX_Array.Get(index);
			((IVector2D)@out).Y = hitResult.ImpactPointY_Array.Get(index);
			@out.Z = hitResult.ImpactPointZ_Array.Get(index);
		}
	}

	public void GetImpactNormal(UKuroHitResult? hitResult, int index, IVector @out)
	{
		if (hitResult != null && hitResult.bBlockingHit)
		{
			((IVector2D)@out).X = hitResult.ImpactNormalX_Array.Get(index);
			((IVector2D)@out).Y = hitResult.ImpactNormalY_Array.Get(index);
			@out.Z = hitResult.ImpactNormalZ_Array.Get(index);
		}
	}

	public bool IsHitOthers(UKuroHitResult hitResult, AActor fromActor, AActor toActor)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!hitResult.bBlockingHit)
		{
			return false;
		}
		int num = hitResult.Actors.Num();
		int num2 = 0;
		if (num2 < num)
		{
			AActor val = TWeakObjectPtr<AActor>.op_Implicit(hitResult.Actors.Get(num2));
			if (val == null)
			{
				return true;
			}
			while (val != null)
			{
				if (val != fromActor && val != toActor)
				{
					val = val.GetAttachParentActor();
				}
			}
			return true;
		}
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TraceElementCommon? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TraceElementCommon()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
