using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Effect.BluePrint.BP_FX_Common;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Common;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.SpecificScanEffect;

public class SpecificScanEffectData : IStaticVariableResetter
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TTimerAction _003C0_003E__CheckAndReleaseActor;
	}

	private const float SCAN_EFFECT_STOP_TIME = 1.6f;

	private const int TIMER_PERIOD = 5000;

	public int Id;

	public Nullable EffectActor;

	private readonly Nullable CurLoc;

	private float CurTime;

	private float CurRadius;

	private readonly ESpecificScanType ScanType = (ESpecificScanType)1;

	private readonly HashSet<AActor> ScannedActor = new HashSet<AActor>();

	private readonly HashSet<TsBaseCharacter> TsBaseCharSet = new HashSet<TsBaseCharacter>();

	private static UTraceSphereElement? _sphereTrace;

	private static bool _useTrace;

	private static TimerHandle? _timer;

	private static float? _maxScanDistanceInternal;

	private static float? _maxScanInteractionEffectDistanceInternal;

	public static float MaxScanDistance
	{
		get
		{
			if (!_maxScanDistanceInternal.HasValue)
			{
				_maxScanDistanceInternal = LevelGamePlayConfig.Instance.ScanMaxDistance;
				_maxScanDistanceInternal *= 100f;
			}
			return _maxScanDistanceInternal.Value;
		}
	}

	public static float MaxScanInteractionEffectDistance
	{
		get
		{
			if (!_maxScanInteractionEffectDistanceInternal.HasValue)
			{
				_maxScanInteractionEffectDistanceInternal = LevelGamePlayConfig.Instance.ScanShowInteractionEffectMaxDistance;
				_maxScanInteractionEffectDistanceInternal *= 100f;
			}
			return _maxScanInteractionEffectDistanceInternal.Value;
		}
	}

	public SpecificScanEffectData(int id, OneOf<BP_DistortionWave_C, BP_Fx_Scanning_2_7_C> actor, FVectorDouble loc, Nullable type = (Nullable)1)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		ESpecificScanType valueOrDefault = type.GetValueOrDefault();
		if (!type.HasValue)
		{
			valueOrDefault = (ESpecificScanType)1;
			type = valueOrDefault;
		}
		Id = id;
		EffectActor = actor;
		CurLoc = loc;
		CurTime = 0f;
		CurRadius = 0f;
		ScanType = type.Value;
	}

	static SpecificScanEffectData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_sphereTrace = null;
		_useTrace = false;
		_timer = null;
		_maxScanDistanceInternal = null;
		_maxScanInteractionEffectDistanceInternal = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_sphereTrace = null;
		_useTrace = false;
		_timer = null;
		_maxScanDistanceInternal = null;
		_maxScanInteractionEffectDistanceInternal = null;
	}

	public bool Update(float delta)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected I4, but got Unknown
		CurTime += delta * (float)TimeUtil.Instance.Millisecond;
		if (CurRadius >= GetScanMaxDistance())
		{
			return false;
		}
		double num = UKismetMathLibrary.D_FInterpTo(0.0, (double)GetScanMaxDistance(), CurTime, 0.625f);
		CurRadius = (float)num;
		if (_sphereTrace == null)
		{
			InitSphereTrace();
		}
		_sphereTrace.Radius = CurRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)_sphereTrace, (IVector)(object)CurLoc);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)_sphereTrace, (IVector)(object)CurLoc);
		bool flag = TraceElementCommon.Instance.SphereTrace(_sphereTrace, "ChargeSlashScanEffectData");
		_useTrace = true;
		AActor val = Global.BaseCharacter?.CharacterActorComponent?.Owner;
		if (flag)
		{
			TArray<TWeakObjectPtr<AActor>> actors = ((UTraceBaseElement)_sphereTrace).HitResult.Actors;
			for (int i = 0; i < actors.Num(); i++)
			{
				AActor val2 = actors.Get(i).Get();
				if (val2 == null || val2 == val || ScannedActor.Contains(val2))
				{
					continue;
				}
				if (LevelGamePlayController.Instance.HandleScanResponse(val2, (int)ScanType))
				{
					ScannedActor.Add(val2);
				}
				if (val2 is TsBaseCharacter { Camp: not ECamp.Player } tsBaseCharacter && TsBaseCharSet.Add(tsBaseCharacter))
				{
					BaseTagComponent component = EntitySystem.Instance.GetComponent<BaseTagComponent>(tsBaseCharacter.EntityId);
					if (component != null && ((EntityComponent)component).Valid)
					{
						component.AddTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.扫描感应中"]);
					}
				}
			}
		}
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
		_sphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)_sphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)_sphereTrace).bIsSingle = false;
		((UTraceBaseElement)_sphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)_sphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldDynamic);
		((UTraceBaseElement)_sphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
		((UTraceBaseElement)_sphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.KuroTrigger);
		((UTraceBaseElement)_sphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnPlayer);
		((UTraceBaseElement)_sphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
		if (_timer == null)
		{
			TimerSystemInstance instance = TimerSystem.Instance;
			TTimerAction val = _003C_003EO._003C0_003E__CheckAndReleaseActor;
			if (val == null)
			{
				TTimerAction val2 = CheckAndReleaseActor;
				_003C_003EO._003C0_003E__CheckAndReleaseActor = val2;
				val = val2;
			}
			_timer = instance.Forever(val, 5000f, 1f, (Stat)null, (string)null, true);
		}
	}

	private static void CheckAndReleaseActor(float delta)
	{
		if (_useTrace)
		{
			_useTrace = false;
			return;
		}
		if (_sphereTrace != null)
		{
			((UTraceBaseElement)_sphereTrace).Dispose();
			_sphereTrace = null;
		}
		TimerSystem.Instance.Remove(_timer);
		_timer = null;
	}

	public static float GetScanMaxDistance()
	{
		return Math.Max(MaxScanDistance, MaxScanInteractionEffectDistance);
	}
}
