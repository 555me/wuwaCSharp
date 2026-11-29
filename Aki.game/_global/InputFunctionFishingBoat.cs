using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using UnrealEngine;

public static class InputFunctionFishingBoat
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EFishingSkillType, EConfirmBoxConfigId> NeedConfirmSkillMap = new Dictionary<EFishingSkillType, EConfirmBoxConfigId>
	{
		[EFishingSkillType.传送] = EConfirmBoxConfigId.FishingTeleport,
		[EFishingSkillType.鱼饵] = EConfirmBoxConfigId.FishingBait
	};

	private static EFishingSkillType? GetFishingSkillType(int exploreToolId)
	{
		return (ERouletteExploreId)exploreToolId switch
		{
			ERouletteExploreId.捕鱼诱饵 => (EFishingSkillType?)EFishingSkillType.鱼饵, 
			ERouletteExploreId.捕鱼回城 => EFishingSkillType.传送, 
			ERouletteExploreId.捕鱼驱散幽灵 => EFishingSkillType.驱散幽灵, 
			ERouletteExploreId.捕鱼炸鱼 => EFishingSkillType.炸鱼, 
			_ => null, 
		};
	}

	private static SInputCommand? VisionSkill1Function(float time)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity worldEntity = FishingModel.Instance.GetShipData().GetEntityHandle()?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return null;
		}
		if (!InputFunctionCommon.CanVehicleResponseInput((Entity)(object)worldEntity))
		{
			return null;
		}
		int currentExploreSkillId = RouletteModel.Instance.CurrentExploreSkillId;
		if (currentExploreSkillId == 0)
		{
			return null;
		}
		int num = 0;
		SVisionData visionData = PhantomUtil.GetVisionData(currentExploreSkillId);
		if ((UnrealScriptStructProxy)(object)visionData != (UnrealScriptStructProxy)null && visionData.类型 == TEnumAsByte<EVisionType>.op_Implicit(EVisionType.探索))
		{
			num = visionData.技能ID;
		}
		if (num == 0)
		{
			return null;
		}
		EFishingSkillType? fishingSkillType = GetFishingSkillType(currentExploreSkillId);
		if (!fishingSkillType.HasValue)
		{
			return InputFunctionCommon.CreateSkillCommand((Entity)(object)worldEntity, num);
		}
		CharacterSkillCdComponent component = ((Entity)worldEntity).GetComponent<CharacterSkillCdComponent>();
		if (component != null && ((EntityComponent)component).Valid && component.IsSkillInCd(num))
		{
			FishingController.Instance.ShowFishingSkillTips(fishingSkillType.Value, EFishingSkillCheckResult.SkillInCd);
			return null;
		}
		EFishingSkillCheckResult eFishingSkillCheckResult = FishingController.Instance.CheckFishingSkillCanBegin(fishingSkillType.Value);
		if (eFishingSkillCheckResult != EFishingSkillCheckResult.Usable && eFishingSkillCheckResult != EFishingSkillCheckResult.TempFishingPointLimit)
		{
			FishingController.Instance.ShowFishingSkillTips(fishingSkillType.Value, eFishingSkillCheckResult);
			return null;
		}
		SInputCommand sInputCommand = InputFunctionCommon.CreateSkillCommand((Entity)(object)worldEntity, num);
		if ((UnrealScriptStructProxy)(object)sInputCommand == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		FishingBoatInputComponent component2 = ((Entity)worldEntity).GetComponent<FishingBoatInputComponent>();
		if (eFishingSkillCheckResult == EFishingSkillCheckResult.TempFishingPointLimit)
		{
			component2?.ExecuteSkillWithConfirmBox(num, EConfirmBoxConfigId.FishingBaitLimit, FishingController.Instance.GetFishingSkillCostId());
			return null;
		}
		if (NeedConfirmSkillMap.TryGetValue(fishingSkillType.Value, out var value))
		{
			component2?.ExecuteSkillWithConfirmBox(num, value, FishingController.Instance.GetFishingSkillCostId());
			return null;
		}
		return sInputCommand;
	}

	public static SInputCommand? FishingBoatVisionSkill1OnPress(float time)
	{
		if (Info.Instance.IsInTouch())
		{
			return null;
		}
		return VisionSkill1Function(time);
	}

	public static SInputCommand? FishingBoatVisionSkill1OnRelease(float time)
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

	public static SInputCommand? CreateFishingBoatSprintCommand(int skillId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity worldEntity = FishingModel.Instance.GetShipData().GetEntityHandle()?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return new SInputCommand
			{
				CommandType = TEnumAsByte<ECommandType>.op_Implicit(ECommandType.Skill),
				IntValue = skillId
			};
		}
		FishingBoatPerformComponent component = ((Entity)worldEntity).GetComponent<FishingBoatPerformComponent>();
		if (component == null || !component.CheckCanSprint())
		{
			return null;
		}
		return InputFunctionCommon.CreateSkillCommand((Entity)(object)worldEntity, skillId);
	}
}
