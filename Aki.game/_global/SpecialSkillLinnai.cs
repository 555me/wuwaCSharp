using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

public class SpecialSkillLinnai : SpecialSkillBase
{
	private const int JUMP_DELAY_TIME = 500;

	private const int JUMP_EXIT_CLIMB_DELAY_TIME = 800;

	private const string SPECIAL_TAG_LISTENER_DA = "/Game/Aki/Character/Role/FemaleM/LinNai/Data/DA_SpecialTagConfig.DA_SpecialTagConfig";

	private int SpecialTagListenerHandle;

	private CharacterClimbComponent? ClimbComp;

	private CharacterMoveComponent? MoveComp;

	private BaseTagComponent? TagComp;

	private BaseUnifiedStateComponent? UnifiedComp;

	private CharacterSpecialTagComponent? SpecialTagComp;

	private ITagTask? SpecialTagListener;

	public SpecialSkillLinnai(CharacterSpecialSkillComponent specialSkillComponent)
		: base(specialSkillComponent)
	{
	}

	public override void OnStart()
	{
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		MoveComp = entity.GetComponent<CharacterMoveComponent>();
		SpecialTagComp = entity.GetComponent<CharacterSpecialTagComponent>();
		ClimbComp = entity.GetComponent<CharacterClimbComponent>();
		TagComp = entity.GetComponent<BaseTagComponent>();
		UnifiedComp = entity.GetComponent<BaseUnifiedStateComponent>();
		SpecialTagListenerHandle = SpecialTagComp?.InitTagListenerConfig("/Game/Aki/Character/Role/FemaleM/LinNai/Data/DA_SpecialTagConfig.DA_SpecialTagConfig", CheckLinnaiSpecialState) ?? 0;
		SpecialTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.轮滑状态"], OnSpecialTagChanged);
	}

	public override void OnEnd()
	{
		SpecialTagComp?.RemoveTagListenerConfig(SpecialTagListenerHandle);
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.轮滑状态"], OnSpecialTagChanged);
		SpecialTagListener?.EndTask();
		SpecialTagListener = null;
	}

	private bool CheckLinnaiSpecialState(double delta)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		BaseUnifiedStateComponent? unifiedComp = UnifiedComp;
		bool flag = unifiedComp != null && unifiedComp.PositionState == ECharPositionState.Ground;
		BaseUnifiedStateComponent? unifiedComp2 = UnifiedComp;
		bool num = unifiedComp2 != null && unifiedComp2.PositionState == ECharPositionState.Air;
		double num2 = MoveComp?.LastJumpTime ?? 0.0;
		CharacterMoveComponent? moveComp = MoveComp;
		bool flag2 = (moveComp != null && moveComp.IsJump) || Time.Instance.PlayerWorldTime - num2 < 500.0;
		bool flag3 = (num | flag) & flag2;
		CharacterClimbComponent? climbComp = ClimbComp;
		bool flag4 = climbComp != null && climbComp.LastExitClimbType == EExitClimb.蹬墙退出 && Time.Instance.PlayerWorldTime - (double)(ClimbComp?.LastExitClimbTime ?? 0f) < 800.0;
		bool flag5 = num & flag4;
		AkiClient.Game.Aki.Character.BaseCharacter.SClimbState? sClimbState = ClimbComp?.GetClimbState();
		Nullable val = sClimbState?.攀爬状态;
		TEnumAsByte<EClimbState> val2 = TEnumAsByte<EClimbState>.op_Implicit(EClimbState.退出攀爬);
		int num3;
		if (val.HasValue && !(val.GetValueOrDefault() != val2))
		{
			Nullable val3 = sClimbState?.退出攀爬类型;
			TEnumAsByte<EExitClimb> val4 = TEnumAsByte<EExitClimb>.op_Implicit(EExitClimb.反斜登顶);
			num3 = ((val3.HasValue && val3.GetValueOrDefault() == val4) ? 1 : 0);
		}
		else
		{
			num3 = 1;
		}
		bool flag6 = (byte)num3 != 0;
		if (!flag3 & flag6)
		{
			return !flag5;
		}
		return false;
	}

	private void OnSpecialTagChanged(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			ClimbComp?.ResetClimbObjectConfig("FemaleLinnaiSpecial");
		}
		else
		{
			ClimbComp?.ResetClimbObjectConfig("FemaleM");
		}
	}
}
