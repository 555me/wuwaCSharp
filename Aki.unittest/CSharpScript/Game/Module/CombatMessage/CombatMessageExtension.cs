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
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Expected Obj, but got Unknown
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Expected Obj, but got Unknown
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Expected Obj, but got Unknown
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Expected Obj, but got Unknown
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Expected Obj, but got Unknown
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Expected Obj, but got Unknown
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0723: Expected Obj, but got Unknown
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Expected Obj, but got Unknown
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Expected Obj, but got Unknown
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Expected Obj, but got Unknown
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
			89 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.BuffRecordDamageInfoUpdateNotify, messageCase), 
			90 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.BuffRecordTotalInfoNotify, messageCase), 
			91 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.AiTakeControlNotify, messageCase), 
			92 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.ActivateLimitResourceNotify, messageCase), 
			93 => new CombatExactNotifyDataPack((IMessage)(object)notifyData.BattleNetEventNotify, messageCase), 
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
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Expected Obj, but got Unknown
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Expected Obj, but got Unknown
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Expected Obj, but got Unknown
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Expected Obj, but got Unknown
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Expected Obj, but got Unknown
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Expected Obj, but got Unknown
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
			74 => new CombatExactRequestDataPack((IMessage)(object)requestData.RoleTrialSceneRollbackRequest, messageCase), 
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
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Expected Obj, but got Unknown
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Expected Obj, but got Unknown
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Expected Obj, but got Unknown
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Expected Obj, but got Unknown
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Expected Obj, but got Unknown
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
			74 => new CombatExactResponseDataPack((IMessage)(object)responseData.RoleTrialSceneRollbackResponse, messageCase), 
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
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Invalid comparison between Unknown and I4
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Invalid comparison between Unknown and I4
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Invalid comparison between Unknown and I4
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Invalid comparison between Unknown and I4
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Invalid comparison between Unknown and I4
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Invalid comparison between Unknown and I4
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Invalid comparison between Unknown and I4
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Invalid comparison between Unknown and I4
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Invalid comparison between Unknown and I4
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Invalid comparison between Unknown and I4
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Invalid comparison between Unknown and I4
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Invalid comparison between Unknown and I4
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Invalid comparison between Unknown and I4
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Invalid comparison between Unknown and I4
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Invalid comparison between Unknown and I4
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Invalid comparison between Unknown and I4
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Invalid comparison between Unknown and I4
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Invalid comparison between Unknown and I4
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Invalid comparison between Unknown and I4
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Invalid comparison between Unknown and I4
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Invalid comparison between Unknown and I4
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Invalid comparison between Unknown and I4
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Invalid comparison between Unknown and I4
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Invalid comparison between Unknown and I4
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Invalid comparison between Unknown and I4
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Invalid comparison between Unknown and I4
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Invalid comparison between Unknown and I4
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Invalid comparison between Unknown and I4
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Invalid comparison between Unknown and I4
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Invalid comparison between Unknown and I4
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Invalid comparison between Unknown and I4
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Invalid comparison between Unknown and I4
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Invalid comparison between Unknown and I4
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Invalid comparison between Unknown and I4
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Invalid comparison between Unknown and I4
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Invalid comparison between Unknown and I4
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Invalid comparison between Unknown and I4
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Invalid comparison between Unknown and I4
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Invalid comparison between Unknown and I4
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
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Invalid comparison between Unknown and I4
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Invalid comparison between Unknown and I4
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Invalid comparison between Unknown and I4
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Invalid comparison between Unknown and I4
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Invalid comparison between Unknown and I4
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Invalid comparison between Unknown and I4
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Invalid comparison between Unknown and I4
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Invalid comparison between Unknown and I4
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Invalid comparison between Unknown and I4
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Invalid comparison between Unknown and I4
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Invalid comparison between Unknown and I4
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Invalid comparison between Unknown and I4
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Invalid comparison between Unknown and I4
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Invalid comparison between Unknown and I4
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Invalid comparison between Unknown and I4
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Invalid comparison between Unknown and I4
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Invalid comparison between Unknown and I4
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Invalid comparison between Unknown and I4
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Invalid comparison between Unknown and I4
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Invalid comparison between Unknown and I4
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Invalid comparison between Unknown and I4
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Invalid comparison between Unknown and I4
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Invalid comparison between Unknown and I4
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Invalid comparison between Unknown and I4
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Invalid comparison between Unknown and I4
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Invalid comparison between Unknown and I4
		//IL_0a31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Invalid comparison between Unknown and I4
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Invalid comparison between Unknown and I4
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Invalid comparison between Unknown and I4
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Invalid comparison between Unknown and I4
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Invalid comparison between Unknown and I4
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Invalid comparison between Unknown and I4
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Invalid comparison between Unknown and I4
		if ((int)messageType <= 21763)
		{
			if ((int)messageType <= 17566)
			{
				if ((int)messageType <= 16614)
				{
					if ((int)messageType <= 15533)
					{
						if ((int)messageType <= 15171)
						{
							if ((int)messageType == 15063)
							{
								pushData.AnimationGameplayTagPush = (AnimationGameplayTagPush)(object)((data is AnimationGameplayTagPush) ? data : null);
								return;
							}
							if ((int)messageType == 15171)
							{
								pushData.VisionTriggerPush = (VisionTriggerPush)(object)((data is VisionTriggerPush) ? data : null);
								return;
							}
						}
						else
						{
							if ((int)messageType == 15491)
							{
								pushData.ClientCurrentRoleReportPush = (ClientCurrentRoleReportPush)(object)((data is ClientCurrentRoleReportPush) ? data : null);
								return;
							}
							if ((int)messageType == 15533)
							{
								pushData.ActorVisiblePush = (ActorVisiblePush)(object)((data is ActorVisiblePush) ? data : null);
								return;
							}
						}
					}
					else if ((int)messageType <= 16264)
					{
						if ((int)messageType == 16183)
						{
							pushData.RTimeStopInstPush = (RTimeStopInstPush)(object)((data is RTimeStopInstPush) ? data : null);
							return;
						}
						if ((int)messageType == 16264)
						{
							pushData.SwitchMechaModePush = (SwitchMechaModePush)(object)((data is SwitchMechaModePush) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 16410)
						{
							pushData.BeforeHitPush = (BeforeHitPush)(object)((data is BeforeHitPush) ? data : null);
							return;
						}
						if ((int)messageType == 16590)
						{
							pushData.ExitViewDirectionPush = (ExitViewDirectionPush)(object)((data is ExitViewDirectionPush) ? data : null);
							return;
						}
						if ((int)messageType == 16614)
						{
							pushData.MotorIsEnablePush = (MotorIsEnablePush)(object)((data is MotorIsEnablePush) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 16960)
				{
					if ((int)messageType <= 16912)
					{
						if ((int)messageType == 16829)
						{
							pushData.CaughtPush = (CaughtPush)(object)((data is CaughtPush) ? data : null);
							return;
						}
						if ((int)messageType == 16912)
						{
							pushData.RemoveBuffS2CResponsePush = (RemoveBuffS2cResponsePush)(object)((data is RemoveBuffS2cResponsePush) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 16935)
						{
							pushData.PlayEntityMontagePush = (PlayEntityMontagePush)(object)((data is PlayEntityMontagePush) ? data : null);
							return;
						}
						if ((int)messageType == 16960)
						{
							pushData.ModifyBulletParamsPush = (ModifyBulletParamsPush)(object)((data is ModifyBulletParamsPush) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 17131)
				{
					if ((int)messageType == 17003)
					{
						pushData.AiTakeControlPush = (AiTakeControlPush)(object)((data is AiTakeControlPush) ? data : null);
						return;
					}
					if ((int)messageType == 17131)
					{
						pushData.FsmConditionPassPush = (FsmConditionPassPush)(object)((data is FsmConditionPassPush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 17201)
					{
						pushData.PassiveSkillAddPush = (PassiveSkillAddPush)(object)((data is PassiveSkillAddPush) ? data : null);
						return;
					}
					if ((int)messageType == 17489)
					{
						pushData.BuffEffectPush = (BuffEffectPush)(object)((data is BuffEffectPush) ? data : null);
						return;
					}
					if ((int)messageType == 17566)
					{
						pushData.ApplyBuffS2CResponsePush = (ApplyBuffS2cResponsePush)(object)((data is ApplyBuffS2cResponsePush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 19778)
			{
				if ((int)messageType <= 18393)
				{
					if ((int)messageType <= 17980)
					{
						if ((int)messageType == 17832)
						{
							pushData.DestroyBulletPush = (DestroyBulletPush)(object)((data is DestroyBulletPush) ? data : null);
							return;
						}
						if ((int)messageType == 17980)
						{
							pushData.SwitchCharacterStatePush = (SwitchCharacterStatePush)(object)((data is SwitchCharacterStatePush) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 18207)
						{
							pushData.AiBlackboardCdPush = (AiBlackboardCdPush)(object)((data is AiBlackboardCdPush) ? data : null);
							return;
						}
						if ((int)messageType == 18393)
						{
							pushData.AnimationStateInitPush = (AnimationStateInitPush)(object)((data is AnimationStateInitPush) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 18601)
				{
					if ((int)messageType == 18516)
					{
						pushData.RoleGoDownPush = (RoleGoDownPush)(object)((data is RoleGoDownPush) ? data : null);
						return;
					}
					if ((int)messageType == 18601)
					{
						pushData.DrownPush = (DrownPush)(object)((data is DrownPush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 18852)
					{
						pushData.MonsterDrownPush = (MonsterDrownPush)(object)((data is MonsterDrownPush) ? data : null);
						return;
					}
					if ((int)messageType == 19365)
					{
						pushData.ActivateLimitResourcePush = (ActivateLimitResourcePush)(object)((data is ActivateLimitResourcePush) ? data : null);
						return;
					}
					if ((int)messageType == 19778)
					{
						pushData.AiHatePush = (AiHatePush)(object)((data is AiHatePush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 20960)
			{
				if ((int)messageType <= 20279)
				{
					if ((int)messageType == 20011)
					{
						pushData.EntityIsVisiblePush = (EntityIsVisiblePush)(object)((data is EntityIsVisiblePush) ? data : null);
						return;
					}
					if ((int)messageType == 20279)
					{
						pushData.ToughCalcExtraRatioChangePush = (ToughCalcExtraRatioChangePush)(object)((data is ToughCalcExtraRatioChangePush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 20745)
					{
						pushData.QuickHackOpenPush = (QuickHackOpenPush)(object)((data is QuickHackOpenPush) ? data : null);
						return;
					}
					if ((int)messageType == 20960)
					{
						pushData.RemoveGameplayEffectPush = (RemoveGameplayEffectPush)(object)((data is RemoveGameplayEffectPush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 21370)
			{
				if ((int)messageType == 21165)
				{
					pushData.EnterViewDirectionPush = (EnterViewDirectionPush)(object)((data is EnterViewDirectionPush) ? data : null);
					return;
				}
				if ((int)messageType == 21370)
				{
					pushData.MaterialPush = (MaterialPush)(object)((data is MaterialPush) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 21566)
				{
					pushData.BoneVisibleChangePush = (BoneVisibleChangePush)(object)((data is BoneVisibleChangePush) ? data : null);
					return;
				}
				if ((int)messageType == 21592)
				{
					pushData.FsmPlayMontagePush = (FsmPlayMontagePush)(object)((data is FsmPlayMontagePush) ? data : null);
					return;
				}
				if ((int)messageType == 21763)
				{
					pushData.RoleTrialSceneRollbackPush = (RoleTrialSceneRollbackPush)(object)((data is RoleTrialSceneRollbackPush) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 26341)
		{
			if ((int)messageType <= 23825)
			{
				if ((int)messageType <= 22119)
				{
					if ((int)messageType <= 21836)
					{
						if ((int)messageType == 21794)
						{
							pushData.LogicStateInitPush = (LogicStateInitPush)(object)((data is LogicStateInitPush) ? data : null);
							return;
						}
						if ((int)messageType == 21836)
						{
							pushData.MonsterBoomPush = (MonsterBoomPush)(object)((data is MonsterBoomPush) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 22007)
						{
							pushData.GameplayTagPush = (GameplayTagPush)(object)((data is GameplayTagPush) ? data : null);
							return;
						}
						if ((int)messageType == 22119)
						{
							pushData.MotorSummonAndRidePush = (MotorSummonAndRidePush)(object)((data is MotorSummonAndRidePush) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 22857)
				{
					if ((int)messageType == 22719)
					{
						pushData.EndSkillPush = (EndSkillPush)(object)((data is EndSkillPush) ? data : null);
						return;
					}
					if ((int)messageType == 22857)
					{
						pushData.BuffEffectExecutePush = (BuffEffectExecutePush)(object)((data is BuffEffectExecutePush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 23122)
					{
						pushData.ExecuteQtePush = (ExecuteQtePush)(object)((data is ExecuteQtePush) ? data : null);
						return;
					}
					if ((int)messageType == 23793)
					{
						pushData.CreateBulletPush = (CreateBulletPush)(object)((data is CreateBulletPush) ? data : null);
						return;
					}
					if ((int)messageType == 23825)
					{
						pushData.HitEndPush = (HitEndPush)(object)((data is HitEndPush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 24352)
			{
				if ((int)messageType <= 24034)
				{
					if ((int)messageType == 23990)
					{
						pushData.RefreshBuffDurationPush = (RefreshBuffDurationPush)(object)((data is RefreshBuffDurationPush) ? data : null);
						return;
					}
					if ((int)messageType == 24034)
					{
						pushData.ApplyGameplayEffectPush = (ApplyGameplayEffectPush)(object)((data is ApplyGameplayEffectPush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 24327)
					{
						pushData.DrownEndTeleportPush = (DrownEndTeleportPush)(object)((data is DrownEndTeleportPush) ? data : null);
						return;
					}
					if ((int)messageType == 24352)
					{
						pushData.RemoveBuffByIdS2CResponsePush = (RemoveBuffByIdS2cResponsePush)(object)((data is RemoveBuffByIdS2cResponsePush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 25122)
			{
				if ((int)messageType == 24421)
				{
					pushData.UseSkillFailPush = (UseSkillFailPush)(object)((data is UseSkillFailPush) ? data : null);
					return;
				}
				if ((int)messageType == 25122)
				{
					pushData.BuffStackCountPush = (BuffStackCountPush)(object)((data is BuffStackCountPush) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 25995)
				{
					pushData.SwitchLogicStatePush = (SwitchLogicStatePush)(object)((data is SwitchLogicStatePush) ? data : null);
					return;
				}
				if ((int)messageType == 26171)
				{
					pushData.BattleNetEventPush = (BattleNetEventPush)(object)((data is BattleNetEventPush) ? data : null);
					return;
				}
				if ((int)messageType == 26341)
				{
					pushData.InterruptSkillInDelayPush = (InterruptSkillInDelayPush)(object)((data is InterruptSkillInDelayPush) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 27236)
		{
			if ((int)messageType <= 26852)
			{
				if ((int)messageType <= 26810)
				{
					if ((int)messageType == 26804)
					{
						pushData.AiBlackboardsPush = (AiBlackboardsPush)(object)((data is AiBlackboardsPush) ? data : null);
						return;
					}
					if ((int)messageType == 26810)
					{
						pushData.EntityStaticHookMovePush = (EntityStaticHookMovePush)(object)((data is EntityStaticHookMovePush) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 26813)
					{
						pushData.PassiveSkillRemovePush = (PassiveSkillRemovePush)(object)((data is PassiveSkillRemovePush) ? data : null);
						return;
					}
					if ((int)messageType == 26852)
					{
						pushData.ActivateBuffPush = (ActivateBuffPush)(object)((data is ActivateBuffPush) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 26924)
			{
				if ((int)messageType == 26866)
				{
					pushData.RTimeStopPush = (RTimeStopPush)(object)((data is RTimeStopPush) ? data : null);
					return;
				}
				if ((int)messageType == 26924)
				{
					pushData.AiInformationPush = (AiInformationPush)(object)((data is AiInformationPush) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 27175)
				{
					pushData.PartUpdatePush = (PartUpdatePush)(object)((data is PartUpdatePush) ? data : null);
					return;
				}
				if ((int)messageType == 27218)
				{
					pushData.RTimeStopAnimPush = (RTimeStopAnimPush)(object)((data is RTimeStopAnimPush) ? data : null);
					return;
				}
				if ((int)messageType == 27236)
				{
					pushData.ChangeStateConfirmPush = (ChangeStateConfirmPush)(object)((data is ChangeStateConfirmPush) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 28706)
		{
			if ((int)messageType <= 28113)
			{
				if ((int)messageType == 27376)
				{
					pushData.DodgeInfoPush = (DodgeInfoPush)(object)((data is DodgeInfoPush) ? data : null);
					return;
				}
				if ((int)messageType == 28113)
				{
					pushData.BattleStateChangePush = (BattleStateChangePush)(object)((data is BattleStateChangePush) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 28705)
				{
					pushData.GameplayCuePush = (GameplayCuePush)(object)((data is GameplayCuePush) ? data : null);
					return;
				}
				if ((int)messageType == 28706)
				{
					pushData.NewLinkBurstPush = (NewLinkBurstPush)(object)((data is NewLinkBurstPush) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 29253)
		{
			if ((int)messageType == 28945)
			{
				pushData.TriggerExitSkillPush = (TriggerExitSkillPush)(object)((data is TriggerExitSkillPush) ? data : null);
				return;
			}
			if ((int)messageType == 29253)
			{
				pushData.ANStartPush = (ANStartPush)(object)((data is ANStartPush) ? data : null);
				return;
			}
		}
		else
		{
			if ((int)messageType == 29346)
			{
				pushData.QuickHackRamVerifyPush = (QuickHackRamVerifyPush)(object)((data is QuickHackRamVerifyPush) ? data : null);
				return;
			}
			if ((int)messageType == 29391)
			{
				pushData.BulletPatternPush = (BulletPatternPush)(object)((data is BulletPatternPush) ? data : null);
				return;
			}
			if ((int)messageType == 29629)
			{
				pushData.AnimationStateChangedPush = (AnimationStateChangedPush)(object)((data is AnimationStateChangedPush) ? data : null);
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
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Invalid comparison between Unknown and I4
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
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Invalid comparison between Unknown and I4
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
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Invalid comparison between Unknown and I4
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Invalid comparison between Unknown and I4
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Invalid comparison between Unknown and I4
		if ((int)messageType <= 23495)
		{
			if ((int)messageType <= 20124)
			{
				if ((int)messageType <= 17935)
				{
					if ((int)messageType <= 16588)
					{
						if ((int)messageType <= 15973)
						{
							if ((int)messageType == 15769)
							{
								reqData.MonsterDrownRequest = (MonsterDrownRequest)(object)((data is MonsterDrownRequest) ? data : null);
								return;
							}
							if ((int)messageType == 15973)
							{
								reqData.FragileChangeRequest = (FragileChangeRequest)(object)((data is FragileChangeRequest) ? data : null);
								return;
							}
						}
						else
						{
							if ((int)messageType == 16157)
							{
								reqData.ChangeStateRequest = (ChangeStateRequest)(object)((data is ChangeStateRequest) ? data : null);
								return;
							}
							if ((int)messageType == 16588)
							{
								reqData.RemoveGameplayEffectRequest = (RemoveGameplayEffectRequest)(object)((data is RemoveGameplayEffectRequest) ? data : null);
								return;
							}
						}
					}
					else if ((int)messageType <= 17623)
					{
						if ((int)messageType == 16701)
						{
							reqData.GameplayTagRequest = (GameplayTagRequest)(object)((data is GameplayTagRequest) ? data : null);
							return;
						}
						if ((int)messageType == 17623)
						{
							reqData.PassiveSkillAddRequest = (PassiveSkillAddRequest)(object)((data is PassiveSkillAddRequest) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 17908)
						{
							reqData.ToughCalcExtraRatioChangeRequest = (ToughCalcExtraRatioChangeRequest)(object)((data is ToughCalcExtraRatioChangeRequest) ? data : null);
							return;
						}
						if ((int)messageType == 17935)
						{
							reqData.ActorVisibleRequest = (ActorVisibleRequest)(object)((data is ActorVisibleRequest) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 18734)
				{
					if ((int)messageType <= 18235)
					{
						if ((int)messageType == 18198)
						{
							reqData.FsmStateBehaviorRequest = (FsmStateBehaviorRequest)(object)((data is FsmStateBehaviorRequest) ? data : null);
							return;
						}
						if ((int)messageType == 18235)
						{
							reqData.SkillRequest = (SkillRequest)(object)((data is SkillRequest) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 18480)
						{
							reqData.AiHateRequest = (AiHateRequest)(object)((data is AiHateRequest) ? data : null);
							return;
						}
						if ((int)messageType == 18734)
						{
							reqData.AiInformationRequest = (AiInformationRequest)(object)((data is AiInformationRequest) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 18901)
				{
					if ((int)messageType == 18757)
					{
						reqData.InterruptSkillInDelayRequest = (InterruptSkillInDelayRequest)(object)((data is InterruptSkillInDelayRequest) ? data : null);
						return;
					}
					if ((int)messageType == 18901)
					{
						reqData.UseSkillFailRequest = (UseSkillFailRequest)(object)((data is UseSkillFailRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 19017)
					{
						reqData.PassiveSkillRemoveRequest = (PassiveSkillRemoveRequest)(object)((data is PassiveSkillRemoveRequest) ? data : null);
						return;
					}
					if ((int)messageType == 19511)
					{
						reqData.RTimeStopAnimRequest = (RTimeStopAnimRequest)(object)((data is RTimeStopAnimRequest) ? data : null);
						return;
					}
					if ((int)messageType == 20124)
					{
						reqData.BattleStateChangeRequest = (BattleStateChangeRequest)(object)((data is BattleStateChangeRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 22337)
			{
				if ((int)messageType <= 21351)
				{
					if ((int)messageType <= 20524)
					{
						if ((int)messageType == 20372)
						{
							reqData.ChangeSummonEntityStateRequest = (ChangeSummonEntityStateRequest)(object)((data is ChangeSummonEntityStateRequest) ? data : null);
							return;
						}
						if ((int)messageType == 20524)
						{
							reqData.CreateBulletRequest = (CreateBulletRequest)(object)((data is CreateBulletRequest) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 20930)
						{
							reqData.ExitViewDirectionRequest = (ExitViewDirectionRequest)(object)((data is ExitViewDirectionRequest) ? data : null);
							return;
						}
						if ((int)messageType == 21351)
						{
							reqData.AnimationGameplayTagRequest = (AnimationGameplayTagRequest)(object)((data is AnimationGameplayTagRequest) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 21575)
				{
					if ((int)messageType == 21525)
					{
						reqData.BoneVisibleChangeRequest = (BoneVisibleChangeRequest)(object)((data is BoneVisibleChangeRequest) ? data : null);
						return;
					}
					if ((int)messageType == 21575)
					{
						reqData.EnterViewDirectionRequest = (EnterViewDirectionRequest)(object)((data is EnterViewDirectionRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 22155)
					{
						reqData.DissolveCombineRelationRequest = (DissolveCombineRelationRequest)(object)((data is DissolveCombineRelationRequest) ? data : null);
						return;
					}
					if ((int)messageType == 22337)
					{
						reqData.AnimationStateChangedRequest = (AnimationStateChangedRequest)(object)((data is AnimationStateChangedRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 22705)
			{
				if ((int)messageType <= 22540)
				{
					if ((int)messageType == 22409)
					{
						reqData.SwitchLogicStateRequest = (SwitchLogicStateRequest)(object)((data is SwitchLogicStateRequest) ? data : null);
						return;
					}
					if ((int)messageType == 22540)
					{
						reqData.BuffEffectRequest = (BuffEffectRequest)(object)((data is BuffEffectRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 22572)
					{
						reqData.FsmPlayMontageRequest = (FsmPlayMontageRequest)(object)((data is FsmPlayMontageRequest) ? data : null);
						return;
					}
					if ((int)messageType == 22705)
					{
						reqData.ActivateBuffRequest = (ActivateBuffRequest)(object)((data is ActivateBuffRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 22965)
			{
				if ((int)messageType == 22910)
				{
					reqData.UseSkillRequest = (UseSkillRequest)(object)((data is UseSkillRequest) ? data : null);
					return;
				}
				if ((int)messageType == 22965)
				{
					reqData.OrderRemoveBuffByTagsRequest = (OrderRemoveBuffByTagsRequest)(object)((data is OrderRemoveBuffByTagsRequest) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 23377)
				{
					reqData.EndSkillRequest = (EndSkillRequest)(object)((data is EndSkillRequest) ? data : null);
					return;
				}
				if ((int)messageType == 23465)
				{
					reqData.FsmConditionPassRequest = (FsmConditionPassRequest)(object)((data is FsmConditionPassRequest) ? data : null);
					return;
				}
				if ((int)messageType == 23495)
				{
					reqData.GaSwitchCommonEnemyProCampRequest = (GaSwitchCommonEnemyProCampRequest)(object)((data is GaSwitchCommonEnemyProCampRequest) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 26651)
		{
			if ((int)messageType <= 25345)
			{
				if ((int)messageType <= 24847)
				{
					if ((int)messageType <= 23817)
					{
						if ((int)messageType == 23588)
						{
							reqData.PartUpdateRequest = (PartUpdateRequest)(object)((data is PartUpdateRequest) ? data : null);
							return;
						}
						if ((int)messageType == 23817)
						{
							reqData.SwitchCharacterStateRequest = (SwitchCharacterStateRequest)(object)((data is SwitchCharacterStateRequest) ? data : null);
							return;
						}
					}
					else
					{
						if ((int)messageType == 24344)
						{
							reqData.OrderApplyBuffRequest = (OrderApplyBuffRequest)(object)((data is OrderApplyBuffRequest) ? data : null);
							return;
						}
						if ((int)messageType == 24847)
						{
							reqData.DrownRequest = (DrownRequest)(object)((data is DrownRequest) ? data : null);
							return;
						}
					}
				}
				else if ((int)messageType <= 24990)
				{
					if ((int)messageType == 24920)
					{
						reqData.HitEndRequest = (HitEndRequest)(object)((data is HitEndRequest) ? data : null);
						return;
					}
					if ((int)messageType == 24990)
					{
						reqData.AnimationStateInitRequest = (AnimationStateInitRequest)(object)((data is AnimationStateInitRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 25108)
					{
						reqData.CaughtRequest = (CaughtRequest)(object)((data is CaughtRequest) ? data : null);
						return;
					}
					if ((int)messageType == 25345)
					{
						reqData.BuffStackCountRequest = (BuffStackCountRequest)(object)((data is BuffStackCountRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 26054)
			{
				if ((int)messageType <= 25955)
				{
					if ((int)messageType == 25444)
					{
						reqData.RTimeStopInstRequest = (RTimeStopInstRequest)(object)((data is RTimeStopInstRequest) ? data : null);
						return;
					}
					if ((int)messageType == 25955)
					{
						reqData.DrownEndTeleportRequest = (DrownEndTeleportRequest)(object)((data is DrownEndTeleportRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 26051)
					{
						reqData.MonsterBoomRequest = (MonsterBoomRequest)(object)((data is MonsterBoomRequest) ? data : null);
						return;
					}
					if ((int)messageType == 26054)
					{
						reqData.ChangeStateConfirmRequest = (ChangeStateConfirmRequest)(object)((data is ChangeStateConfirmRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 26344)
			{
				if ((int)messageType == 26339)
				{
					reqData.EntityIsVisibleRequest = (EntityIsVisibleRequest)(object)((data is EntityIsVisibleRequest) ? data : null);
					return;
				}
				if ((int)messageType == 26344)
				{
					reqData.EntityStaticHookMoveRequest = (EntityStaticHookMoveRequest)(object)((data is EntityStaticHookMoveRequest) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 26434)
				{
					reqData.GameplayCueRequest = (GameplayCueRequest)(object)((data is GameplayCueRequest) ? data : null);
					return;
				}
				if ((int)messageType == 26572)
				{
					reqData.ANStartRequest = (ANStartRequest)(object)((data is ANStartRequest) ? data : null);
					return;
				}
				if ((int)messageType == 26651)
				{
					reqData.HitRequest = (HitRequest)(object)((data is HitRequest) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 27600)
		{
			if ((int)messageType <= 27055)
			{
				if ((int)messageType <= 26944)
				{
					if ((int)messageType == 26724)
					{
						reqData.RTimeStopRequest = (RTimeStopRequest)(object)((data is RTimeStopRequest) ? data : null);
						return;
					}
					if ((int)messageType == 26944)
					{
						reqData.LogicStateInitRequest = (LogicStateInitRequest)(object)((data is LogicStateInitRequest) ? data : null);
						return;
					}
				}
				else
				{
					if ((int)messageType == 27038)
					{
						reqData.SwitchRoleRequest = (SwitchRoleRequest)(object)((data is SwitchRoleRequest) ? data : null);
						return;
					}
					if ((int)messageType == 27055)
					{
						reqData.ExecuteQteRequest = (ExecuteQteRequest)(object)((data is ExecuteQteRequest) ? data : null);
						return;
					}
				}
			}
			else if ((int)messageType <= 27441)
			{
				if ((int)messageType == 27391)
				{
					reqData.DamageExecuteRequest = (DamageExecuteRequest)(object)((data is DamageExecuteRequest) ? data : null);
					return;
				}
				if ((int)messageType == 27441)
				{
					reqData.OrderRemoveBuffRequest = (OrderRemoveBuffRequest)(object)((data is OrderRemoveBuffRequest) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 27489)
				{
					reqData.ClientCurrentRoleReportRequest = (ClientCurrentRoleReportRequest)(object)((data is ClientCurrentRoleReportRequest) ? data : null);
					return;
				}
				if ((int)messageType == 27600)
				{
					reqData.MaterialRequest = (MaterialRequest)(object)((data is MaterialRequest) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 28621)
		{
			if ((int)messageType <= 28038)
			{
				if ((int)messageType == 27965)
				{
					reqData.RoleTrialSceneRollbackRequest = (RoleTrialSceneRollbackRequest)(object)((data is RoleTrialSceneRollbackRequest) ? data : null);
					return;
				}
				if ((int)messageType == 28038)
				{
					reqData.TriggerExitSkillRequest = (TriggerExitSkillRequest)(object)((data is TriggerExitSkillRequest) ? data : null);
					return;
				}
			}
			else
			{
				if ((int)messageType == 28357)
				{
					reqData.AiBlackboardsRequest = (AiBlackboardsRequest)(object)((data is AiBlackboardsRequest) ? data : null);
					return;
				}
				if ((int)messageType == 28621)
				{
					reqData.ModifyBulletParamsRequest = (ModifyBulletParamsRequest)(object)((data is ModifyBulletParamsRequest) ? data : null);
					return;
				}
			}
		}
		else if ((int)messageType <= 28938)
		{
			if ((int)messageType == 28794)
			{
				reqData.AiBlackboardCdRequest = (AiBlackboardCdRequest)(object)((data is AiBlackboardCdRequest) ? data : null);
				return;
			}
			if ((int)messageType == 28938)
			{
				reqData.ApplyGameplayEffectRequest = (ApplyGameplayEffectRequest)(object)((data is ApplyGameplayEffectRequest) ? data : null);
				return;
			}
		}
		else
		{
			if ((int)messageType == 29659)
			{
				reqData.DestroyBulletRequest = (DestroyBulletRequest)(object)((data is DestroyBulletRequest) ? data : null);
				return;
			}
			if ((int)messageType == 29749)
			{
				reqData.CombineEntitiesRequest = (CombineEntitiesRequest)(object)((data is CombineEntitiesRequest) ? data : null);
				return;
			}
			if ((int)messageType == 29830)
			{
				reqData.CombatMaxCaseMessageRequest = (CombatMaxCaseMessageRequest)(object)((data is CombatMaxCaseMessageRequest) ? data : null);
				return;
			}
		}
		throw new NotImplementedException($"未处理的请求消息类型 MessageType :{messageType}");
	}
}
