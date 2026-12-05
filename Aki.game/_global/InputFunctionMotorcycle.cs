using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using UnrealEngine;

public static class InputFunctionMotorcycle
{
	[StaticVariableRuleIgnore]
	private static readonly HashSet<int> PullCollectionMutexSkillIds = new HashSet<int> { 10001012, 10001007, 10001013, 10001011 };

	private static SInputCommand? VisionSkill1Function(float time, bool isForce = false)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return null;
		}
		CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
		Entity obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		Entity val = ((obj != null) ? obj.GetComponent<CharacterDriveVehicleComponent>() : null)?.VehicleEntity;
		if (val == null)
		{
			return null;
		}
		BaseTagComponent component = val.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return null;
		}
		InputFunctionCommon.IInputCommandTransformResult inputCommandTransformResult = InputFunctionCommon.CreateInputCommandFromDataTable(((ObjectBase)val).Id, EInputAction.幻象1, EInputState.Press);
		if (inputCommandTransformResult != null)
		{
			return inputCommandTransformResult.Command;
		}
		int num = 0;
		int num2 = 0;
		int? num3 = val.GetComponent<MotorcycleExploreComponent>()?.GetSkillIdByCurrentTarget();
		if (num3.HasValue && num3.Value != 0)
		{
			num = num3.Value;
			num2 = 6004;
		}
		if (num == 0)
		{
			num2 = RouletteModel.Instance.CurrentExploreSkillId;
			SVisionData visionData = PhantomUtil.GetVisionData(num2);
			if ((UnrealScriptStructProxy)(object)visionData != (UnrealScriptStructProxy)null && visionData.类型 == TEnumAsByte<EVisionType>.op_Implicit(EVisionType.探索))
			{
				num = visionData.技能ID;
			}
			if (num == 10001012 && component.HasAnyTag((IEnumerable<int>)new int[4]
			{
				GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中"],
				GameplayTagDefine.EGameplayTagId["载具.摩托.跳跃"],
				GameplayTagDefine.EGameplayTagId["战斗状态.技能限制.禁止声骸展示技能"],
				GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用声骸显像"]
			}))
			{
				return null;
			}
			if (PullCollectionMutexSkillIds.Contains(num) && component.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.摩托车.拉取采集物.技能中"]))
			{
				return null;
			}
		}
		Log.Instance.Info((ELogModule)243, (ELogAuthor)80, "摩托车释放技能", new ReadOnlySpan<(string, object)>(("skillId", (object)num)));
		if (num != 0)
		{
			if (isForce || ExploreSkillFlagModel.Instance.GetExploreSkillFlagEnable((EExploreSkillType)num))
			{
				RouletteModel.Instance.TrySendExploreToolGeneralUseLogData(num2);
				return InputFunctionCommon.CreateSkillCommand(val, num);
			}
			GenericPromptController.Instance.ShowPromptByCode(EMapExploreToolCheckTipId.TempTeleporterPlacementBanned.ToEnumString());
		}
		return null;
	}

	public static SInputCommand? MotorcycleVisionSkill1OnPress(float time)
	{
		if (Info.Instance.IsInTouch())
		{
			return null;
		}
		return VisionSkill1Function(time);
	}

	public static SInputCommand? MotorcycleVisionSkill1OnRelease(float time)
	{
		if (!Info.Instance.IsInTouch())
		{
			return null;
		}
		if (UiBlueprintFunctionLibrary.IsLongPressExploreButton())
		{
			return null;
		}
		return VisionSkill1Function(time);
	}

	public static int? GetVisionSkill1SkillId(bool isForce = false)
	{
		SInputCommand sInputCommand = VisionSkill1Function(0f, isForce);
		if ((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null)
		{
			return sInputCommand.IntValue;
		}
		return null;
	}
}
