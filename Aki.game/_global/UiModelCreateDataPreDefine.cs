using System;
using System.Collections.Generic;

public class UiModelCreateDataPreDefine : IStaticVariableResetter
{
	private static Dictionary<EUiModelUseWay, UiModelCreateData>? uiModelCreateDataPreDefine;

	static UiModelCreateDataPreDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static Dictionary<EUiModelUseWay, UiModelCreateData> GetUiModelCreateDataPreDefine()
	{
		if (uiModelCreateDataPreDefine == null)
		{
			Dictionary<EUiModelUseWay, UiModelCreateData> dictionary = new Dictionary<EUiModelUseWay, UiModelCreateData>();
			dictionary[EUiModelUseWay.RoleInLogin] = new UiModelCreateData(EUiModelType.Role, EUiModelActorType.TsUiSceneRoleActor, EUiModelUseWay.RoleInLogin, new Type[10]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiRoleDataComponent),
				typeof(UiRoleHuluComponent),
				typeof(UiRoleLoadComponent),
				typeof(UiRoleStateMachineComponent),
				typeof(UiModelTagComponent)
			});
			dictionary[EUiModelUseWay.RoleInRoleView] = new UiModelCreateData(EUiModelType.Role, EUiModelActorType.TsUiSceneRoleActor, EUiModelUseWay.RoleInRoleView, new Type[20]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelFadeComponent),
				typeof(UiModelTagComponent),
				typeof(UiRoleDataComponent),
				typeof(UiRoleLoadComponent),
				typeof(UiRoleStateMachineComponent),
				typeof(UiRoleNatureAudioComponent),
				typeof(UiRoleWeaponComponent),
				typeof(UiRoleHuluComponent),
				typeof(UiRoleEyeHighLightComponent),
				typeof(UiRoleHuluLightSequenceComponent),
				typeof(UiRoleBuffComponent),
				typeof(UiRoleMorphComponent),
				typeof(UiRoleOrnamentComponent),
				typeof(UiRoleSpecialCaseComponent)
			});
			dictionary[EUiModelUseWay.WeaponOnRole] = new UiModelCreateData(EUiModelType.Weapon, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.WeaponOnRole, new Type[8]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiWeaponDataComponent),
				typeof(UiWeaponLevelMaterialComponent)
			});
			dictionary[EUiModelUseWay.WeaponInWeaponView] = new UiModelCreateData(EUiModelType.Weapon, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.WeaponInWeaponView, new Type[9]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelRotateComponent),
				typeof(UiWeaponDataComponent),
				typeof(UiWeaponLevelMaterialComponent)
			});
			dictionary[EUiModelUseWay.WeaponWithLoadingIcon] = new UiModelCreateData(EUiModelType.Weapon, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.WeaponWithLoadingIcon, new Type[10]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelRotateComponent),
				typeof(UiWeaponDataComponent),
				typeof(UiWeaponLevelMaterialComponent)
			});
			dictionary[EUiModelUseWay.HuluOnRole] = new UiModelCreateData(EUiModelType.Hulu, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.HuluOnRole, new Type[6]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelRotateComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiHuluSkinDataComponent)
			});
			dictionary[EUiModelUseWay.HuluInSkinView] = new UiModelCreateData(EUiModelType.Hulu, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.HuluInSkinView, new Type[9]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelRotateComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiHuluSkinDataComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnsControllerComponent)
			});
			dictionary[EUiModelUseWay.VisionInHandleBook] = new UiModelCreateData(EUiModelType.Vision, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.VisionInHandleBook, new Type[2]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent)
			});
			dictionary[EUiModelUseWay.VisionInRoleView] = new UiModelCreateData(EUiModelType.Vision, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.VisionInRoleView, new Type[8]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent)
			});
			dictionary[EUiModelUseWay.RoleInRogueView] = new UiModelCreateData(EUiModelType.Role, EUiModelActorType.TsUiSceneRoleActor, EUiModelUseWay.RoleInRogueView, new Type[13]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiRoleDataComponent),
				typeof(UiRoleLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiRoleStateMachineComponent),
				typeof(UiModelTagComponent),
				typeof(UiRoleOrnamentComponent),
				typeof(UiRoleBuffComponent),
				typeof(UiRoleSpecialCaseComponent)
			});
			dictionary[EUiModelUseWay.RoleInDreamLinkView] = new UiModelCreateData(EUiModelType.Role, EUiModelActorType.TsUiSceneRoleActor, EUiModelUseWay.RoleInDreamLinkView, new Type[12]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiRoleLoadComponent),
				typeof(UiRoleDataComponent),
				typeof(UiModelTagComponent),
				typeof(UiRoleOrnamentComponent),
				typeof(UiRoleBuffComponent),
				typeof(UiRoleSpecialCaseComponent)
			});
			dictionary[EUiModelUseWay.WeaponInDreamLinkView] = new UiModelCreateData(EUiModelType.Weapon, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.WeaponInDreamLinkView, new Type[8]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelRotateComponent)
			});
			dictionary[EUiModelUseWay.RoleInSkinView] = new UiModelCreateData(EUiModelType.Role, EUiModelActorType.TsUiSceneRoleActor, EUiModelUseWay.RoleInSkinView, new Type[17]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelRotateComponent),
				typeof(UiRoleWeaponComponent),
				typeof(UiRoleDataComponent),
				typeof(UiRoleStateMachineComponent),
				typeof(UiRoleLoadComponent),
				typeof(UiModelFadeComponent),
				typeof(UiModelTagComponent),
				typeof(UiRoleOrnamentComponent),
				typeof(UiRoleBuffComponent),
				typeof(UiRoleSpecialCaseComponent)
			});
			dictionary[EUiModelUseWay.VisionInLordGymView] = new UiModelCreateData(EUiModelType.Vision, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.VisionInRoleView, new Type[8]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent)
			});
			dictionary[EUiModelUseWay.AdamSmasher] = new UiModelCreateData(EUiModelType.Vision, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.AdamSmasher, new Type[8]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent)
			});
			dictionary[EUiModelUseWay.Dango] = new UiModelCreateData(EUiModelType.Dango, EUiModelActorType.TsUiSceneDangoActor, EUiModelUseWay.Dango, new Type[8]
			{
				typeof(UiModelDataComponent),
				typeof(UiDangoDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiDangoLoadComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelFadeComponent),
				typeof(UiDangoStateMachineComponent),
				typeof(UiModelAnsControllerComponent)
			});
			dictionary[EUiModelUseWay.OddsDango] = new UiModelCreateData(EUiModelType.Dango, EUiModelActorType.TsUiSceneDangoActor, EUiModelUseWay.OddsDango, new Type[11]
			{
				typeof(UiModelDataComponent),
				typeof(UiDangoDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiDangoLoadComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelFadeComponent),
				typeof(UiDangoStateMachineComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiDangoOddsComponent),
				typeof(UiDangoCollisionComponent),
				typeof(UiDangoMaterialChangeComponent)
			});
			dictionary[EUiModelUseWay.AbyssDango] = new UiModelCreateData(EUiModelType.Dango, EUiModelActorType.TsUiSceneDangoActor, EUiModelUseWay.AbyssDango, new Type[8]
			{
				typeof(UiModelDataComponent),
				typeof(UiDangoDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiAbyssDangoLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent)
			});
			dictionary[EUiModelUseWay.BrawlDango] = new UiModelCreateData(EUiModelType.Dango, EUiModelActorType.TsUiSceneDangoActor, EUiModelUseWay.BrawlDango, new Type[8]
			{
				typeof(UiModelDataComponent),
				typeof(UiDangoDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent)
			});
			dictionary[EUiModelUseWay.GliderInSkinView] = new UiModelCreateData(EUiModelType.Glider, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.GliderInSkinView, new Type[8]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent)
			});
			dictionary[EUiModelUseWay.SpecialItemSummonInSkinView] = new UiModelCreateData(EUiModelType.SpecialItemSummon, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.SpecialItemSummonInSkinView, new Type[8]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent)
			});
			dictionary[EUiModelUseWay.MotorInMotorView] = new UiModelCreateData(EUiModelType.Motor, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.MotorInMotorView, new Type[17]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelRotateComponent),
				typeof(UiModelInputDataComponent),
				typeof(UiModelControlRotateComponent),
				typeof(UiModelBuffComponent),
				typeof(UiMotorDataComponent),
				typeof(UiMotorLoadComponent),
				typeof(UiMotorStickerComponent),
				typeof(UiMotorDecorationComponent),
				typeof(UiMotorSoarWingComponent)
			});
			dictionary[EUiModelUseWay.MotorDecorationOnMotor] = new UiModelCreateData(EUiModelType.MotorDecoration, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.MotorDecorationOnMotor, new Type[7]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiDecorationLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelRenderingMaterialComponent)
			});
			dictionary[EUiModelUseWay.MotorSoarWingOnMotor] = new UiModelCreateData(EUiModelType.MotorSoarWing, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.MotorSoarWingOnMotor, new Type[5]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiDecorationLoadComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnsControllerComponent)
			});
			dictionary[EUiModelUseWay.MotorTakeRole] = new UiModelCreateData(EUiModelType.Motor, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.MotorTakeRole, new Type[16]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelRotateComponent),
				typeof(UiModelBuffComponent),
				typeof(UiMotorDataComponent),
				typeof(UiMotorLoadComponent),
				typeof(UiMotorStickerComponent),
				typeof(UiMotorDecorationComponent),
				typeof(UiMotorSoarWingComponent),
				typeof(UiMotorRoleComponent)
			});
			dictionary[EUiModelUseWay.RoleOnMotor] = new UiModelCreateData(EUiModelType.Role, EUiModelActorType.TsUiSceneRoleActor, EUiModelUseWay.RoleOnMotor, new Type[13]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiRoleLoadComponent),
				typeof(UiRoleDataComponent),
				typeof(UiModelTagComponent),
				typeof(UiRoleOrnamentComponent),
				typeof(UiRoleBuffComponent),
				typeof(UiRoleSpecialCaseComponent)
			});
			dictionary[EUiModelUseWay.RoleInEquipBuffItemPreview] = new UiModelCreateData(EUiModelType.Role, EUiModelActorType.TsUiSceneRoleActor, EUiModelUseWay.RoleInEquipBuffItemPreview, new Type[18]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelRotateComponent),
				typeof(UiRoleWeaponComponent),
				typeof(UiRoleDataComponent),
				typeof(UiRoleStateMachineComponent),
				typeof(UiRoleLoadComponent),
				typeof(UiModelFadeComponent),
				typeof(UiRoleBuffPreviewComponent),
				typeof(UiModelTagComponent),
				typeof(UiRoleOrnamentComponent),
				typeof(UiRoleBuffComponent),
				typeof(UiRoleSpecialCaseComponent)
			});
			dictionary[EUiModelUseWay.RoleInFormation] = new UiModelCreateData(EUiModelType.Role, EUiModelActorType.TsUiSceneRoleActor, EUiModelUseWay.RoleInFormation, new Type[16]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiFormationRoleLoadComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiRoleDataComponent),
				typeof(UiFormationRoleDataComponent),
				typeof(UiRoleWeaponComponent),
				typeof(UiModelFadeComponent),
				typeof(UiModelTagComponent),
				typeof(UiRoleOrnamentComponent),
				typeof(UiRoleBuffComponent),
				typeof(UiRoleSpecialCaseComponent)
			});
			dictionary[EUiModelUseWay.OrnamentOnRole] = new UiModelCreateData(EUiModelType.RoleOrnament, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.OrnamentOnRole, new Type[7]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelLoadComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiDecorationLoadComponent)
			});
			dictionary[EUiModelUseWay.MechaInMechaView] = new UiModelCreateData(EUiModelType.Mecha, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.MechaInMechaView, new Type[18]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelExtraBodyComponent),
				typeof(UiModelLoadingIconComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnimationComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelRenderingMaterialComponent),
				typeof(UiModelRotateComponent),
				typeof(UiModelInputDataComponent),
				typeof(UiModelControlRotateComponent),
				typeof(UiModelBuffComponent),
				typeof(UiModelTagComponent),
				typeof(UiMechaDataComponent),
				typeof(UiMechaLoadComponent),
				typeof(UiMechaPartComponent),
				typeof(UiMechaAttachmentComponent),
				typeof(UiMechaStateMachineComponent)
			});
			dictionary[EUiModelUseWay.MechaPartOnMecha] = new UiModelCreateData(EUiModelType.MechaPart, EUiModelActorType.TsSkeletalObserver, EUiModelUseWay.MechaPartOnMecha, new Type[6]
			{
				typeof(UiModelDataComponent),
				typeof(UiModelActorComponent),
				typeof(UiModelExtraBodyComponent),
				typeof(UiModelEffectComponent),
				typeof(UiModelAnsControllerComponent),
				typeof(UiModelRenderingMaterialComponent)
			});
			uiModelCreateDataPreDefine = dictionary;
		}
		return uiModelCreateDataPreDefine;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		uiModelCreateDataPreDefine = null;
	}
}
