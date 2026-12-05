using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.AnimNotifyInteraction.BP;
using UnrealEngine;

public class EffectTriggerMaterialParameterRegistry
{
	public const int MaxSlotIndex = 4;

	private static readonly IReadOnlyList<EffectTriggerActionParameterNames> ActionParameterNames;

	static EffectTriggerMaterialParameterRegistry()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_0785: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_080d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		ActionParameterNames = new EffectTriggerActionParameterNames[3]
		{
			new EffectTriggerActionParameterNames(new FName[5]
			{
				CreateName("GroundPoundTrig0"),
				CreateName("GroundPoundTrig1"),
				CreateName("GroundPoundTrig2"),
				CreateName("GroundPoundTrig3"),
				CreateName("GroundPoundTrig4")
			}, new FName[5]
			{
				CreateName("GroundPoundDurat0"),
				CreateName("GroundPoundDurat1"),
				CreateName("GroundPoundDurat2"),
				CreateName("GroundPoundDurat3"),
				CreateName("GroundPoundDurat4")
			}, new FName[5]
			{
				CreateName("GroundPoundAtkRad0"),
				CreateName("GroundPoundAtkRad1"),
				CreateName("GroundPoundAtkRad2"),
				CreateName("GroundPoundAtkRad3"),
				CreateName("GroundPoundAtkRad4")
			}, new FName[5]
			{
				CreateName("GroundPoundAtkMag0"),
				CreateName("GroundPoundAtkMag1"),
				CreateName("GroundPoundAtkMag2"),
				CreateName("GroundPoundAtkMag3"),
				CreateName("GroundPoundAtkMag4")
			}, new FName[5]
			{
				CreateName("GroundPoundActorLoc0"),
				CreateName("GroundPoundActorLoc1"),
				CreateName("GroundPoundActorLoc2"),
				CreateName("GroundPoundActorLoc3"),
				CreateName("GroundPoundActorLoc4")
			}, new FName[5]
			{
				CreateName("GroundPoundCurve0"),
				CreateName("GroundPoundCurve1"),
				CreateName("GroundPoundCurve2"),
				CreateName("GroundPoundCurve3"),
				CreateName("GroundPoundCurve4")
			}, new FName[5]
			{
				CreateName("GroundPoundElapsedTime0"),
				CreateName("GroundPoundElapsedTime1"),
				CreateName("GroundPoundElapsedTime2"),
				CreateName("GroundPoundElapsedTime3"),
				CreateName("GroundPoundElapsedTime4")
			}, new FName[5]
			{
				CreateName("GroundPoundTextureHeight0"),
				CreateName("GroundPoundTextureHeight1"),
				CreateName("GroundPoundTextureHeight2"),
				CreateName("GroundPoundTextureHeight3"),
				CreateName("GroundPoundTextureHeight4")
			}),
			new EffectTriggerActionParameterNames(new FName[5]
			{
				CreateName("ShockwaveTrig0"),
				CreateName("ShockwaveTrig1"),
				CreateName("ShockwaveTrig2"),
				CreateName("ShockwaveTrig3"),
				CreateName("ShockwaveTrig4")
			}, new FName[5]
			{
				CreateName("ShockwaveDurat0"),
				CreateName("ShockwaveDurat1"),
				CreateName("ShockwaveDurat2"),
				CreateName("ShockwaveDurat3"),
				CreateName("ShockwaveDurat4")
			}, new FName[5]
			{
				CreateName("ShockwaveAtkRad0"),
				CreateName("ShockwaveAtkRad1"),
				CreateName("ShockwaveAtkRad2"),
				CreateName("ShockwaveAtkRad3"),
				CreateName("ShockwaveAtkRad4")
			}, new FName[5]
			{
				CreateName("ShockwaveAtkMag0"),
				CreateName("ShockwaveAtkMag1"),
				CreateName("ShockwaveAtkMag2"),
				CreateName("ShockwaveAtkMag3"),
				CreateName("ShockwaveAtkMag4")
			}, new FName[5]
			{
				CreateName("ShockwaveActorLoc0"),
				CreateName("ShockwaveActorLoc1"),
				CreateName("ShockwaveActorLoc2"),
				CreateName("ShockwaveActorLoc3"),
				CreateName("ShockwaveActorLoc4")
			}, new FName[5]
			{
				CreateName("ShockwaveCurve0"),
				CreateName("ShockwaveCurve1"),
				CreateName("ShockwaveCurve2"),
				CreateName("ShockwaveCurve3"),
				CreateName("ShockwaveCurve4")
			}, new FName[5]
			{
				CreateName("ShockwaveElapsedTime0"),
				CreateName("ShockwaveElapsedTime1"),
				CreateName("ShockwaveElapsedTime2"),
				CreateName("ShockwaveElapsedTime3"),
				CreateName("ShockwaveElapsedTime4")
			}, new FName[5]
			{
				CreateName("ShockwaveTextureHeight0"),
				CreateName("ShockwaveTextureHeight1"),
				CreateName("ShockwaveTextureHeight2"),
				CreateName("ShockwaveTextureHeight3"),
				CreateName("ShockwaveTextureHeight4")
			}),
			new EffectTriggerActionParameterNames(new FName[5]
			{
				CreateName("DiagonalTrig0"),
				CreateName("DiagonalTrig1"),
				CreateName("DiagonalTrig2"),
				CreateName("DiagonalTrig3"),
				CreateName("DiagonalTrig4")
			}, new FName[5]
			{
				CreateName("DiagonalDurat0"),
				CreateName("DiagonalDurat1"),
				CreateName("DiagonalDurat2"),
				CreateName("DiagonalDurat3"),
				CreateName("DiagonalDurat4")
			}, new FName[5]
			{
				CreateName("DiagonalAtkRad0"),
				CreateName("DiagonalAtkRad1"),
				CreateName("DiagonalAtkRad2"),
				CreateName("DiagonalAtkRad3"),
				CreateName("DiagonalAtkRad4")
			}, new FName[5]
			{
				CreateName("DiagonalAtkMag0"),
				CreateName("DiagonalAtkMag1"),
				CreateName("DiagonalAtkMag2"),
				CreateName("DiagonalAtkMag3"),
				CreateName("DiagonalAtkMag4")
			}, new FName[5]
			{
				CreateName("DiagonalActorLoc0"),
				CreateName("DiagonalActorLoc1"),
				CreateName("DiagonalActorLoc2"),
				CreateName("DiagonalActorLoc3"),
				CreateName("DiagonalActorLoc4")
			}, new FName[5]
			{
				CreateName("DiagonalCurve0"),
				CreateName("DiagonalCurve1"),
				CreateName("DiagonalCurve2"),
				CreateName("DiagonalCurve3"),
				CreateName("DiagonalCurve4")
			}, new FName[5]
			{
				CreateName("DiagonalElapsedTime0"),
				CreateName("DiagonalElapsedTime1"),
				CreateName("DiagonalElapsedTime2"),
				CreateName("DiagonalElapsedTime3"),
				CreateName("DiagonalElapsedTime4")
			}, new FName[5]
			{
				CreateName("DiagonalTextureHeight0"),
				CreateName("DiagonalTextureHeight1"),
				CreateName("DiagonalTextureHeight2"),
				CreateName("DiagonalTextureHeight3"),
				CreateName("DiagonalTextureHeight4")
			})
		};
	}

	private static FName CreateName(string name)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return FNameUtil.GetDynamicFName(name).Value;
	}

	private static int? ResolveSlot(int index)
	{
		if (index < 0 || index > 4)
		{
			Log.Instance.Warn((ELogModule)77, (ELogAuthor)104, $"EffectTriggerMaterialParameterRegistry ResolveSlot index无效 index={index}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return index;
	}

	private static bool IsValidAction(EEffectAction action)
	{
		if ((int)action >= 0)
		{
			return (int)action < 3;
		}
		return false;
	}

	private static EffectTriggerActionParameterNames? GetActionParameterNames(EEffectAction action)
	{
		if (!IsValidAction(action))
		{
			return null;
		}
		return ActionParameterNames[(int)action];
	}

	public static bool IsValidActionAndIndex(EEffectAction action, int index)
	{
		if (IsValidAction(action))
		{
			return ResolveSlot(index).HasValue;
		}
		return false;
	}

	public static FName GetTriggerParameterName(EEffectAction action, int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int? num = ResolveSlot(index);
		if (num.HasValue)
		{
			return GetActionParameterNames(action)?.Trigger[num.Value] ?? FNameUtil.EMPTY;
		}
		return FNameUtil.EMPTY;
	}

	public static FName GetDurationParameterName(EEffectAction action, int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int? num = ResolveSlot(index);
		if (num.HasValue)
		{
			return GetActionParameterNames(action)?.Duration[num.Value] ?? FNameUtil.EMPTY;
		}
		return FNameUtil.EMPTY;
	}

	public static FName GetAttackRadiusParameterName(EEffectAction action, int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int? num = ResolveSlot(index);
		if (num.HasValue)
		{
			return GetActionParameterNames(action)?.AttackRadius[num.Value] ?? FNameUtil.EMPTY;
		}
		return FNameUtil.EMPTY;
	}

	public static FName GetAttackMagnitudeParameterName(EEffectAction action, int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int? num = ResolveSlot(index);
		if (num.HasValue)
		{
			return GetActionParameterNames(action)?.AttackMagnitude[num.Value] ?? FNameUtil.EMPTY;
		}
		return FNameUtil.EMPTY;
	}

	public static FName GetActorLocationParameterName(EEffectAction action, int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int? num = ResolveSlot(index);
		if (num.HasValue)
		{
			return GetActionParameterNames(action)?.ActorLocation[num.Value] ?? FNameUtil.EMPTY;
		}
		return FNameUtil.EMPTY;
	}

	public static FName GetCurveFloatParameterName(EEffectAction action, int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int? num = ResolveSlot(index);
		if (num.HasValue)
		{
			return GetActionParameterNames(action)?.CurveFloat[num.Value] ?? FNameUtil.EMPTY;
		}
		return FNameUtil.EMPTY;
	}

	public static FName GetElapsedTimeParameterName(EEffectAction action, int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int? num = ResolveSlot(index);
		if (num.HasValue)
		{
			return GetActionParameterNames(action)?.ElapsedTime[num.Value] ?? FNameUtil.EMPTY;
		}
		return FNameUtil.EMPTY;
	}

	public static FName GetTextureHeightParameterName(EEffectAction action, int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int? num = ResolveSlot(index);
		if (num.HasValue)
		{
			return GetActionParameterNames(action)?.TextureHeight[num.Value] ?? FNameUtil.EMPTY;
		}
		return FNameUtil.EMPTY;
	}
}
