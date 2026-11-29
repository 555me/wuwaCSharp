using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay.OperationRestrict;
using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.Module.Interaction;

public static class LongPressInteractRestrictSwordRider
{
	public class SwordRiderLongPressRestriction : ILongPressInteractRestriction
	{
		private bool IsPressingRestrictApplied;

		public void Enter(EInputAction? triggerAction)
		{
			SetReadyRestrict(triggerAction, restrict: true);
		}

		public void Press(EInputAction? triggerAction)
		{
			if (!IsPressingRestrictApplied)
			{
				Log.Instance.Info((ELogModule)133, (ELogAuthor)101, "[LongPress] 御剑长按交互-锁定玩家操作", new ReadOnlySpan<(string, object)>(("触发键", (object)triggerAction)));
				OperationRestrictUtils.Instance.SetOperationRestrictByOption((SetPlayerOperationRestriction)(object)BuildPressingRestrict(triggerAction));
				IsPressingRestrictApplied = true;
			}
		}

		public void Release(EInputAction? triggerAction)
		{
			if (IsPressingRestrictApplied)
			{
				IsPressingRestrictApplied = false;
				Log.Instance.Info((ELogModule)133, (ELogAuthor)101, "[LongPress] 御剑长按交互-解锁玩家操作", new ReadOnlySpan<(string, object)>(("触发键", (object)triggerAction)));
				OperationRestrictUtils.Instance.SetOperationRestrictEnableAll();
			}
		}

		public void Exit(EInputAction? triggerAction)
		{
			if (IsPressingRestrictApplied)
			{
				IsPressingRestrictApplied = false;
				OperationRestrictUtils.Instance.SetOperationRestrictEnableAll();
			}
			SetReadyRestrict(triggerAction, restrict: false);
		}

		private void SetReadyRestrict(EInputAction? triggerAction, bool restrict)
		{
			BattleUiModel.Instance?.ChildViewData?.SetChildrenVisible(EBattleUiVisibleReason.SwordRiderInteract, swordRiderHiddenSkillButtons, !restrict);
			foreach (EInputAction swordRiderDisabledInputAction in swordRiderDisabledInputActions)
			{
				if (!restrict || !(swordRiderDisabledInputAction == triggerAction))
				{
					BattleInputModel.Instance?.SetInputEnable(swordRiderDisabledInputAction, !restrict, EBattleInputReason.SwordRiderInteract);
				}
			}
		}

		private IDisableModulePlayerOperation BuildPressingRestrict(EInputAction? triggerAction)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Expected Obj, but got Unknown
			//IL_02a5: Expected Obj, but got Unknown
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Expected Obj, but got Unknown
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Expected Obj, but got Unknown
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Expected Obj, but got Unknown
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Expected Obj, but got Unknown
			//IL_02ed: Expected Obj, but got Unknown
			return new IDisableModulePlayerOperation
			{
				Type = (EPlayerOperationType)2,
				MoveOption = (IMoveOperationType)new IDisableMoveOperation
				{
					Type = (EMoveOperationType)1,
					Forward = false,
					Back = false,
					Left = false,
					Right = false
				},
				SkillOption = (ISkillOperationType)new IDisableSectionalSkillOperation
				{
					Type = (ESkillOperationType)2,
					DisplayMode = (EDisplayModeInSkillOp)2,
					DisableBattleSkill = new IDisableBattleSkillOptions
					{
						IsDisablePhantomSkill = (triggerAction != EInputAction.幻象2),
						IsDisableCharacterSectionalSkill = new IDisableCharacterSectionalSkillOption
						{
							DisableShowClimb = (triggerAction != EInputAction.攀爬),
							DisableAttack = (triggerAction != EInputAction.攻击),
							DisableDodge = (triggerAction != EInputAction.闪避),
							DisableSkill1 = (triggerAction != EInputAction.技能1),
							DisableUltimateSkill = (triggerAction != EInputAction.大招),
							DisableExploreInput = (triggerAction != EInputAction.幻象1),
							DisableLock = (triggerAction != EInputAction.锁定目标),
							DisableAim = (triggerAction != EInputAction.瞄准),
							DisableJump = (triggerAction != EInputAction.跳跃),
							DisableSwitchRole1 = (triggerAction != EInputAction.切换角色1),
							DisableSwitchRole2 = (triggerAction != EInputAction.切换角色2),
							DisableSwitchRole3 = (triggerAction != EInputAction.切换角色3)
						}
					},
					DisableSwitchRole = true
				},
				CameraOption = (ICameraOperationType)new IDisableCameraOperation
				{
					Type = (ECameraOperationType)2
				},
				UiOption = (IUiOperationType)new IDisableUiOperation
				{
					Type = (EUiOperationType)2
				},
				SceneInteractionOption = (ISceneInteractionOperationType)new IEnableSceneInteractionOperation
				{
					Type = (ESceneInteractionOperationType)0
				}
			};
		}
	}

	[StaticVariableRuleIgnore]
	private static readonly List<EBattleUiChild> swordRiderHiddenSkillButtons;

	[StaticVariableRuleIgnore]
	private static readonly List<EInputAction> swordRiderDisabledInputActions;

	static LongPressInteractRestrictSwordRider()
	{
		int num = 3;
		List<EBattleUiChild> list = new List<EBattleUiChild>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<EBattleUiChild> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = EBattleUiChild.SkillButton;
		num2++;
		span[num2] = EBattleUiChild.GamepadSkillButton;
		num2++;
		span[num2] = EBattleUiChild.MotorcycleMobileSkillButton;
		swordRiderHiddenSkillButtons = list;
		num2 = 10;
		List<EInputAction> list2 = new List<EInputAction>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<EInputAction> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = EInputAction.跳跃;
		num++;
		span2[num] = EInputAction.攀爬;
		num++;
		span2[num] = EInputAction.攻击;
		num++;
		span2[num] = EInputAction.闪避;
		num++;
		span2[num] = EInputAction.技能1;
		num++;
		span2[num] = EInputAction.幻象1;
		num++;
		span2[num] = EInputAction.大招;
		num++;
		span2[num] = EInputAction.幻象2;
		num++;
		span2[num] = EInputAction.锁定目标;
		num++;
		span2[num] = EInputAction.瞄准;
		swordRiderDisabledInputActions = list2;
	}
}
