using System;
using Aki.Protocol;
using Aki.Protocol.Ai;
using Aki.Protocol.CombatMessage;
using Google.Protobuf;

namespace CSharpScript.Game.Module.CombatMessage;

public static class CombatMessageExtension
{
	public static CombatExactNotifyDataPack? GetExactNotifyDataPack(this CombatNotifyData notifyData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected I4, but got Unknown
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected Obj, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected Obj, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected Obj, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected Obj, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected Obj, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected Obj, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected Obj, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected Obj, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected Obj, but got Unknown
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Expected Obj, but got Unknown
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected Obj, but got Unknown
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Expected Obj, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected Obj, but got Unknown
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Expected Obj, but got Unknown
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected Obj, but got Unknown
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected Obj, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected Obj, but got Unknown
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Expected Obj, but got Unknown
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Expected Obj, but got Unknown
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected Obj, but got Unknown
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Expected Obj, but got Unknown
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Expected Obj, but got Unknown
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Expected Obj, but got Unknown
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected Obj, but got Unknown
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Expected Obj, but got Unknown
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Expected Obj, but got Unknown
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Expected Obj, but got Unknown
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Expected Obj, but got Unknown
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Expected Obj, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Expected Obj, but got Unknown
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Expected Obj, but got Unknown
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Expected Obj, but got Unknown
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Expected Obj, but got Unknown
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Expected Obj, but got Unknown
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Expected Obj, but got Unknown
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Expected Obj, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Expected Obj, but got Unknown
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Expected Obj, but got Unknown
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Expected Obj, but got Unknown
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Expected Obj, but got Unknown
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Expected Obj, but got Unknown
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Expected Obj, but got Unknown
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Expected Obj, but got Unknown
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Expected Obj, but got Unknown
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Expected Obj, but got Unknown
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Expected Obj, but got Unknown
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Expected Obj, but got Unknown
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Expected Obj, but got Unknown
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Expected Obj, but got Unknown
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Expected Obj, but got Unknown
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Expected Obj, but got Unknown
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Expected Obj, but got Unknown
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Expected Obj, but got Unknown
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Expected Obj, but got Unknown
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Expected Obj, but got Unknown
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Expected Obj, but got Unknown
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Expected Obj, but got Unknown
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Expected Obj, but got Unknown
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Expected Obj, but got Unknown
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Expected Obj, but got Unknown
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Expected Obj, but got Unknown
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Expected Obj, but got Unknown
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Expected Obj, but got Unknown
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Expected Obj, but got Unknown
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Expected Obj, but got Unknown
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Expected Obj, but got Unknown
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Expected Obj, but got Unknown
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Expected Obj, but got Unknown
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Expected Obj, but got Unknown
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Expected Obj, but got Unknown
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Expected Obj, but got Unknown
		MessageOneofCase messageCase = notifyData.MessageCase;
		MessageOneofCase val = messageCase;
		MessageOneofCase val2 = val;
		return (int)val2 switch
		{
			0 => (CombatExactNotifyDataPack?)null, 
			2 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.CreateBulletNotify, messageCase), 
			3 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.DestroyBulletNotify, messageCase), 
			4 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.DamageExecuteNotify, messageCase), 
			5 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ApplyGameplayEffectNotify, messageCase), 
			6 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.RemoveGameplayEffectNotify, messageCase), 
			7 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.HitNotify, messageCase), 
			8 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.SkillNotify, messageCase), 
			9 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.UseSkillNotify, messageCase), 
			10 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.EndSkillNotify, messageCase), 
			11 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.EntityLoadCompleteNotify, messageCase), 
			12 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.PartUpdateNotify, messageCase), 
			14 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.PartComponentInitNotify, messageCase), 
			15 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.MaterialNotify, messageCase), 
			16 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.GameplayCueNotify, messageCase), 
			17 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.EntityIsVisibleNotify, messageCase), 
			18 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.SwitchCharacterStateNotify, messageCase), 
			19 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.PlayerRebackSceneNotify, messageCase), 
			20 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.LogicStateInitNotify, messageCase), 
			21 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.SwitchLogicStateNotify, messageCase), 
			22 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.AttributeChangedNotify, messageCase), 
			23 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.AnimationStateChangedNotify, messageCase), 
			24 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.AnimationStateInitNotify, messageCase), 
			25 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ModifyBulletParamsNotify, messageCase), 
			26 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.DrownNotify, messageCase), 
			27 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.OrderApplyBuffNotify, messageCase), 
			28 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.OrderRemoveBuffNotify, messageCase), 
			29 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ActivateBuffNotify, messageCase), 
			30 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.OrderRemoveBuffByTagsNotify, messageCase), 
			31 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.AiInformationNotify, messageCase), 
			32 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.BattleStateChangeNotify, messageCase), 
			33 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.AnimationGameplayTagNotify, messageCase), 
			34 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.BoneVisibleChangeNotify, messageCase), 
			35 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.AiBlackboardCdNotify, messageCase), 
			36 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.CaughtNotify, messageCase), 
			37 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.EntityStaticHookMoveNotify, messageCase), 
			38 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ChangeStateNotify, messageCase), 
			40 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ChangeStateConfirmNotify, messageCase), 
			41 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.BuffStackCountNotify, messageCase), 
			42 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.MontagePlayNotify, messageCase), 
			43 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ANStartNotify, messageCase), 
			44 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.FsmResetNotify, messageCase), 
			45 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.DamageRecordNotify, messageCase), 
			46 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.AiHateNotify, messageCase), 
			47 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.FsmBlackboardNotify, messageCase), 
			48 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.CharacterBattleStateChangeNotify, messageCase), 
			53 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ApplyBuffS2CRequestNotify, messageCase), 
			54 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.RemoveBuffS2CRequestNotify, messageCase), 
			57 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ActorVisibleNotify, messageCase), 
			58 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.RecoverPropChangedNotify, messageCase), 
			59 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.RemoveBuffByIdS2CRequestNotify, messageCase), 
			61 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ShieldUpdateNotify, messageCase), 
			62 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.PlayerBattleStateChangeNotify, messageCase), 
			63 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.FsmCustomBlackboardNotify, messageCase), 
			64 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.PassiveSkillAddNotify, messageCase), 
			65 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.PassiveSkillRemoveNotify, messageCase), 
			66 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ExecuteQteNotify, messageCase), 
			69 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ModifyEntityCampNotify, messageCase), 
			70 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.AddCombineEntitiesRelationNotify, messageCase), 
			71 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.RemoveCombineRelationNotify, messageCase), 
			72 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.TestDamageRecordNotify, messageCase), 
			73 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.BuffDurationNotify, messageCase), 
			74 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.EntityLivingStatusNotify, messageCase), 
			75 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.NewLinkNotify, messageCase), 
			76 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ApplyBuffFailedNotify, messageCase), 
			77 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.PackAnimChangedNotify, messageCase), 
			78 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.VisionTriggerNotify, messageCase), 
			79 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.RemoveBuffByServerIdS2CRequestNotify, messageCase), 
			80 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.TransformBuffStackNotify, messageCase), 
			81 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.MotorSummonAndRideNotify, messageCase), 
			82 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.BulletPatternNotify, messageCase), 
			83 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.FsmMontageDurationNotify, messageCase), 
			85 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.CombatValNotify, messageCase), 
			86 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.CombatValDecayBeginNotify, messageCase), 
			87 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.SquadPropChangedNotify, messageCase), 
			88 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.DamageShowNotify, messageCase), 
			100 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.CombatDataMaxNotify, messageCase), 
			_ => throw new NotImplementedException($"未处理的CombatNotify消息类型 MessageType :{messageCase}"), 
		};
	}

	public static CombatExactRequestDataPack? GetExactRequestDataPack(this CombatRequestData requestData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected I4, but got Unknown
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected Obj, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected Obj, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected Obj, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected Obj, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected Obj, but got Unknown
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected Obj, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected Obj, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected Obj, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected Obj, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected Obj, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected Obj, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected Obj, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Expected Obj, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected Obj, but got Unknown
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Expected Obj, but got Unknown
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected Obj, but got Unknown
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected Obj, but got Unknown
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Expected Obj, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected Obj, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Expected Obj, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Expected Obj, but got Unknown
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Expected Obj, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Expected Obj, but got Unknown
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Expected Obj, but got Unknown
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Expected Obj, but got Unknown
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Expected Obj, but got Unknown
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Expected Obj, but got Unknown
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Expected Obj, but got Unknown
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected Obj, but got Unknown
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Expected Obj, but got Unknown
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Expected Obj, but got Unknown
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Expected Obj, but got Unknown
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Expected Obj, but got Unknown
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Expected Obj, but got Unknown
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Expected Obj, but got Unknown
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Expected Obj, but got Unknown
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Expected Obj, but got Unknown
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Expected Obj, but got Unknown
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Expected Obj, but got Unknown
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Expected Obj, but got Unknown
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Expected Obj, but got Unknown
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Expected Obj, but got Unknown
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Expected Obj, but got Unknown
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Expected Obj, but got Unknown
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Expected Obj, but got Unknown
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Expected Obj, but got Unknown
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Expected Obj, but got Unknown
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Expected Obj, but got Unknown
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Expected Obj, but got Unknown
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Expected Obj, but got Unknown
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Expected Obj, but got Unknown
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Expected Obj, but got Unknown
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected Obj, but got Unknown
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Expected Obj, but got Unknown
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Expected Obj, but got Unknown
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Expected Obj, but got Unknown
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Expected Obj, but got Unknown
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Expected Obj, but got Unknown
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Expected Obj, but got Unknown
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Expected Obj, but got Unknown
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Expected Obj, but got Unknown
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Expected Obj, but got Unknown
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Expected Obj, but got Unknown
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Expected Obj, but got Unknown
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Expected Obj, but got Unknown
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Expected Obj, but got Unknown
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Expected Obj, but got Unknown
		MessageOneofCase messageCase = requestData.MessageCase;
		MessageOneofCase val = messageCase;
		MessageOneofCase val2 = val;
		return (int)val2 switch
		{
			0 => (CombatExactRequestDataPack?)null, 
			3 => new CombatExactRequestDataPack((IMessage)(object)requestData.CreateBulletRequest, messageCase), 
			4 => new CombatExactRequestDataPack((IMessage)(object)requestData.DestroyBulletRequest, messageCase), 
			5 => new CombatExactRequestDataPack((IMessage)(object)requestData.DamageExecuteRequest, messageCase), 
			6 => new CombatExactRequestDataPack((IMessage)(object)requestData.ApplyGameplayEffectRequest, messageCase), 
			7 => new CombatExactRequestDataPack((IMessage)(object)requestData.RemoveGameplayEffectRequest, messageCase), 
			8 => new CombatExactRequestDataPack((IMessage)(object)requestData.HitRequest, messageCase), 
			9 => new CombatExactRequestDataPack((IMessage)(object)requestData.HitEndRequest, messageCase), 
			10 => new CombatExactRequestDataPack((IMessage)(object)requestData.SkillRequest, messageCase), 
			11 => new CombatExactRequestDataPack((IMessage)(object)requestData.UseSkillRequest, messageCase), 
			12 => new CombatExactRequestDataPack((IMessage)(object)requestData.EndSkillRequest, messageCase), 
			13 => new CombatExactRequestDataPack((IMessage)(object)requestData.PartUpdateRequest, messageCase), 
			14 => new CombatExactRequestDataPack((IMessage)(object)requestData.MaterialRequest, messageCase), 
			15 => new CombatExactRequestDataPack((IMessage)(object)requestData.GameplayCueRequest, messageCase), 
			16 => new CombatExactRequestDataPack((IMessage)(object)requestData.EntityIsVisibleRequest, messageCase), 
			17 => new CombatExactRequestDataPack((IMessage)(object)requestData.SwitchCharacterStateRequest, messageCase), 
			18 => new CombatExactRequestDataPack((IMessage)(object)requestData.LogicStateInitRequest, messageCase), 
			19 => new CombatExactRequestDataPack((IMessage)(object)requestData.SwitchLogicStateRequest, messageCase), 
			20 => new CombatExactRequestDataPack((IMessage)(object)requestData.AnimationStateChangedRequest, messageCase), 
			21 => new CombatExactRequestDataPack((IMessage)(object)requestData.AnimationStateInitRequest, messageCase), 
			22 => new CombatExactRequestDataPack((IMessage)(object)requestData.ModifyBulletParamsRequest, messageCase), 
			23 => new CombatExactRequestDataPack((IMessage)(object)requestData.DrownRequest, messageCase), 
			24 => new CombatExactRequestDataPack((IMessage)(object)requestData.OrderApplyBuffRequest, messageCase), 
			25 => new CombatExactRequestDataPack((IMessage)(object)requestData.OrderRemoveBuffRequest, messageCase), 
			26 => new CombatExactRequestDataPack((IMessage)(object)requestData.ActivateBuffRequest, messageCase), 
			27 => new CombatExactRequestDataPack((IMessage)(object)requestData.OrderRemoveBuffByTagsRequest, messageCase), 
			28 => new CombatExactRequestDataPack((IMessage)(object)requestData.AiInformationRequest, messageCase), 
			29 => new CombatExactRequestDataPack((IMessage)(object)requestData.ToughCalcExtraRatioChangeRequest, messageCase), 
			30 => new CombatExactRequestDataPack((IMessage)(object)requestData.BattleStateChangeRequest, messageCase), 
			31 => new CombatExactRequestDataPack((IMessage)(object)requestData.AnimationGameplayTagRequest, messageCase), 
			32 => new CombatExactRequestDataPack((IMessage)(object)requestData.BoneVisibleChangeRequest, messageCase), 
			33 => new CombatExactRequestDataPack((IMessage)(object)requestData.AiBlackboardsRequest, messageCase), 
			34 => new CombatExactRequestDataPack((IMessage)(object)requestData.AiBlackboardCdRequest, messageCase), 
			35 => new CombatExactRequestDataPack((IMessage)(object)requestData.AiHateRequest, messageCase), 
			36 => new CombatExactRequestDataPack((IMessage)(object)requestData.MonsterBoomRequest, messageCase), 
			37 => new CombatExactRequestDataPack((IMessage)(object)requestData.CaughtRequest, messageCase), 
			38 => new CombatExactRequestDataPack((IMessage)(object)requestData.EntityStaticHookMoveRequest, messageCase), 
			39 => new CombatExactRequestDataPack((IMessage)(object)requestData.ChangeStateRequest, messageCase), 
			40 => new CombatExactRequestDataPack((IMessage)(object)requestData.ChangeStateConfirmRequest, messageCase), 
			41 => new CombatExactRequestDataPack((IMessage)(object)requestData.FsmConditionPassRequest, messageCase), 
			42 => new CombatExactRequestDataPack((IMessage)(object)requestData.BuffStackCountRequest, messageCase), 
			43 => new CombatExactRequestDataPack((IMessage)(object)requestData.ANStartRequest, messageCase), 
			44 => new CombatExactRequestDataPack((IMessage)(object)requestData.UseSkillFailRequest, messageCase), 
			45 => new CombatExactRequestDataPack((IMessage)(object)requestData.EnterViewDirectionRequest, messageCase), 
			46 => new CombatExactRequestDataPack((IMessage)(object)requestData.ExitViewDirectionRequest, messageCase), 
			47 => new CombatExactRequestDataPack((IMessage)(object)requestData.PassiveSkillAddRequest, messageCase), 
			49 => new CombatExactRequestDataPack((IMessage)(object)requestData.InterruptSkillInDelayRequest, messageCase), 
			50 => new CombatExactRequestDataPack((IMessage)(object)requestData.TriggerExitSkillRequest, messageCase), 
			55 => new CombatExactRequestDataPack((IMessage)(object)requestData.ActorVisibleRequest, messageCase), 
			56 => new CombatExactRequestDataPack((IMessage)(object)requestData.BuffEffectRequest, messageCase), 
			57 => new CombatExactRequestDataPack((IMessage)(object)requestData.FragileChangeRequest, messageCase), 
			58 => new CombatExactRequestDataPack((IMessage)(object)requestData.RTimeStopRequest, messageCase), 
			59 => new CombatExactRequestDataPack((IMessage)(object)requestData.DrownEndTeleportRequest, messageCase), 
			60 => new CombatExactRequestDataPack((IMessage)(object)requestData.MonsterDrownRequest, messageCase), 
			61 => new CombatExactRequestDataPack((IMessage)(object)requestData.PassiveSkillRemoveRequest, messageCase), 
			62 => new CombatExactRequestDataPack((IMessage)(object)requestData.RTimeStopInstRequest, messageCase), 
			63 => new CombatExactRequestDataPack((IMessage)(object)requestData.FsmStateBehaviorRequest, messageCase), 
			64 => new CombatExactRequestDataPack((IMessage)(object)requestData.FsmPlayMontageRequest, messageCase), 
			65 => new CombatExactRequestDataPack((IMessage)(object)requestData.RTimeStopAnimRequest, messageCase), 
			66 => new CombatExactRequestDataPack((IMessage)(object)requestData.SwitchRoleRequest, messageCase), 
			67 => new CombatExactRequestDataPack((IMessage)(object)requestData.GameplayTagRequest, messageCase), 
			68 => new CombatExactRequestDataPack((IMessage)(object)requestData.ExecuteQteRequest, messageCase), 
			69 => new CombatExactRequestDataPack((IMessage)(object)requestData.CombineEntitiesRequest, messageCase), 
			70 => new CombatExactRequestDataPack((IMessage)(object)requestData.DissolveCombineRelationRequest, messageCase), 
			71 => new CombatExactRequestDataPack((IMessage)(object)requestData.ClientCurrentRoleReportRequest, messageCase), 
			72 => new CombatExactRequestDataPack((IMessage)(object)requestData.GaSwitchCommonEnemyProCampRequest, messageCase), 
			73 => new CombatExactRequestDataPack((IMessage)(object)requestData.ChangeSummonEntityStateRequest, messageCase), 
			99 => new CombatExactRequestDataPack((IMessage)(object)requestData.CombatMaxCaseMessageRequest, messageCase), 
			_ => throw new NotImplementedException($"未处理的CombatRequest消息类型 MessageType :{messageCase}"), 
		};
	}

	public static CombatExactResponseDataPack? GetExactResponseDataPack(this CombatResponseData responseData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected I4, but got Unknown
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected Obj, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected Obj, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected Obj, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected Obj, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected Obj, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected Obj, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected Obj, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected Obj, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected Obj, but got Unknown
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Expected Obj, but got Unknown
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected Obj, but got Unknown
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Expected Obj, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected Obj, but got Unknown
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Expected Obj, but got Unknown
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected Obj, but got Unknown
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected Obj, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected Obj, but got Unknown
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Expected Obj, but got Unknown
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Expected Obj, but got Unknown
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected Obj, but got Unknown
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Expected Obj, but got Unknown
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Expected Obj, but got Unknown
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Expected Obj, but got Unknown
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected Obj, but got Unknown
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Expected Obj, but got Unknown
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Expected Obj, but got Unknown
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Expected Obj, but got Unknown
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Expected Obj, but got Unknown
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Expected Obj, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Expected Obj, but got Unknown
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Expected Obj, but got Unknown
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Expected Obj, but got Unknown
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Expected Obj, but got Unknown
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Expected Obj, but got Unknown
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Expected Obj, but got Unknown
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Expected Obj, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Expected Obj, but got Unknown
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Expected Obj, but got Unknown
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Expected Obj, but got Unknown
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Expected Obj, but got Unknown
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Expected Obj, but got Unknown
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Expected Obj, but got Unknown
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Expected Obj, but got Unknown
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Expected Obj, but got Unknown
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Expected Obj, but got Unknown
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Expected Obj, but got Unknown
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Expected Obj, but got Unknown
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Expected Obj, but got Unknown
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Expected Obj, but got Unknown
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Expected Obj, but got Unknown
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Expected Obj, but got Unknown
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Expected Obj, but got Unknown
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Expected Obj, but got Unknown
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Expected Obj, but got Unknown
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Expected Obj, but got Unknown
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Expected Obj, but got Unknown
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Expected Obj, but got Unknown
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Expected Obj, but got Unknown
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Expected Obj, but got Unknown
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Expected Obj, but got Unknown
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Expected Obj, but got Unknown
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Expected Obj, but got Unknown
		MessageOneofCase messageCase = responseData.MessageCase;
		MessageOneofCase val = messageCase;
		MessageOneofCase val2 = val;
		return (int)val2 switch
		{
			0 => (CombatExactResponseDataPack?)null, 
			3 => new CombatExactResponseDataPack((IMessage)(object)responseData.CreateBulletResponse, messageCase), 
			4 => new CombatExactResponseDataPack((IMessage)(object)responseData.DestroyBulletResponse, messageCase), 
			5 => new CombatExactResponseDataPack((IMessage)(object)responseData.DamageExecuteResponse, messageCase), 
			6 => new CombatExactResponseDataPack((IMessage)(object)responseData.ApplyGameplayEffectResponse, messageCase), 
			7 => new CombatExactResponseDataPack((IMessage)(object)responseData.RemoveGameplayEffectResponse, messageCase), 
			8 => new CombatExactResponseDataPack((IMessage)(object)responseData.HitResponse, messageCase), 
			9 => new CombatExactResponseDataPack((IMessage)(object)responseData.HitEndResponse, messageCase), 
			10 => new CombatExactResponseDataPack((IMessage)(object)responseData.SkillResponse, messageCase), 
			11 => new CombatExactResponseDataPack((IMessage)(object)responseData.UseSkillResponse, messageCase), 
			12 => new CombatExactResponseDataPack((IMessage)(object)responseData.EndSkillResponse, messageCase), 
			13 => new CombatExactResponseDataPack((IMessage)(object)responseData.PartUpdateResponse, messageCase), 
			14 => new CombatExactResponseDataPack((IMessage)(object)responseData.MaterialResponse, messageCase), 
			15 => new CombatExactResponseDataPack((IMessage)(object)responseData.GameplayCueResponse, messageCase), 
			16 => new CombatExactResponseDataPack((IMessage)(object)responseData.EntityIsVisibleResponse, messageCase), 
			17 => new CombatExactResponseDataPack((IMessage)(object)responseData.SwitchCharacterStateResponse, messageCase), 
			18 => new CombatExactResponseDataPack((IMessage)(object)responseData.LogicStateInitResponse, messageCase), 
			19 => new CombatExactResponseDataPack((IMessage)(object)responseData.SwitchLogicStateResponse, messageCase), 
			20 => new CombatExactResponseDataPack((IMessage)(object)responseData.AnimationStateChangedResponse, messageCase), 
			21 => new CombatExactResponseDataPack((IMessage)(object)responseData.AnimationStateInitResponse, messageCase), 
			22 => new CombatExactResponseDataPack((IMessage)(object)responseData.ModifyBulletParamsResponse, messageCase), 
			23 => new CombatExactResponseDataPack((IMessage)(object)responseData.DrownResponse, messageCase), 
			24 => new CombatExactResponseDataPack((IMessage)(object)responseData.OrderApplyBuffResponse, messageCase), 
			25 => new CombatExactResponseDataPack((IMessage)(object)responseData.OrderRemoveBuffResponse, messageCase), 
			26 => new CombatExactResponseDataPack((IMessage)(object)responseData.ActivateBuffResponse, messageCase), 
			27 => new CombatExactResponseDataPack((IMessage)(object)responseData.OrderRemoveBuffByTagsResponse, messageCase), 
			28 => new CombatExactResponseDataPack((IMessage)(object)responseData.AiInformationResponse, messageCase), 
			29 => new CombatExactResponseDataPack((IMessage)(object)responseData.ToughCalcExtraRatioChangeResponse, messageCase), 
			30 => new CombatExactResponseDataPack((IMessage)(object)responseData.BattleStateChangeResponse, messageCase), 
			31 => new CombatExactResponseDataPack((IMessage)(object)responseData.AnimationGameplayTagResponse, messageCase), 
			32 => new CombatExactResponseDataPack((IMessage)(object)responseData.BoneVisibleChangeResponse, messageCase), 
			33 => new CombatExactResponseDataPack((IMessage)(object)responseData.AiBlackboardsResponse, messageCase), 
			34 => new CombatExactResponseDataPack((IMessage)(object)responseData.AiBlackboardCdResponse, messageCase), 
			35 => new CombatExactResponseDataPack((IMessage)(object)responseData.AiHateResponse, messageCase), 
			36 => new CombatExactResponseDataPack((IMessage)(object)responseData.MonsterBoomResponse, messageCase), 
			37 => new CombatExactResponseDataPack((IMessage)(object)responseData.CaughtResponse, messageCase), 
			38 => new CombatExactResponseDataPack((IMessage)(object)responseData.EntityStaticHookMoveResponse, messageCase), 
			39 => new CombatExactResponseDataPack((IMessage)(object)responseData.ChangeStateResponse, messageCase), 
			40 => new CombatExactResponseDataPack((IMessage)(object)responseData.ChangeStateConfirmResponse, messageCase), 
			41 => new CombatExactResponseDataPack((IMessage)(object)responseData.FsmConditionPassResponse, messageCase), 
			42 => new CombatExactResponseDataPack((IMessage)(object)responseData.BuffStackCountResponse, messageCase), 
			43 => new CombatExactResponseDataPack((IMessage)(object)responseData.ANStartResponse, messageCase), 
			44 => new CombatExactResponseDataPack((IMessage)(object)responseData.UseSkillFailResponse, messageCase), 
			45 => new CombatExactResponseDataPack((IMessage)(object)responseData.EnterViewDirectionResponse, messageCase), 
			46 => new CombatExactResponseDataPack((IMessage)(object)responseData.ExitViewDirectionResponse, messageCase), 
			47 => new CombatExactResponseDataPack((IMessage)(object)responseData.PassiveSkillAddResponse, messageCase), 
			49 => new CombatExactResponseDataPack((IMessage)(object)responseData.InterruptSkillInDelayResponse, messageCase), 
			50 => new CombatExactResponseDataPack((IMessage)(object)responseData.TriggerExitSkillResponse, messageCase), 
			55 => new CombatExactResponseDataPack((IMessage)(object)responseData.ActorVisibleResponse, messageCase), 
			56 => new CombatExactResponseDataPack((IMessage)(object)responseData.BuffEffectResponse, messageCase), 
			57 => new CombatExactResponseDataPack((IMessage)(object)responseData.FragileChangeResponse, messageCase), 
			58 => new CombatExactResponseDataPack((IMessage)(object)responseData.RTimeStopResponse, messageCase), 
			59 => new CombatExactResponseDataPack((IMessage)(object)responseData.DrownEndTeleportResponse, messageCase), 
			60 => new CombatExactResponseDataPack((IMessage)(object)responseData.MonsterDrownResponse, messageCase), 
			61 => new CombatExactResponseDataPack((IMessage)(object)responseData.PassiveSkillRemoveResponse, messageCase), 
			62 => new CombatExactResponseDataPack((IMessage)(object)responseData.RTimeStopInstResponse, messageCase), 
			63 => new CombatExactResponseDataPack((IMessage)(object)responseData.FsmStateBehaviorResponse, messageCase), 
			64 => new CombatExactResponseDataPack((IMessage)(object)responseData.FsmPlayMontageResponse, messageCase), 
			65 => new CombatExactResponseDataPack((IMessage)(object)responseData.RTimeStopAnimResponse, messageCase), 
			66 => new CombatExactResponseDataPack((IMessage)(object)responseData.SwitchRoleResponse, messageCase), 
			67 => new CombatExactResponseDataPack((IMessage)(object)responseData.GameplayTagResponse, messageCase), 
			68 => new CombatExactResponseDataPack((IMessage)(object)responseData.ExecuteQteResponse, messageCase), 
			69 => new CombatExactResponseDataPack((IMessage)(object)responseData.CombineEntitiesResponse, messageCase), 
			70 => new CombatExactResponseDataPack((IMessage)(object)responseData.DissolveCombineRelationResponse, messageCase), 
			71 => new CombatExactResponseDataPack((IMessage)(object)responseData.ClientCurrentRoleReportResponse, messageCase), 
			72 => new CombatExactResponseDataPack((IMessage)(object)responseData.GaSwitchCommonEnemyProCampResponse, messageCase), 
			73 => new CombatExactResponseDataPack((IMessage)(object)responseData.ChangeSummonEntityStateResponse, messageCase), 
			100 => new CombatExactResponseDataPack((IMessage)(object)responseData.CombatDataMaxResponse, messageCase), 
			_ => throw new NotImplementedException($"未处理的CombatResponse消息类型 MessageType :{messageCase}"), 
		};
	}

	public static void SetPushDataMessage(CombatPushData pushData, ECombatPushDataMessage messageType, IMessage data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Invalid comparison between Unknown and I4
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Invalid comparison between Unknown and I4
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Invalid comparison between Unknown and I4
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Invalid comparison between Unknown and I4
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Invalid comparison between Unknown and I4
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Invalid comparison between Unknown and I4
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Invalid comparison between Unknown and I4
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Invalid comparison between Unknown and I4
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Invalid comparison between Unknown and I4
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Invalid comparison between Unknown and I4
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Invalid comparison between Unknown and I4
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Invalid comparison between Unknown and I4
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Invalid comparison between Unknown and I4
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Invalid comparison between Unknown and I4
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Invalid comparison between Unknown and I4
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Invalid comparison between Unknown and I4
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Invalid comparison between Unknown and I4
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Invalid comparison between Unknown and I4
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Invalid comparison between Unknown and I4
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Invalid comparison between Unknown and I4
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Invalid comparison between Unknown and I4
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Invalid comparison between Unknown and I4
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Invalid comparison between Unknown and I4
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Invalid comparison between Unknown and I4
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Invalid comparison between Unknown and I4
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Invalid comparison between Unknown and I4
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Invalid comparison between Unknown and I4
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Invalid comparison between Unknown and I4
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Invalid comparison between Unknown and I4
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Invalid comparison between Unknown and I4
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Invalid comparison between Unknown and I4
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Invalid comparison between Unknown and I4
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Invalid comparison between Unknown and I4
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Invalid comparison between Unknown and I4
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Invalid comparison between Unknown and I4
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Invalid comparison between Unknown and I4
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Invalid comparison between Unknown and I4
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Invalid comparison between Unknown and I4
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Invalid comparison between Unknown and I4
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Invalid comparison between Unknown and I4
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Invalid comparison between Unknown and I4
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Invalid comparison between Unknown and I4
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Invalid comparison between Unknown and I4
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Invalid comparison between Unknown and I4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Invalid comparison between Unknown and I4
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Invalid comparison between Unknown and I4
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Invalid comparison between Unknown and I4
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Invalid comparison between Unknown and I4
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Invalid comparison between Unknown and I4
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Invalid comparison between Unknown and I4
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Invalid comparison between Unknown and I4
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Invalid comparison between Unknown and I4
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Invalid comparison between Unknown and I4
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Invalid comparison between Unknown and I4
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Invalid comparison between Unknown and I4
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Invalid comparison between Unknown and I4
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Invalid comparison between Unknown and I4
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Invalid comparison between Unknown and I4
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Invalid comparison between Unknown and I4
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Invalid comparison between Unknown and I4
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Invalid comparison between Unknown and I4
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Invalid comparison between Unknown and I4
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Invalid comparison between Unknown and I4
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Invalid comparison between Unknown and I4
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Invalid comparison between Unknown and I4
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Invalid comparison between Unknown and I4
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Invalid comparison between Unknown and I4
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Invalid comparison between Unknown and I4
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Invalid comparison between Unknown and I4
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Invalid comparison between Unknown and I4
		//IL_09b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Invalid comparison between Unknown and I4
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Invalid comparison between Unknown and I4
		if ((int)messageType <= 21080)
		{
			if ((int)messageType <= 17009)
			{
				if ((int)messageType <= 16452)
				{
					if ((int)messageType <= 15924)
					{
						if ((int)messageType <= 15749)
						{
							if ((int)messageType == 15510)
							{
								pushData.AnimationGameplayTagPush = (AnimationGameplayTagPush)(object)((data is AnimationGameplayTagPush) ? data : null);
								return;
							}
							if ((int)messageType == 15749)
							{
								pushData.UseSkillFailPush = (UseSkillFailPush)(object)((data is UseSkillFailPush) ? data : null);
								return;
							}
						}
						else
						{
							if ((int)messageType == 15914)
							{
								pushData.BulletPatternPush = (BulletPatternPush)(object)((data is BulletPatternPush) ? data : null);
								return;
							}
							if ((int)messageType == 15924)
							{
								pushData.HitEndPush = (HitEndPush)(object)((data is HitEndPush) ? data : null);
								return;
							}
						}
					}
					else if ((int)messageType <= 16028)
					{
						if ((int)messageType == 15939)
						{
							pushData.RemoveBuffByIdS2CResponsePush = (RemoveBuffByIdS2cResponsePush)(object)((data is RemoveBuffByIdS2cResponsePush) ? data : null);
							return;
						}
						if ((int)messageType == 16028)
						{
							pushData.ActivateBuffPush = (ActivateBuffPush)(object)((data is ActivateBuffPush) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 16300)
						{
							pushData.RemoveBuffS2CResponsePush = (RemoveBuffS2cResponsePush)(object)((data is RemoveBuffS2cResponsePush) ? data : null);
							return;
						}
						if ((int)messageType == 16452)
						{
							pushData.RoleGoDownPush = (RoleGoDownPush)(object)((data is RoleGoDownPush) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 16848)
				{
					if ((int)messageType <= 16646)
					{
						if ((int)messageType == 16642)
						{
							pushData.LogicStateInitPush = (LogicStateInitPush)(object)((data is LogicStateInitPush) ? data : null);
							return;
						}
						if ((int)messageType == 16646)
						{
							pushData.ExitViewDirectionPush = (ExitViewDirectionPush)(object)((data is ExitViewDirectionPush) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 16697)
						{
							pushData.AiBlackboardsPush = (AiBlackboardsPush)(object)((data is AiBlackboardsPush) ? data : null);
							return;
						}
						if ((int)messageType == 16848)
						{
							pushData.MotorIsEnablePush = (MotorIsEnablePush)(object)((data is MotorIsEnablePush) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 16870)
				{
					if ((int)messageType == 16856)
					{
						pushData.ModifyBulletParamsPush = (ModifyBulletParamsPush)(object)((data is ModifyBulletParamsPush) ? data : null);
						return;
					}
					if ((int)messageType == 16870)
					{
						pushData.CaughtPush = (CaughtPush)(object)((data is CaughtPush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 16875)
					{
						pushData.ActorVisiblePush = (ActorVisiblePush)(object)((data is ActorVisiblePush) ? data : null);
						return;
					}
					if ((int)messageType == 16952)
					{
						pushData.ExecuteQtePush = (ExecuteQtePush)(object)((data is ExecuteQtePush) ? data : null);
						return;
					}
					if ((int)messageType == 17009)
					{
						pushData.SwitchCharacterStatePush = (SwitchCharacterStatePush)(object)((data is SwitchCharacterStatePush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 18641)
			{
				if ((int)messageType <= 17747)
				{
					if ((int)messageType <= 17435)
					{
						if ((int)messageType == 17078)
						{
							pushData.DodgeInfoPush = (DodgeInfoPush)(object)((data is DodgeInfoPush) ? data : null);
							return;
						}
						if ((int)messageType == 17435)
						{
							pushData.ApplyBuffS2CResponsePush = (ApplyBuffS2cResponsePush)(object)((data is ApplyBuffS2cResponsePush) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 17445)
						{
							pushData.ApplyGameplayEffectPush = (ApplyGameplayEffectPush)(object)((data is ApplyGameplayEffectPush) ? data : null);
							return;
						}
						if ((int)messageType == 17747)
						{
							pushData.BuffStackCountPush = (BuffStackCountPush)(object)((data is BuffStackCountPush) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 18461)
				{
					if ((int)messageType == 18120)
					{
						pushData.EndSkillPush = (EndSkillPush)(object)((data is EndSkillPush) ? data : null);
						return;
					}
					if ((int)messageType == 18461)
					{
						pushData.SwitchLogicStatePush = (SwitchLogicStatePush)(object)((data is SwitchLogicStatePush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 18599)
					{
						pushData.BuffEffectExecutePush = (BuffEffectExecutePush)(object)((data is BuffEffectExecutePush) ? data : null);
						return;
					}
					if ((int)messageType == 18641)
					{
						pushData.AiBlackboardCdPush = (AiBlackboardCdPush)(object)((data is AiBlackboardCdPush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 19776)
			{
				if ((int)messageType <= 19385)
				{
					if ((int)messageType == 18805)
					{
						pushData.MotorSummonAndRidePush = (MotorSummonAndRidePush)(object)((data is MotorSummonAndRidePush) ? data : null);
						return;
					}
					if ((int)messageType == 19385)
					{
						pushData.BattleStateChangePush = (BattleStateChangePush)(object)((data is BattleStateChangePush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 19744)
					{
						pushData.PassiveSkillAddPush = (PassiveSkillAddPush)(object)((data is PassiveSkillAddPush) ? data : null);
						return;
					}
					if ((int)messageType == 19776)
					{
						pushData.ANStartPush = (ANStartPush)(object)((data is ANStartPush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 20537)
			{
				if ((int)messageType == 19916)
				{
					pushData.EnterViewDirectionPush = (EnterViewDirectionPush)(object)((data is EnterViewDirectionPush) ? data : null);
					return;
				}
				if ((int)messageType == 20537)
				{
					pushData.EntityStaticHookMovePush = (EntityStaticHookMovePush)(object)((data is EntityStaticHookMovePush) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 20838)
				{
					pushData.BoneVisibleChangePush = (BoneVisibleChangePush)(object)((data is BoneVisibleChangePush) ? data : null);
					return;
				}
				if ((int)messageType == 20960)
				{
					pushData.RTimeStopInstPush = (RTimeStopInstPush)(object)((data is RTimeStopInstPush) ? data : null);
					return;
				}
				if ((int)messageType == 21080)
				{
					pushData.RTimeStopPush = (RTimeStopPush)(object)((data is RTimeStopPush) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 24982)
		{
			if ((int)messageType <= 22790)
			{
				if ((int)messageType <= 22125)
				{
					if ((int)messageType <= 21343)
					{
						if ((int)messageType == 21161)
						{
							pushData.BeforeHitPush = (BeforeHitPush)(object)((data is BeforeHitPush) ? data : null);
							return;
						}
						if ((int)messageType == 21343)
						{
							pushData.GameplayCuePush = (GameplayCuePush)(object)((data is GameplayCuePush) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 21698)
						{
							pushData.PassiveSkillRemovePush = (PassiveSkillRemovePush)(object)((data is PassiveSkillRemovePush) ? data : null);
							return;
						}
						if ((int)messageType == 22125)
						{
							pushData.AiInformationPush = (AiInformationPush)(object)((data is AiInformationPush) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 22375)
				{
					if ((int)messageType == 22251)
					{
						pushData.AnimationStateInitPush = (AnimationStateInitPush)(object)((data is AnimationStateInitPush) ? data : null);
						return;
					}
					if ((int)messageType == 22375)
					{
						pushData.QuickHackRamVerifyPush = (QuickHackRamVerifyPush)(object)((data is QuickHackRamVerifyPush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 22440)
					{
						pushData.AiHatePush = (AiHatePush)(object)((data is AiHatePush) ? data : null);
						return;
					}
					if ((int)messageType == 22790)
					{
						pushData.RoleTrialSceneRollbackPush = (RoleTrialSceneRollbackPush)(object)((data is RoleTrialSceneRollbackPush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 24591)
			{
				if ((int)messageType <= 24241)
				{
					if ((int)messageType == 23918)
					{
						pushData.DrownEndTeleportPush = (DrownEndTeleportPush)(object)((data is DrownEndTeleportPush) ? data : null);
						return;
					}
					if ((int)messageType == 24241)
					{
						pushData.ChangeStateConfirmPush = (ChangeStateConfirmPush)(object)((data is ChangeStateConfirmPush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 24334)
					{
						pushData.FsmConditionPassPush = (FsmConditionPassPush)(object)((data is FsmConditionPassPush) ? data : null);
						return;
					}
					if ((int)messageType == 24591)
					{
						pushData.PlayEntityMontagePush = (PlayEntityMontagePush)(object)((data is PlayEntityMontagePush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 24743)
			{
				if ((int)messageType == 24735)
				{
					pushData.ToughCalcExtraRatioChangePush = (ToughCalcExtraRatioChangePush)(object)((data is ToughCalcExtraRatioChangePush) ? data : null);
					return;
				}
				if ((int)messageType == 24743)
				{
					pushData.GameplayTagPush = (GameplayTagPush)(object)((data is GameplayTagPush) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 24805)
				{
					pushData.TriggerExitSkillPush = (TriggerExitSkillPush)(object)((data is TriggerExitSkillPush) ? data : null);
					return;
				}
				if ((int)messageType == 24970)
				{
					pushData.AnimationStateChangedPush = (AnimationStateChangedPush)(object)((data is AnimationStateChangedPush) ? data : null);
					return;
				}
				if ((int)messageType == 24982)
				{
					pushData.RefreshBuffDurationPush = (RefreshBuffDurationPush)(object)((data is RefreshBuffDurationPush) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 27552)
		{
			if ((int)messageType <= 25808)
			{
				if ((int)messageType <= 25432)
				{
					if ((int)messageType == 25242)
					{
						pushData.MonsterBoomPush = (MonsterBoomPush)(object)((data is MonsterBoomPush) ? data : null);
						return;
					}
					if ((int)messageType == 25432)
					{
						pushData.InterruptSkillInDelayPush = (InterruptSkillInDelayPush)(object)((data is InterruptSkillInDelayPush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 25777)
					{
						pushData.PartUpdatePush = (PartUpdatePush)(object)((data is PartUpdatePush) ? data : null);
						return;
					}
					if ((int)messageType == 25808)
					{
						pushData.QuickHackOpenPush = (QuickHackOpenPush)(object)((data is QuickHackOpenPush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 26858)
			{
				if ((int)messageType == 26677)
				{
					pushData.BuffEffectPush = (BuffEffectPush)(object)((data is BuffEffectPush) ? data : null);
					return;
				}
				if ((int)messageType == 26858)
				{
					pushData.MonsterDrownPush = (MonsterDrownPush)(object)((data is MonsterDrownPush) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 26882)
				{
					pushData.CreateBulletPush = (CreateBulletPush)(object)((data is CreateBulletPush) ? data : null);
					return;
				}
				if ((int)messageType == 27552)
				{
					pushData.MaterialPush = (MaterialPush)(object)((data is MaterialPush) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 28729)
		{
			if ((int)messageType <= 28450)
			{
				if ((int)messageType == 28446)
				{
					pushData.VisionTriggerPush = (VisionTriggerPush)(object)((data is VisionTriggerPush) ? data : null);
					return;
				}
				if ((int)messageType == 28450)
				{
					pushData.NewLinkBurstPush = (NewLinkBurstPush)(object)((data is NewLinkBurstPush) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 28662)
				{
					pushData.DestroyBulletPush = (DestroyBulletPush)(object)((data is DestroyBulletPush) ? data : null);
					return;
				}
				if ((int)messageType == 28729)
				{
					pushData.RTimeStopAnimPush = (RTimeStopAnimPush)(object)((data is RTimeStopAnimPush) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 29058)
		{
			if ((int)messageType == 28981)
			{
				pushData.FsmPlayMontagePush = (FsmPlayMontagePush)(object)((data is FsmPlayMontagePush) ? data : null);
				return;
			}
			if ((int)messageType == 29058)
			{
				pushData.DrownPush = (DrownPush)(object)((data is DrownPush) ? data : null);
				return;
			}
		}
		else
		{
			if ((int)messageType == 29093)
			{
				pushData.EntityIsVisiblePush = (EntityIsVisiblePush)(object)((data is EntityIsVisiblePush) ? data : null);
				return;
			}
			if ((int)messageType == 29219)
			{
				pushData.ClientCurrentRoleReportPush = (ClientCurrentRoleReportPush)(object)((data is ClientCurrentRoleReportPush) ? data : null);
				return;
			}
			if ((int)messageType == 29542)
			{
				pushData.RemoveGameplayEffectPush = (RemoveGameplayEffectPush)(object)((data is RemoveGameplayEffectPush) ? data : null);
				return;
			}
		}
		throw new NotImplementedException($"未处理的推送消息类型 MessageType :{messageType}");
	}

	public static void SetRequestDataMessage(CombatRequestData reqData, ECombatRequestDataMessage messageType, IMessage data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Invalid comparison between Unknown and I4
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Invalid comparison between Unknown and I4
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Invalid comparison between Unknown and I4
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Invalid comparison between Unknown and I4
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Invalid comparison between Unknown and I4
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Invalid comparison between Unknown and I4
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Invalid comparison between Unknown and I4
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Invalid comparison between Unknown and I4
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Invalid comparison between Unknown and I4
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Invalid comparison between Unknown and I4
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Invalid comparison between Unknown and I4
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Invalid comparison between Unknown and I4
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Invalid comparison between Unknown and I4
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Invalid comparison between Unknown and I4
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Invalid comparison between Unknown and I4
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Invalid comparison between Unknown and I4
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Invalid comparison between Unknown and I4
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Invalid comparison between Unknown and I4
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Invalid comparison between Unknown and I4
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Invalid comparison between Unknown and I4
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Invalid comparison between Unknown and I4
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Invalid comparison between Unknown and I4
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Invalid comparison between Unknown and I4
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Invalid comparison between Unknown and I4
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Invalid comparison between Unknown and I4
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Invalid comparison between Unknown and I4
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Invalid comparison between Unknown and I4
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Invalid comparison between Unknown and I4
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Invalid comparison between Unknown and I4
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Invalid comparison between Unknown and I4
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Invalid comparison between Unknown and I4
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Invalid comparison between Unknown and I4
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Invalid comparison between Unknown and I4
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Invalid comparison between Unknown and I4
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Invalid comparison between Unknown and I4
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Invalid comparison between Unknown and I4
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Invalid comparison between Unknown and I4
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Invalid comparison between Unknown and I4
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Invalid comparison between Unknown and I4
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Invalid comparison between Unknown and I4
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Invalid comparison between Unknown and I4
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Invalid comparison between Unknown and I4
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Invalid comparison between Unknown and I4
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Invalid comparison between Unknown and I4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Invalid comparison between Unknown and I4
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Invalid comparison between Unknown and I4
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Invalid comparison between Unknown and I4
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Invalid comparison between Unknown and I4
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Invalid comparison between Unknown and I4
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Invalid comparison between Unknown and I4
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Invalid comparison between Unknown and I4
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Invalid comparison between Unknown and I4
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Invalid comparison between Unknown and I4
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Invalid comparison between Unknown and I4
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Invalid comparison between Unknown and I4
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Invalid comparison between Unknown and I4
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Invalid comparison between Unknown and I4
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Invalid comparison between Unknown and I4
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Invalid comparison between Unknown and I4
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Invalid comparison between Unknown and I4
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Invalid comparison between Unknown and I4
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Invalid comparison between Unknown and I4
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Invalid comparison between Unknown and I4
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Invalid comparison between Unknown and I4
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Invalid comparison between Unknown and I4
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Invalid comparison between Unknown and I4
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Invalid comparison between Unknown and I4
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Invalid comparison between Unknown and I4
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Invalid comparison between Unknown and I4
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Invalid comparison between Unknown and I4
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Invalid comparison between Unknown and I4
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Invalid comparison between Unknown and I4
		if ((int)messageType <= 20977)
		{
			if ((int)messageType <= 17706)
			{
				if ((int)messageType <= 17062)
				{
					if ((int)messageType <= 15998)
					{
						if ((int)messageType <= 15861)
						{
							if ((int)messageType == 15625)
							{
								reqData.AiBlackboardCdRequest = (AiBlackboardCdRequest)(object)((data is AiBlackboardCdRequest) ? data : null);
								return;
							}
							if ((int)messageType == 15861)
							{
								reqData.UseSkillFailRequest = (UseSkillFailRequest)(object)((data is UseSkillFailRequest) ? data : null);
								return;
							}
						}
						else
						{
							if ((int)messageType == 15873)
							{
								reqData.UseSkillRequest = (UseSkillRequest)(object)((data is UseSkillRequest) ? data : null);
								return;
							}
							if ((int)messageType == 15998)
							{
								reqData.RemoveGameplayEffectRequest = (RemoveGameplayEffectRequest)(object)((data is RemoveGameplayEffectRequest) ? data : null);
								return;
							}
						}
					}
					else if ((int)messageType <= 16580)
					{
						if ((int)messageType == 16245)
						{
							reqData.ExitViewDirectionRequest = (ExitViewDirectionRequest)(object)((data is ExitViewDirectionRequest) ? data : null);
							return;
						}
						if ((int)messageType == 16580)
						{
							reqData.RTimeStopRequest = (RTimeStopRequest)(object)((data is RTimeStopRequest) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 17015)
						{
							reqData.AnimationStateChangedRequest = (AnimationStateChangedRequest)(object)((data is AnimationStateChangedRequest) ? data : null);
							return;
						}
						if ((int)messageType == 17062)
						{
							reqData.SwitchLogicStateRequest = (SwitchLogicStateRequest)(object)((data is SwitchLogicStateRequest) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 17489)
				{
					if ((int)messageType <= 17371)
					{
						if ((int)messageType == 17163)
						{
							reqData.MonsterBoomRequest = (MonsterBoomRequest)(object)((data is MonsterBoomRequest) ? data : null);
							return;
						}
						if ((int)messageType == 17371)
						{
							reqData.ChangeStateConfirmRequest = (ChangeStateConfirmRequest)(object)((data is ChangeStateConfirmRequest) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 17475)
						{
							reqData.PassiveSkillAddRequest = (PassiveSkillAddRequest)(object)((data is PassiveSkillAddRequest) ? data : null);
							return;
						}
						if ((int)messageType == 17489)
						{
							reqData.HitRequest = (HitRequest)(object)((data is HitRequest) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 17530)
				{
					if ((int)messageType == 17502)
					{
						reqData.GameplayTagRequest = (GameplayTagRequest)(object)((data is GameplayTagRequest) ? data : null);
						return;
					}
					if ((int)messageType == 17530)
					{
						reqData.MaterialRequest = (MaterialRequest)(object)((data is MaterialRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 17594)
					{
						reqData.ActorVisibleRequest = (ActorVisibleRequest)(object)((data is ActorVisibleRequest) ? data : null);
						return;
					}
					if ((int)messageType == 17706)
					{
						reqData.CaughtRequest = (CaughtRequest)(object)((data is CaughtRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 19037)
			{
				if ((int)messageType <= 18387)
				{
					if ((int)messageType <= 18246)
					{
						if ((int)messageType == 18157)
						{
							reqData.RTimeStopInstRequest = (RTimeStopInstRequest)(object)((data is RTimeStopInstRequest) ? data : null);
							return;
						}
						if ((int)messageType == 18246)
						{
							reqData.CreateBulletRequest = (CreateBulletRequest)(object)((data is CreateBulletRequest) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 18260)
						{
							reqData.LogicStateInitRequest = (LogicStateInitRequest)(object)((data is LogicStateInitRequest) ? data : null);
							return;
						}
						if ((int)messageType == 18387)
						{
							reqData.GaSwitchCommonEnemyProCampRequest = (GaSwitchCommonEnemyProCampRequest)(object)((data is GaSwitchCommonEnemyProCampRequest) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 18654)
				{
					if ((int)messageType == 18467)
					{
						reqData.BoneVisibleChangeRequest = (BoneVisibleChangeRequest)(object)((data is BoneVisibleChangeRequest) ? data : null);
						return;
					}
					if ((int)messageType == 18654)
					{
						reqData.DamageExecuteRequest = (DamageExecuteRequest)(object)((data is DamageExecuteRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 18681)
					{
						reqData.AiInformationRequest = (AiInformationRequest)(object)((data is AiInformationRequest) ? data : null);
						return;
					}
					if ((int)messageType == 19037)
					{
						reqData.ClientCurrentRoleReportRequest = (ClientCurrentRoleReportRequest)(object)((data is ClientCurrentRoleReportRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 20524)
			{
				if ((int)messageType <= 19982)
				{
					if ((int)messageType == 19130)
					{
						reqData.HitEndRequest = (HitEndRequest)(object)((data is HitEndRequest) ? data : null);
						return;
					}
					if ((int)messageType == 19982)
					{
						reqData.BattleStateChangeRequest = (BattleStateChangeRequest)(object)((data is BattleStateChangeRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 20210)
					{
						reqData.OrderRemoveBuffByTagsRequest = (OrderRemoveBuffByTagsRequest)(object)((data is OrderRemoveBuffByTagsRequest) ? data : null);
						return;
					}
					if ((int)messageType == 20524)
					{
						reqData.ChangeStateRequest = (ChangeStateRequest)(object)((data is ChangeStateRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 20753)
			{
				if ((int)messageType == 20585)
				{
					reqData.DissolveCombineRelationRequest = (DissolveCombineRelationRequest)(object)((data is DissolveCombineRelationRequest) ? data : null);
					return;
				}
				if ((int)messageType == 20753)
				{
					reqData.MonsterDrownRequest = (MonsterDrownRequest)(object)((data is MonsterDrownRequest) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 20782)
				{
					reqData.AnimationGameplayTagRequest = (AnimationGameplayTagRequest)(object)((data is AnimationGameplayTagRequest) ? data : null);
					return;
				}
				if ((int)messageType == 20852)
				{
					reqData.GameplayCueRequest = (GameplayCueRequest)(object)((data is GameplayCueRequest) ? data : null);
					return;
				}
				if ((int)messageType == 20977)
				{
					reqData.PassiveSkillRemoveRequest = (PassiveSkillRemoveRequest)(object)((data is PassiveSkillRemoveRequest) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 25509)
		{
			if ((int)messageType <= 23005)
			{
				if ((int)messageType <= 22158)
				{
					if ((int)messageType <= 21297)
					{
						if ((int)messageType == 21245)
						{
							reqData.DrownEndTeleportRequest = (DrownEndTeleportRequest)(object)((data is DrownEndTeleportRequest) ? data : null);
							return;
						}
						if ((int)messageType == 21297)
						{
							reqData.OrderApplyBuffRequest = (OrderApplyBuffRequest)(object)((data is OrderApplyBuffRequest) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 21831)
						{
							reqData.FsmConditionPassRequest = (FsmConditionPassRequest)(object)((data is FsmConditionPassRequest) ? data : null);
							return;
						}
						if ((int)messageType == 22158)
						{
							reqData.PartUpdateRequest = (PartUpdateRequest)(object)((data is PartUpdateRequest) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 22558)
				{
					if ((int)messageType == 22402)
					{
						reqData.BuffEffectRequest = (BuffEffectRequest)(object)((data is BuffEffectRequest) ? data : null);
						return;
					}
					if ((int)messageType == 22558)
					{
						reqData.AiBlackboardsRequest = (AiBlackboardsRequest)(object)((data is AiBlackboardsRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 22818)
					{
						reqData.FragileChangeRequest = (FragileChangeRequest)(object)((data is FragileChangeRequest) ? data : null);
						return;
					}
					if ((int)messageType == 23005)
					{
						reqData.FsmStateBehaviorRequest = (FsmStateBehaviorRequest)(object)((data is FsmStateBehaviorRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 24013)
			{
				if ((int)messageType <= 23569)
				{
					if ((int)messageType == 23172)
					{
						reqData.TriggerExitSkillRequest = (TriggerExitSkillRequest)(object)((data is TriggerExitSkillRequest) ? data : null);
						return;
					}
					if ((int)messageType == 23569)
					{
						reqData.ChangeSummonEntityStateRequest = (ChangeSummonEntityStateRequest)(object)((data is ChangeSummonEntityStateRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 23825)
					{
						reqData.EntityStaticHookMoveRequest = (EntityStaticHookMoveRequest)(object)((data is EntityStaticHookMoveRequest) ? data : null);
						return;
					}
					if ((int)messageType == 24013)
					{
						reqData.InterruptSkillInDelayRequest = (InterruptSkillInDelayRequest)(object)((data is InterruptSkillInDelayRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 25151)
			{
				if ((int)messageType == 24150)
				{
					reqData.BuffStackCountRequest = (BuffStackCountRequest)(object)((data is BuffStackCountRequest) ? data : null);
					return;
				}
				if ((int)messageType == 25151)
				{
					reqData.EnterViewDirectionRequest = (EnterViewDirectionRequest)(object)((data is EnterViewDirectionRequest) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 25206)
				{
					reqData.ExecuteQteRequest = (ExecuteQteRequest)(object)((data is ExecuteQteRequest) ? data : null);
					return;
				}
				if ((int)messageType == 25451)
				{
					reqData.ToughCalcExtraRatioChangeRequest = (ToughCalcExtraRatioChangeRequest)(object)((data is ToughCalcExtraRatioChangeRequest) ? data : null);
					return;
				}
				if ((int)messageType == 25509)
				{
					reqData.ANStartRequest = (ANStartRequest)(object)((data is ANStartRequest) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 27103)
		{
			if ((int)messageType <= 26500)
			{
				if ((int)messageType <= 25815)
				{
					if ((int)messageType == 25778)
					{
						reqData.DrownRequest = (DrownRequest)(object)((data is DrownRequest) ? data : null);
						return;
					}
					if ((int)messageType == 25815)
					{
						reqData.FsmPlayMontageRequest = (FsmPlayMontageRequest)(object)((data is FsmPlayMontageRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 26359)
					{
						reqData.SwitchCharacterStateRequest = (SwitchCharacterStateRequest)(object)((data is SwitchCharacterStateRequest) ? data : null);
						return;
					}
					if ((int)messageType == 26500)
					{
						reqData.EntityIsVisibleRequest = (EntityIsVisibleRequest)(object)((data is EntityIsVisibleRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 26903)
			{
				if ((int)messageType == 26657)
				{
					reqData.EndSkillRequest = (EndSkillRequest)(object)((data is EndSkillRequest) ? data : null);
					return;
				}
				if ((int)messageType == 26903)
				{
					reqData.OrderRemoveBuffRequest = (OrderRemoveBuffRequest)(object)((data is OrderRemoveBuffRequest) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 26992)
				{
					reqData.ApplyGameplayEffectRequest = (ApplyGameplayEffectRequest)(object)((data is ApplyGameplayEffectRequest) ? data : null);
					return;
				}
				if ((int)messageType == 27103)
				{
					reqData.DestroyBulletRequest = (DestroyBulletRequest)(object)((data is DestroyBulletRequest) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 28528)
		{
			if ((int)messageType <= 27457)
			{
				if ((int)messageType == 27416)
				{
					reqData.ActivateBuffRequest = (ActivateBuffRequest)(object)((data is ActivateBuffRequest) ? data : null);
					return;
				}
				if ((int)messageType == 27457)
				{
					reqData.SwitchRoleRequest = (SwitchRoleRequest)(object)((data is SwitchRoleRequest) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 27610)
				{
					reqData.AiHateRequest = (AiHateRequest)(object)((data is AiHateRequest) ? data : null);
					return;
				}
				if ((int)messageType == 28528)
				{
					reqData.CombatMaxCaseMessageRequest = (CombatMaxCaseMessageRequest)(object)((data is CombatMaxCaseMessageRequest) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 28732)
		{
			if ((int)messageType == 28674)
			{
				reqData.RTimeStopAnimRequest = (RTimeStopAnimRequest)(object)((data is RTimeStopAnimRequest) ? data : null);
				return;
			}
			if ((int)messageType == 28732)
			{
				reqData.SkillRequest = (SkillRequest)(object)((data is SkillRequest) ? data : null);
				return;
			}
		}
		else
		{
			if ((int)messageType == 28910)
			{
				reqData.CombineEntitiesRequest = (CombineEntitiesRequest)(object)((data is CombineEntitiesRequest) ? data : null);
				return;
			}
			if ((int)messageType == 29414)
			{
				reqData.ModifyBulletParamsRequest = (ModifyBulletParamsRequest)(object)((data is ModifyBulletParamsRequest) ? data : null);
				return;
			}
			if ((int)messageType == 29999)
			{
				reqData.AnimationStateInitRequest = (AnimationStateInitRequest)(object)((data is AnimationStateInitRequest) ? data : null);
				return;
			}
		}
		throw new NotImplementedException($"未处理的请求消息类型 MessageType :{messageType}");
	}
}
