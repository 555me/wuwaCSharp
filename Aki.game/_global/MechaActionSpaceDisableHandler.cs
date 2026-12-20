using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class MechaActionSpaceDisableHandler : DisableHandler<InputFunctionContext>, IStaticVariableResetter
{
	private const string PROFILE_KEY = "MechaActionSpaceDisableHandler_CheckMechaSpace";

	private static readonly string SizeConfigKey;

	private static readonly string OffsetConfigKey;

	private static UTraceBoxElement? TraceItem;

	private float TraceSizeX = 100f;

	private float TraceSizeY = 100f;

	private float TraceSizeZ = 200f;

	private Vector TempLocation = Vector.Create();

	private Vector TempOffset = Vector.Create();

	private Vector TempRotOffset = Vector.Create();

	[StaticVariableRuleIgnore]
	private static bool DebugMode;

	static MechaActionSpaceDisableHandler()
	{
		SizeConfigKey = "MechaSpaceCheckSize";
		OffsetConfigKey = "MechaSpaceCheckOffset";
		TraceItem = null;
		DebugMode = false;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TraceItem = null;
	}

	public static void ResetStaticDefaultValue()
	{
		TraceItem = null;
	}

	public static void SwitchDebugMode()
	{
		DebugMode = !DebugMode;
		UTraceBoxElement? traceItem = TraceItem;
		if (traceItem != null)
		{
			((UTraceBaseElement)traceItem).SetDrawDebugTrace((EDrawDebugTrace)(DebugMode ? 2 : 0));
		}
	}

	private void LazyInitTrace()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (TraceItem == null)
		{
			TraceItem = new UTraceBoxElement();
			((UTraceBaseElement)TraceItem).bIsSingle = true;
			((UTraceBaseElement)TraceItem).bIgnoreSelf = true;
			IReadOnlyList<float> readOnlyList = ConfigCommonParamById.GetFloatArrayConfig(SizeConfigKey) ?? Array.Empty<float>();
			TraceSizeX = ListExtensions.GetValueOrDefault<float>(readOnlyList, 0, TraceSizeX);
			TraceSizeY = ListExtensions.GetValueOrDefault<float>(readOnlyList, 1, TraceSizeY);
			TraceSizeZ = ListExtensions.GetValueOrDefault<float>(readOnlyList, 2, TraceSizeZ);
			IReadOnlyList<float> readOnlyList2 = ConfigCommonParamById.GetFloatArrayConfig(OffsetConfigKey) ?? Array.Empty<float>();
			TempOffset.X = ListExtensions.GetValueOrDefault<float>(readOnlyList2, 0, 0f);
			TempOffset.Y = ListExtensions.GetValueOrDefault<float>(readOnlyList2, 1, 0f);
			TempOffset.Z = ListExtensions.GetValueOrDefault<float>(readOnlyList2, 2, 0f);
			TraceItem.SetBoxHalfSize(TraceSizeX, TraceSizeY, TraceSizeZ);
			((UTraceBaseElement)TraceItem).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
			((UTraceBaseElement)TraceItem).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
			((UTraceBaseElement)TraceItem).DrawTime = 2f;
			((UTraceBaseElement)TraceItem).SetDrawDebugTrace((EDrawDebugTrace)(DebugMode ? 2 : 0));
		}
	}

	protected override bool ShouldStop(InputFunctionContext context)
	{
		if (MechaFunctionHelper.CurrentIsOnMecha())
		{
			return false;
		}
		if (context.SkillId != 800071 && context.SkillId != 800077 && context.SkillId != 800083)
		{
			return false;
		}
		BaseActorComponent component = context.Entity.GetComponent<BaseActorComponent>();
		if (component == null)
		{
			return false;
		}
		LazyInitTrace();
		if (TraceItem == null)
		{
			return false;
		}
		((UTraceBaseElement)TraceItem).WorldContextObject = (UObject)(object)component.Owner;
		TempLocation = component.ActorLocationProxy;
		component.ActorQuatProxy.RotateVector(TempOffset, TempRotOffset);
		TempLocation.X += TempRotOffset.X;
		TempLocation.Y += TempRotOffset.Y;
		TempLocation.Z = TempLocation.Z + (double)TraceSizeZ - (double)component.ScaledHalfHeight + TempRotOffset.Z;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)TraceItem, (IVector)(object)TempLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)TraceItem, (IVector)(object)TempLocation);
		TraceElementCommon.Instance.SetBoxOrientation(TraceItem, (IRotator)(object)component.ActorRotationProxy);
		bool flag = TraceElementCommon.Instance.BoxTrace(TraceItem, "MechaActionSpaceDisableHandler_CheckMechaSpace");
		UKuroHitResult hitResult = ((UTraceBaseElement)TraceItem).HitResult;
		if (!flag)
		{
			return hitResult.bBlockingHit;
		}
		return true;
	}
}
