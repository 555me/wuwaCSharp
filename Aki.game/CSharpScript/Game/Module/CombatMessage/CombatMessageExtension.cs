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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected I4, but got Unknown
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		MessageOneofCase messageCase = notifyData.MessageCase;
		switch ((int)messageCase)
		{
		case 0:
			return null;
		case 2:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.CreateBulletNotify, messageCase);
		case 3:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.DestroyBulletNotify, messageCase);
		case 4:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.DamageExecuteNotify, messageCase);
		case 5:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ApplyGameplayEffectNotify, messageCase);
		case 6:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.RemoveGameplayEffectNotify, messageCase);
		case 7:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.HitNotify, messageCase);
		case 8:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.SkillNotify, messageCase);
		case 9:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.UseSkillNotify, messageCase);
		case 10:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.EndSkillNotify, messageCase);
		case 11:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.EntityLoadCompleteNotify, messageCase);
		case 12:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.PartUpdateNotify, messageCase);
		case 14:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.PartComponentInitNotify, messageCase);
		case 15:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.MaterialNotify, messageCase);
		case 16:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.GameplayCueNotify, messageCase);
		case 17:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.EntityIsVisibleNotify, messageCase);
		case 18:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.SwitchCharacterStateNotify, messageCase);
		case 19:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.PlayerRebackSceneNotify, messageCase);
		case 20:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.LogicStateInitNotify, messageCase);
		case 21:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.SwitchLogicStateNotify, messageCase);
		case 22:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.AttributeChangedNotify, messageCase);
		case 23:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.AnimationStateChangedNotify, messageCase);
		case 24:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.AnimationStateInitNotify, messageCase);
		case 25:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ModifyBulletParamsNotify, messageCase);
		case 26:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.DrownNotify, messageCase);
		case 27:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.OrderApplyBuffNotify, messageCase);
		case 28:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.OrderRemoveBuffNotify, messageCase);
		case 29:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ActivateBuffNotify, messageCase);
		case 30:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.OrderRemoveBuffByTagsNotify, messageCase);
		case 31:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.AiInformationNotify, messageCase);
		case 32:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.BattleStateChangeNotify, messageCase);
		case 33:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.AnimationGameplayTagNotify, messageCase);
		case 34:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.BoneVisibleChangeNotify, messageCase);
		case 35:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.AiBlackboardCdNotify, messageCase);
		case 36:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.CaughtNotify, messageCase);
		case 37:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.EntityStaticHookMoveNotify, messageCase);
		case 38:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ChangeStateNotify, messageCase);
		case 40:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ChangeStateConfirmNotify, messageCase);
		case 41:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.BuffStackCountNotify, messageCase);
		case 42:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.MontagePlayNotify, messageCase);
		case 43:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ANStartNotify, messageCase);
		case 44:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.FsmResetNotify, messageCase);
		case 45:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.DamageRecordNotify, messageCase);
		case 46:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.AiHateNotify, messageCase);
		case 47:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.FsmBlackboardNotify, messageCase);
		case 48:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.CharacterBattleStateChangeNotify, messageCase);
		case 53:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ApplyBuffS2CRequestNotify, messageCase);
		case 54:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.RemoveBuffS2CRequestNotify, messageCase);
		case 57:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ActorVisibleNotify, messageCase);
		case 58:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.RecoverPropChangedNotify, messageCase);
		case 59:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.RemoveBuffByIdS2CRequestNotify, messageCase);
		case 61:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ShieldUpdateNotify, messageCase);
		case 62:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.PlayerBattleStateChangeNotify, messageCase);
		case 63:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.FsmCustomBlackboardNotify, messageCase);
		case 64:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.PassiveSkillAddNotify, messageCase);
		case 65:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.PassiveSkillRemoveNotify, messageCase);
		case 66:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ExecuteQteNotify, messageCase);
		case 69:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ModifyEntityCampNotify, messageCase);
		case 70:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.AddCombineEntitiesRelationNotify, messageCase);
		case 71:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.RemoveCombineRelationNotify, messageCase);
		case 72:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.TestDamageRecordNotify, messageCase);
		case 73:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.BuffDurationNotify, messageCase);
		case 74:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.EntityLivingStatusNotify, messageCase);
		case 75:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.NewLinkNotify, messageCase);
		case 76:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ApplyBuffFailedNotify, messageCase);
		case 77:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.PackAnimChangedNotify, messageCase);
		case 78:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.VisionTriggerNotify, messageCase);
		case 79:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.RemoveBuffByServerIdS2CRequestNotify, messageCase);
		case 80:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.TransformBuffStackNotify, messageCase);
		case 81:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.MotorSummonAndRideNotify, messageCase);
		case 82:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.BulletPatternNotify, messageCase);
		case 83:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.FsmMontageDurationNotify, messageCase);
		case 85:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.CombatValNotify, messageCase);
		case 86:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.CombatValDecayBeginNotify, messageCase);
		case 87:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.SquadPropChangedNotify, messageCase);
		case 88:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.DamageShowNotify, messageCase);
		case 89:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.BuffRecordDamageInfoUpdateNotify, messageCase);
		case 90:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.BuffRecordTotalInfoNotify, messageCase);
		case 91:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.AiTakeControlNotify, messageCase);
		case 92:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.ActivateLimitResourceNotify, messageCase);
		case 93:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.BattleNetEventNotify, messageCase);
		case 100:
			return new CombatExactNotifyDataPack((IMessage)(object)notifyData.CombatDataMaxNotify, messageCase);
		default:
			Log.Instance.Error((ELogModule)147, (ELogAuthor)29, "未处理的CombatNotify消息类型", new ReadOnlySpan<(string, object)>(("MessageType", (object)messageCase)));
			return null;
		}
	}

	public static CombatExactRequestDataPack? GetExactRequestDataPack(this CombatRequestData requestData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected I4, but got Unknown
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		MessageOneofCase messageCase = requestData.MessageCase;
		switch ((int)messageCase)
		{
		case 0:
			return null;
		case 3:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.CreateBulletRequest, messageCase);
		case 4:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.DestroyBulletRequest, messageCase);
		case 5:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.DamageExecuteRequest, messageCase);
		case 6:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ApplyGameplayEffectRequest, messageCase);
		case 7:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.RemoveGameplayEffectRequest, messageCase);
		case 8:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.HitRequest, messageCase);
		case 9:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.HitEndRequest, messageCase);
		case 10:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.SkillRequest, messageCase);
		case 11:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.UseSkillRequest, messageCase);
		case 12:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.EndSkillRequest, messageCase);
		case 13:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.PartUpdateRequest, messageCase);
		case 14:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.MaterialRequest, messageCase);
		case 15:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.GameplayCueRequest, messageCase);
		case 16:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.EntityIsVisibleRequest, messageCase);
		case 17:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.SwitchCharacterStateRequest, messageCase);
		case 18:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.LogicStateInitRequest, messageCase);
		case 19:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.SwitchLogicStateRequest, messageCase);
		case 20:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.AnimationStateChangedRequest, messageCase);
		case 21:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.AnimationStateInitRequest, messageCase);
		case 22:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ModifyBulletParamsRequest, messageCase);
		case 23:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.DrownRequest, messageCase);
		case 24:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.OrderApplyBuffRequest, messageCase);
		case 25:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.OrderRemoveBuffRequest, messageCase);
		case 26:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ActivateBuffRequest, messageCase);
		case 27:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.OrderRemoveBuffByTagsRequest, messageCase);
		case 28:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.AiInformationRequest, messageCase);
		case 29:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ToughCalcExtraRatioChangeRequest, messageCase);
		case 30:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.BattleStateChangeRequest, messageCase);
		case 31:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.AnimationGameplayTagRequest, messageCase);
		case 32:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.BoneVisibleChangeRequest, messageCase);
		case 33:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.AiBlackboardsRequest, messageCase);
		case 34:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.AiBlackboardCdRequest, messageCase);
		case 35:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.AiHateRequest, messageCase);
		case 36:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.MonsterBoomRequest, messageCase);
		case 37:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.CaughtRequest, messageCase);
		case 38:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.EntityStaticHookMoveRequest, messageCase);
		case 39:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ChangeStateRequest, messageCase);
		case 40:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ChangeStateConfirmRequest, messageCase);
		case 41:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.FsmConditionPassRequest, messageCase);
		case 42:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.BuffStackCountRequest, messageCase);
		case 43:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ANStartRequest, messageCase);
		case 44:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.UseSkillFailRequest, messageCase);
		case 45:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.EnterViewDirectionRequest, messageCase);
		case 46:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ExitViewDirectionRequest, messageCase);
		case 47:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.PassiveSkillAddRequest, messageCase);
		case 49:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.InterruptSkillInDelayRequest, messageCase);
		case 50:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.TriggerExitSkillRequest, messageCase);
		case 55:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ActorVisibleRequest, messageCase);
		case 56:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.BuffEffectRequest, messageCase);
		case 57:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.FragileChangeRequest, messageCase);
		case 58:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.RTimeStopRequest, messageCase);
		case 59:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.DrownEndTeleportRequest, messageCase);
		case 60:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.MonsterDrownRequest, messageCase);
		case 61:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.PassiveSkillRemoveRequest, messageCase);
		case 62:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.RTimeStopInstRequest, messageCase);
		case 63:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.FsmStateBehaviorRequest, messageCase);
		case 64:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.FsmPlayMontageRequest, messageCase);
		case 65:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.RTimeStopAnimRequest, messageCase);
		case 66:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.SwitchRoleRequest, messageCase);
		case 67:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.GameplayTagRequest, messageCase);
		case 68:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ExecuteQteRequest, messageCase);
		case 69:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.CombineEntitiesRequest, messageCase);
		case 70:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.DissolveCombineRelationRequest, messageCase);
		case 71:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ClientCurrentRoleReportRequest, messageCase);
		case 72:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.GaSwitchCommonEnemyProCampRequest, messageCase);
		case 73:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.ChangeSummonEntityStateRequest, messageCase);
		case 74:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.RoleTrialSceneRollbackRequest, messageCase);
		case 99:
			return new CombatExactRequestDataPack((IMessage)(object)requestData.CombatMaxCaseMessageRequest, messageCase);
		default:
			Log.Instance.Error((ELogModule)147, (ELogAuthor)29, "未处理的CombatRequest消息类型", new ReadOnlySpan<(string, object)>(("MessageType", (object)messageCase)));
			return null;
		}
	}

	public static CombatExactResponseDataPack? GetExactResponseDataPack(this CombatResponseData responseData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected I4, but got Unknown
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		MessageOneofCase messageCase = responseData.MessageCase;
		switch ((int)messageCase)
		{
		case 0:
			return null;
		case 3:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.CreateBulletResponse, messageCase);
		case 4:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.DestroyBulletResponse, messageCase);
		case 5:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.DamageExecuteResponse, messageCase);
		case 6:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ApplyGameplayEffectResponse, messageCase);
		case 7:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.RemoveGameplayEffectResponse, messageCase);
		case 8:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.HitResponse, messageCase);
		case 9:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.HitEndResponse, messageCase);
		case 10:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.SkillResponse, messageCase);
		case 11:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.UseSkillResponse, messageCase);
		case 12:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.EndSkillResponse, messageCase);
		case 13:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.PartUpdateResponse, messageCase);
		case 14:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.MaterialResponse, messageCase);
		case 15:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.GameplayCueResponse, messageCase);
		case 16:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.EntityIsVisibleResponse, messageCase);
		case 17:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.SwitchCharacterStateResponse, messageCase);
		case 18:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.LogicStateInitResponse, messageCase);
		case 19:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.SwitchLogicStateResponse, messageCase);
		case 20:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.AnimationStateChangedResponse, messageCase);
		case 21:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.AnimationStateInitResponse, messageCase);
		case 22:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ModifyBulletParamsResponse, messageCase);
		case 23:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.DrownResponse, messageCase);
		case 24:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.OrderApplyBuffResponse, messageCase);
		case 25:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.OrderRemoveBuffResponse, messageCase);
		case 26:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ActivateBuffResponse, messageCase);
		case 27:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.OrderRemoveBuffByTagsResponse, messageCase);
		case 28:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.AiInformationResponse, messageCase);
		case 29:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ToughCalcExtraRatioChangeResponse, messageCase);
		case 30:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.BattleStateChangeResponse, messageCase);
		case 31:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.AnimationGameplayTagResponse, messageCase);
		case 32:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.BoneVisibleChangeResponse, messageCase);
		case 33:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.AiBlackboardsResponse, messageCase);
		case 34:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.AiBlackboardCdResponse, messageCase);
		case 35:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.AiHateResponse, messageCase);
		case 36:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.MonsterBoomResponse, messageCase);
		case 37:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.CaughtResponse, messageCase);
		case 38:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.EntityStaticHookMoveResponse, messageCase);
		case 39:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ChangeStateResponse, messageCase);
		case 40:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ChangeStateConfirmResponse, messageCase);
		case 41:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.FsmConditionPassResponse, messageCase);
		case 42:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.BuffStackCountResponse, messageCase);
		case 43:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ANStartResponse, messageCase);
		case 44:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.UseSkillFailResponse, messageCase);
		case 45:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.EnterViewDirectionResponse, messageCase);
		case 46:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ExitViewDirectionResponse, messageCase);
		case 47:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.PassiveSkillAddResponse, messageCase);
		case 49:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.InterruptSkillInDelayResponse, messageCase);
		case 50:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.TriggerExitSkillResponse, messageCase);
		case 55:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ActorVisibleResponse, messageCase);
		case 56:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.BuffEffectResponse, messageCase);
		case 57:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.FragileChangeResponse, messageCase);
		case 58:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.RTimeStopResponse, messageCase);
		case 59:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.DrownEndTeleportResponse, messageCase);
		case 60:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.MonsterDrownResponse, messageCase);
		case 61:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.PassiveSkillRemoveResponse, messageCase);
		case 62:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.RTimeStopInstResponse, messageCase);
		case 63:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.FsmStateBehaviorResponse, messageCase);
		case 64:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.FsmPlayMontageResponse, messageCase);
		case 65:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.RTimeStopAnimResponse, messageCase);
		case 66:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.SwitchRoleResponse, messageCase);
		case 67:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.GameplayTagResponse, messageCase);
		case 68:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ExecuteQteResponse, messageCase);
		case 69:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.CombineEntitiesResponse, messageCase);
		case 70:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.DissolveCombineRelationResponse, messageCase);
		case 71:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ClientCurrentRoleReportResponse, messageCase);
		case 72:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.GaSwitchCommonEnemyProCampResponse, messageCase);
		case 73:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.ChangeSummonEntityStateResponse, messageCase);
		case 74:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.RoleTrialSceneRollbackResponse, messageCase);
		case 100:
			return new CombatExactResponseDataPack((IMessage)(object)responseData.CombatDataMaxResponse, messageCase);
		default:
			Log.Instance.Error((ELogModule)147, (ELogAuthor)29, "未处理的CombatResponse消息类型", new ReadOnlySpan<(string, object)>(("MessageType", (object)messageCase)));
			return null;
		}
	}

	public static void SetPushDataMessage(CombatPushData pushData, ECombatPushDataMessage messageType, IMessage data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Invalid comparison between Unknown and I4
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Invalid comparison between Unknown and I4
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Invalid comparison between Unknown and I4
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Invalid comparison between Unknown and I4
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Invalid comparison between Unknown and I4
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Invalid comparison between Unknown and I4
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Invalid comparison between Unknown and I4
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Invalid comparison between Unknown and I4
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Invalid comparison between Unknown and I4
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Invalid comparison between Unknown and I4
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Invalid comparison between Unknown and I4
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Invalid comparison between Unknown and I4
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Invalid comparison between Unknown and I4
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Invalid comparison between Unknown and I4
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Invalid comparison between Unknown and I4
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Invalid comparison between Unknown and I4
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Invalid comparison between Unknown and I4
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Invalid comparison between Unknown and I4
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Invalid comparison between Unknown and I4
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Invalid comparison between Unknown and I4
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Invalid comparison between Unknown and I4
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Invalid comparison between Unknown and I4
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Invalid comparison between Unknown and I4
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Invalid comparison between Unknown and I4
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Invalid comparison between Unknown and I4
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Invalid comparison between Unknown and I4
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Invalid comparison between Unknown and I4
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Invalid comparison between Unknown and I4
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Invalid comparison between Unknown and I4
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Invalid comparison between Unknown and I4
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Invalid comparison between Unknown and I4
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Invalid comparison between Unknown and I4
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Invalid comparison between Unknown and I4
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Invalid comparison between Unknown and I4
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Invalid comparison between Unknown and I4
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Invalid comparison between Unknown and I4
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Invalid comparison between Unknown and I4
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Invalid comparison between Unknown and I4
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Invalid comparison between Unknown and I4
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Invalid comparison between Unknown and I4
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Invalid comparison between Unknown and I4
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Invalid comparison between Unknown and I4
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Invalid comparison between Unknown and I4
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Invalid comparison between Unknown and I4
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Invalid comparison between Unknown and I4
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Invalid comparison between Unknown and I4
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Invalid comparison between Unknown and I4
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Invalid comparison between Unknown and I4
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Invalid comparison between Unknown and I4
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Invalid comparison between Unknown and I4
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Invalid comparison between Unknown and I4
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Invalid comparison between Unknown and I4
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Invalid comparison between Unknown and I4
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Invalid comparison between Unknown and I4
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Invalid comparison between Unknown and I4
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Invalid comparison between Unknown and I4
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Invalid comparison between Unknown and I4
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Invalid comparison between Unknown and I4
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Invalid comparison between Unknown and I4
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Invalid comparison between Unknown and I4
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Invalid comparison between Unknown and I4
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Invalid comparison between Unknown and I4
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Invalid comparison between Unknown and I4
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Invalid comparison between Unknown and I4
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Invalid comparison between Unknown and I4
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Invalid comparison between Unknown and I4
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Invalid comparison between Unknown and I4
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Invalid comparison between Unknown and I4
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Invalid comparison between Unknown and I4
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Invalid comparison between Unknown and I4
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Invalid comparison between Unknown and I4
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Invalid comparison between Unknown and I4
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Invalid comparison between Unknown and I4
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Invalid comparison between Unknown and I4
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Invalid comparison between Unknown and I4
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Invalid comparison between Unknown and I4
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Invalid comparison between Unknown and I4
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Invalid comparison between Unknown and I4
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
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
		Log.Instance.Error((ELogModule)146, (ELogAuthor)20, "未处理的推送消息类型", new ReadOnlySpan<(string, object)>(("MessageType", (object)messageType)));
	}

	public static void SetRequestDataMessage(CombatRequestData reqData, ECombatRequestDataMessage messageType, IMessage data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Invalid comparison between Unknown and I4
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Invalid comparison between Unknown and I4
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Invalid comparison between Unknown and I4
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Invalid comparison between Unknown and I4
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Invalid comparison between Unknown and I4
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Invalid comparison between Unknown and I4
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Invalid comparison between Unknown and I4
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Invalid comparison between Unknown and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Invalid comparison between Unknown and I4
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Invalid comparison between Unknown and I4
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Invalid comparison between Unknown and I4
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Invalid comparison between Unknown and I4
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Invalid comparison between Unknown and I4
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Invalid comparison between Unknown and I4
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Invalid comparison between Unknown and I4
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Invalid comparison between Unknown and I4
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Invalid comparison between Unknown and I4
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Invalid comparison between Unknown and I4
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Invalid comparison between Unknown and I4
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Invalid comparison between Unknown and I4
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Invalid comparison between Unknown and I4
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Invalid comparison between Unknown and I4
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Invalid comparison between Unknown and I4
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Invalid comparison between Unknown and I4
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Invalid comparison between Unknown and I4
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Invalid comparison between Unknown and I4
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Invalid comparison between Unknown and I4
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Invalid comparison between Unknown and I4
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Invalid comparison between Unknown and I4
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Invalid comparison between Unknown and I4
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Invalid comparison between Unknown and I4
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Invalid comparison between Unknown and I4
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Invalid comparison between Unknown and I4
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Invalid comparison between Unknown and I4
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Invalid comparison between Unknown and I4
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Invalid comparison between Unknown and I4
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Invalid comparison between Unknown and I4
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Invalid comparison between Unknown and I4
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Invalid comparison between Unknown and I4
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Invalid comparison between Unknown and I4
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Invalid comparison between Unknown and I4
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Invalid comparison between Unknown and I4
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Invalid comparison between Unknown and I4
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Invalid comparison between Unknown and I4
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Invalid comparison between Unknown and I4
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Invalid comparison between Unknown and I4
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Invalid comparison between Unknown and I4
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Invalid comparison between Unknown and I4
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Invalid comparison between Unknown and I4
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Invalid comparison between Unknown and I4
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Invalid comparison between Unknown and I4
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Invalid comparison between Unknown and I4
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Invalid comparison between Unknown and I4
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Invalid comparison between Unknown and I4
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Invalid comparison between Unknown and I4
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Invalid comparison between Unknown and I4
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Invalid comparison between Unknown and I4
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Invalid comparison between Unknown and I4
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Invalid comparison between Unknown and I4
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Invalid comparison between Unknown and I4
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Invalid comparison between Unknown and I4
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Invalid comparison between Unknown and I4
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Invalid comparison between Unknown and I4
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Invalid comparison between Unknown and I4
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Invalid comparison between Unknown and I4
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Invalid comparison between Unknown and I4
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Invalid comparison between Unknown and I4
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Invalid comparison between Unknown and I4
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Invalid comparison between Unknown and I4
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Invalid comparison between Unknown and I4
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Invalid comparison between Unknown and I4
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Invalid comparison between Unknown and I4
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Invalid comparison between Unknown and I4
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Invalid comparison between Unknown and I4
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Invalid comparison between Unknown and I4
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Invalid comparison between Unknown and I4
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Invalid comparison between Unknown and I4
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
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
		Log.Instance.Error((ELogModule)146, (ELogAuthor)20, "未处理的请求消息类型", new ReadOnlySpan<(string, object)>(("MessageType", (object)messageType)));
	}
}
