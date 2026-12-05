using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Effect.BluePrint.BP_FX_Common;
using UnrealEngine;

public class ChargeSlashScanEffectData : IStaticVariableResetter
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TTimerAction _003C0_003E__CheckAndReleaseActor;
	}

	private const float SCAN_EFFECT_STOP_TIME = 1.6f;

	private const int TIMER_PERIOD = 5000;

	public int Id;

	public BP_DistortionWave_C? EffectActor;

	private readonly Nullable CurLoc;

	private float CurTime;

	private double CurRadius;

	private readonly HashSet<AActor> ScannedActor = new HashSet<AActor>();

	private readonly HashSet<TsBaseCharacter> TsBaseCharSet = new HashSet<TsBaseCharacter>();

	private static UTraceSphereElement? SphereTrace;

	private static bool UseTrace;

	private static TimerHandle? Timer;

	static ChargeSlashScanEffectData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public ChargeSlashScanEffectData(int id, BP_DistortionWave_C actor, FVectorDouble loc)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		EffectActor = actor;
		CurLoc = loc;
		CurTime = 0f;
		CurRadius = 0.0;
	}

	public bool Update(float delta)
	{
		return true;
	}

	private static void InitSphereTrace()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		SphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)SphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)SphereTrace).bIsSingle = false;
		((UTraceBaseElement)SphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)SphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldDynamic);
		((UTraceBaseElement)SphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
		((UTraceBaseElement)SphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.KuroTrigger);
		((UTraceBaseElement)SphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnPlayer);
		((UTraceBaseElement)SphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
		if (Timer == null)
		{
			TimerSystemInstance instance = TimerSystem.Instance;
			TTimerAction val = _003C_003EO._003C0_003E__CheckAndReleaseActor;
			if (val == null)
			{
				TTimerAction val2 = CheckAndReleaseActor;
				_003C_003EO._003C0_003E__CheckAndReleaseActor = val2;
				val = val2;
			}
			Timer = instance.Forever(val, 5000f, 1f, (Stat)null, (string)null, true);
		}
	}

	private static void CheckAndReleaseActor(float delta)
	{
		if (UseTrace)
		{
			UseTrace = false;
			return;
		}
		if (SphereTrace != null)
		{
			((UTraceBaseElement)SphereTrace).Dispose();
			SphereTrace = null;
		}
		TimerSystem.Instance.Remove(Timer);
		Timer = null;
	}

	public static void CreateStaticDefaultValue()
	{
		SphereTrace = null;
		UseTrace = false;
		Timer = null;
	}

	public static void ResetStaticDefaultValue()
	{
		SphereTrace = null;
		UseTrace = false;
		Timer = null;
	}
}
