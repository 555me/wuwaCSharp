using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.Common.Struct;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Render;
using CSharpScript.Game.World.Define;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Effect;

public class KuroEffectSystem
{
	private enum EEffectContextType : byte
	{
		EEffectContextType_Base,
		EEffectContextType_Skeletal,
		EEffectContextType_Audio,
		EEffectContextType_Ghost
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static Action _003C0_003E__OnTimeScaleChange;

		public static Action _003C1_003E__OnSetNiagaraQuality;

		public static Action<EKuroUI3DState> _003C2_003E__OnGlobalUiSceneStateChanged;

		public static Action<bool> _003C3_003E__OnSetGamePaused;

		public static Func<float, UActorComponent?, USkeletalMeshComponent?, AActor?, UActorComponent?> _003C4_003E__SkeletalMeshSpecOnBodyEffectChange;

		public static Func<UActorComponent?, USkeletalMeshComponent?, AActor?, UActorComponent?> _003C5_003E__SkeletalMeshSpecCreateRenderingComponent;

		public static Action<AActor?, UActorComponent?> _003C6_003E__SkeletalMeshSpecDestroyRenderingComponent;

		public static Func<int, AActor?> _003C7_003E__EffectHandleGetEntityOwnerActor;

		public static Func<int, int> _003C8_003E__EffectHandleGetEntityModelConfigId;

		public static Func<float, FName> _003C9_003E__EffectHandleGetOrAddEffectDynamicGroup;

		public static Func<bool, AActor?, UAkComponent?> _003C10_003E__AudioSystemGetAkComponent;

		public static Action<int, float> _003C11_003E__AudioSystemExecuteActionStop;

		public static Func<string, FTransformDouble, int> _003C12_003E__AudioSystemPostEventTransform;

		public static Func<string, UAkComponent?, int> _003C13_003E__AudioSystemPostEventAkComponent;

		public static Func<int, bool> _003C14_003E__NiagaraSpecIsNeedQualityBias;

		public static Func<int, bool, bool> _003C15_003E__PostProcessSpecIsNeedPostEffect;

		public static Func<int, bool> _003C16_003E__PostProcessSpecIsDisableInUltraSkill;

		public static FActorSystemGetRetVal_ScriptDelegate _003C17_003E__ActorSystemGet;

		public static Func<string, AActor?, bool> _003C18_003E__ActorSystemPut;

		public static Action<AActor?, int> _003C19_003E__EffectSystemSetEffectView;

		public static Func<int, bool> _003C20_003E__EffectSystemCheckIsNetPlayer;

		public static Func<string, bool> _003C21_003E__EffectSystemCheckMobileBlackEffect;

		public static Action<int, AActor?, USkeletalMeshComponent?, UObject?, UEffectModelBase?> _003C22_003E__EffectSpecRegisterBodyEffect;

		public static Action<int, AActor?, USkeletalMeshComponent?, UObject?, UEffectModelBase?> _003C23_003E__EffectSpecUnregisterBodyEffect;

		public static Func<int, UObject?, UKuroCharRenderingComponent?> _003C24_003E__MaterialSpecGetRenderingComponentByContext;

		public static Func<USkeletalMeshComponent?, UKuroCharRenderingComponent?> _003C25_003E__MaterialSpecGetRenderingComponentBySkeletal;

		public static Func<USkeletalMeshComponent?, AActor?> _003C26_003E__MaterialSpecSpawnRenderActor;

		public static Func<AActor?, USkeletalMeshComponent?, UKuroCharRenderingComponent?> _003C27_003E__MaterialSpecGetRenderingComponentByRenderActor;

		public static Func<UKuroCharRenderingComponent?, UKuroMaterialControllerDataAsset?, int> _003C28_003E__MaterialSpecAddMaterialControllerData;

		public static Action<UKuroCharRenderingComponent?, int> _003C29_003E__MaterialSpecRemoveMaterialControllerData;

		public static Action<UKuroCharRenderingComponent?> _003C30_003E__MaterialSpecDestroyRenderingComponent;

		public static Func<UEffectModelAudio?, AActor?, int, int> _003C31_003E__EffectAudioControllerAddPlayEffectAudio;

		public static Func<UEffectModelAudio?, AActor?, int, int, int> _003C32_003E__EffectAudioControllerAddPlayEffectAudioPriority;

		public static Action<int, string> _003C33_003E__EffectAudioControllerOnStopEffectAudio;
	}

	public bool PreviewInitState;

	private bool HasInitialize;

	private readonly OrderedDictionary<int, KuroEffectHandle> EffectHandleMap = new OrderedDictionary<int, KuroEffectHandle>();

	private readonly OrderedDictionary<int, KuroEffectActorHandle> EffectActorHandleMap = new OrderedDictionary<int, KuroEffectActorHandle>();

	private readonly OrderedDictionary<int, KuroEffectNiagaraComponentHandle> EffectNiagaraHandleMap = new OrderedDictionary<int, KuroEffectNiagaraComponentHandle>();

	private readonly Dictionary<int, HashSet<int>> EntityEffectHandleMap = new Dictionary<int, HashSet<int>>();

	private readonly UltraSkillEffectStateWatcher UltraSkillStateWatcher = new UltraSkillEffectStateWatcher();

	private const string MIN_NIAGARA_SIMULATION_TICK_TIME = "0.033";

	private const int CHECK_EFFECT_OWNER_INTERVAL = 60000;

	private const string EFFECT_SPEC_DATA_PATH = "../Config/Client/EffectData/";

	[StaticVariableRuleIgnore]
	public static readonly HashSet<string> MOBILE_EFFECT_BLACK_LIST = new HashSet<string>
	{
		"/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Sc2_FarCloud/DA_Fx_Sc2_FarCloud01.DA_Fx_Sc2_FarCloud01", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Sc2_FarCloud/DA_Fx_Sc2_FarCloud02.DA_Fx_Sc2_FarCloud02", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Sc2_FarCloud/DA_Fx_Sc2_FarCloud03.DA_Fx_Sc2_FarCloud03", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Sc2_FarCloud/DA_Fx_Sc2_FarCloud04.DA_Fx_Sc2_FarCloud04", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Sc2_FarCloud/DA_Fx_Sc2_FarCloud05.DA_Fx_Sc2_FarCloud05", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Sc2_FarCloud/DA_Fx_Sc2_FarCloud06.DA_Fx_Sc2_FarCloud06", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Sc2_FarCloud/DA_Fx_Sc2_FarCloud07.DA_Fx_Sc2_FarCloud07", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Sc2_FarCloud/DA_Fx_Sc2_FarCloud08.DA_Fx_Sc2_FarCloud08", "/Game/Aki/Scene/EffectDataAsset/DA_Base/DA_Fx_Luoye_03.DA_Fx_Luoye_03", "/Game/Aki/Scene/EffectDataAsset/DA_Base/DA_Fx_Sc3_luoye06.DA_Fx_Sc3_luoye06",
		"/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Luoye/DA_Fx_Luoye_06/DA_Fx_Sc3_luoye06_01.DA_Fx_Sc3_luoye06_01", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Fog/DA_Fx_Fog_001.DA_Fx_Fog_001", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Fog/DA_Fx_Fog_001_01.DA_Fx_Fog_001_01", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Fog/DA_Fx_Fog_001_02.DA_Fx_Fog_001_02", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Fog/DA_Fx_Fog_001_03.DA_Fx_Fog_001_03", "/Game/Aki/Scene/EffectDataAsset/DA_Base/DA_Fx_Sc2_MiddleFog.DA_Fx_Sc2_MiddleFog", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Fog/DA_Fx_Sc2_MiddleFog_01.DA_Fx_Sc2_MiddleFog_01", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Fog/DA_Fx_Sc2_MiddleFog_02.DA_Fx_Sc2_MiddleFog_02", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Fog/DA_Fx_Sc2_MiddleFog_03.DA_Fx_Sc2_MiddleFog_03", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Fog/DA_Fx_Sc2_MiddleFog_04.DA_Fx_Sc2_MiddleFog_04",
		"/Game/Aki/Effect/DataAsset/Niagara/Scene/Comnon/Smoke/DA_Fx_SC3_SmokFlow01.DA_Fx_SC3_SmokFlow01", "/Game/Aki/Scene/EffectDataAsset/DA_Base/DA_Fx_Luoye_01.DA_Fx_Luoye_01", "/Game/Aki/Scene/EffectDataAsset/DA_Base/DA_Fx_Luoye_01_bai.DA_Fx_Luoye_01_bai", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Luoye/DA_Fx_Luoye_01/DA_Fx_Luoye_01_01.DA_Fx_Luoye_01_01", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Luoye/DA_Fx_Luoye_01/DA_Fx_Luoye_01_02.DA_Fx_Luoye_01_02", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Luoye/DA_Fx_Luoye_01/DA_Fx_Luoye_01_03.DA_Fx_Luoye_01_03", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Luoye/DA_Fx_Luoye_01/DA_Fx_Luoye_01_bai_01.DA_Fx_Luoye_01_bai_01", "/Game/Aki/Scene/EffectDataAsset/DA_Base/DA_Fx_Luoye_02.DA_Fx_Luoye_02", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Luoye/DA_Fx_Luoye_02/DA_Fx_Luoye_02_1.DA_Fx_Luoye_02_1", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Luoye/DA_Fx_Luoye_02/DA_Fx_Luoye_02_2.DA_Fx_Luoye_02_2",
		"/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Luoye/DA_Fx_Luoye_02/DA_Fx_Luoye_02_3.DA_Fx_Luoye_02_3", "/Game/Aki/Scene/EffectDataAsset/DA_New/DA_Fx_Luoye/DA_Fx_Luoye_02/DA_Fx_Luoye_02_4.DA_Fx_Luoye_02_4", "/Game/Aki/Scene/EffectDataAsset/DA_Base/DA_Fx_Sc3_luoye05_zise.DA_Fx_Sc3_luoye05_zise", "/Game/Aki/Scene/EffectDataAsset/DA_Base/DA_Fx_Sc3_Chuiyan.DA_Fx_Sc3_Chuiyan", "/Game/Aki/Effect/DataAsset/Niagara/Scene/CXS/DA_Fx_SC2_CXS_BambooLeaf.DA_Fx_SC2_CXS_BambooLeaf", "/Game/Aki/Effect/DataAsset/Niagara/Scene/Cluster/Wind/DA_Fx_SC3_Cluster_WindSmoke.DA_Fx_SC3_Cluster_WindSmoke", "/Game/Aki/Effect/DataAsset/Niagara/Scene/CXS/DA_Fx_SC2_CXS_Steam.DA_Fx_SC2_CXS_Steam", "/Game/Aki/Effect/DataAsset/Niagara/Scene/Comnon/Leaf/DA_Fx_Sc2_Leaf01.DA_Fx_Sc2_Leaf01", "/Game/Aki/Effect/DataAsset/Niagara/Scene/Comnon/Leaf/DA_Fx_Sc2_Leaf01_1.DA_Fx_Sc2_Leaf01_1", "/Game/Aki/Effect/DataAsset/Niagara/Scene/Comnon/Leaf/DA_Fx_Sc2_Leaf02.DA_Fx_Sc2_Leaf02",
		"/Game/Aki/Effect/DataAsset/Niagara/Scene/Comnon/Leaf/DA_Fx_Sc2_Leaf03.DA_Fx_Sc2_Leaf03", "/Game/Aki/Effect/DataAsset/Niagara/Scene/Comnon/Leaf/DA_Fx_SC2_Leaf05_1.DA_Fx_SC2_Leaf05_1"
	};

	private readonly TArray<FKuroSceneTeamItem> SceneTeamItems = new TArray<FKuroSceneTeamItem>();

	private readonly List<SpecData> EffectForSpecArray = new List<SpecData>();

	private readonly List<EffectSpecData> EffectForSpecDbCacheArray = new List<EffectSpecData>();

	private float CheckEffectOwnerInterval = 60000f;

	public bool Initialize()
	{
		if (Info.Instance.IsGameRunning())
		{
			UKuroTimerSystemFunctionLibrary.Initialize((UGameInstance)(object)GlobalData.GameInstance);
		}
		EffectHandleMap.Clear();
		EntityEffectHandleMap.Clear();
		if (!InitFEffectSystem())
		{
			return false;
		}
		HasInitialize = true;
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnTimeScaleChange);
		EventSystem.Instance.Add(EEventName.SetNiagaraQuality, (Action)OnSetNiagaraQuality);
		EventSystem.Instance.Add(EEventName.AfterGameSettingsAppliedOnOpenLoading, (Action)OnSetNiagaraQuality);
		EventSystem.Instance.Add<EKuroUI3DState>(EEventName.OnGlobalUiSceneStateChanged, OnGlobalUiSceneStateChanged);
		EventSystem.Instance.Add<bool>(EEventName.OnSetGamePaused, OnSetGamePaused);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoaded);
		UltraSkillStateWatcher.Init();
		return true;
	}

	private bool InitFEffectSystem(bool withEditor = false, bool refresh = false)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected Obj, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected Obj, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected Obj, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected Obj, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected Obj, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected Obj, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected Obj, but got Unknown
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected Obj, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected Obj, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected Obj, but got Unknown
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Expected Obj, but got Unknown
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Expected Obj, but got Unknown
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Expected Obj, but got Unknown
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Expected Obj, but got Unknown
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected Obj, but got Unknown
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Expected Obj, but got Unknown
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Expected Obj, but got Unknown
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Expected Obj, but got Unknown
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Expected Obj, but got Unknown
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Expected Obj, but got Unknown
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Expected Obj, but got Unknown
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Expected Obj, but got Unknown
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Expected Obj, but got Unknown
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Expected Obj, but got Unknown
		UKuroResourceSystemFunctionLibrary.Initialize(GlobalData.World, 1f);
		if (!withEditor)
		{
			CreateEffectSpecMappingWithDb();
		}
		bool flag = !withEditor || refresh || !UKuroEffectSystemFunctionLibrary.HasEffectForSpecData();
		TArray<FKuroEffectSpecData> specDataArray = new TArray<FKuroEffectSpecData>();
		TArray<FKuroEffectSpecChildData> specChildDataArray = new TArray<FKuroEffectSpecChildData>();
		if (flag)
		{
			CreateEffectSpecMappingWithJson(withEditor);
			UpdateFEffectSystemSpecConfig(specDataArray, specChildDataArray, withEditor);
		}
		EffectForSpecArray.Clear();
		EffectForSpecDbCacheArray.Clear();
		if (!UKuroEffectSystemFunctionLibrary.Initialize((UGameInstance)(object)GlobalData.GameInstance, ref specDataArray, ref specChildDataArray, Info.Instance.IsGameRunning(), 0.1f, 0.3f, 0.3f, true, BP_EffectPreview_C.StaticClass(), flag))
		{
			return false;
		}
		UKuroEffectSystemFunctionLibrary.InitStaticGlobalData(EffectEnvironment.Instance.UseLog, Info.Instance.IsInEditorTick(), true);
		FSkeletalMeshSpecOnBodyEffectChangeRetVal val = new FSkeletalMeshSpecOnBodyEffectChangeRetVal();
		val.Bind((Func<float, UActorComponent, USkeletalMeshComponent, AActor, UActorComponent>)SkeletalMeshSpecOnBodyEffectChange);
		FSkeletalMeshSpecCreateRenderCompRetVal val2 = new FSkeletalMeshSpecCreateRenderCompRetVal();
		val2.Bind((Func<UActorComponent, USkeletalMeshComponent, AActor, UActorComponent>)SkeletalMeshSpecCreateRenderingComponent);
		FSkeletalMeshSpecDestroyRenderingComponent val3 = new FSkeletalMeshSpecDestroyRenderingComponent();
		val3.Bind((Action<AActor, UActorComponent>)SkeletalMeshSpecDestroyRenderingComponent);
		FEffectHandleGetEntityOwnerActorRetVal val4 = new FEffectHandleGetEntityOwnerActorRetVal();
		val4.Bind((Func<int, AActor>)EffectHandleGetEntityOwnerActor);
		FEffectHandleGetEntityModelConfigIdRetVal val5 = new FEffectHandleGetEntityModelConfigIdRetVal();
		val5.Bind((Func<int, int>)EffectHandleGetEntityModelConfigId);
		FEffectHandleGetOrAddEffectDynamicGroupRetVal val6 = new FEffectHandleGetOrAddEffectDynamicGroupRetVal();
		val6.Bind((Func<float, FName>)EffectHandleGetOrAddEffectDynamicGroup);
		FAudioSystemGetAkComponentRetVal val7 = new FAudioSystemGetAkComponentRetVal();
		val7.Bind((Func<bool, AActor, UAkComponent>)AudioSystemGetAkComponent);
		FAudioSystemExecuteActionStop val8 = new FAudioSystemExecuteActionStop();
		val8.Bind((Action<int, float>)AudioSystemExecuteActionStop);
		FAudioSystemPostEventTransformRetVal val9 = new FAudioSystemPostEventTransformRetVal();
		val9.Bind((Func<string, FTransformDouble, int>)AudioSystemPostEventTransform);
		FAudioSystemPostEventAkComponentRetVal val10 = new FAudioSystemPostEventAkComponentRetVal();
		val10.Bind((Func<string, UAkComponent, int>)AudioSystemPostEventAkComponent);
		FNiagaraSpecIsNeedQualityBiasRetVal val11 = new FNiagaraSpecIsNeedQualityBiasRetVal();
		val11.Bind((Func<int, bool>)NiagaraSpecIsNeedQualityBias);
		FPostProcessSpecIsNeedPostEffectRetVal val12 = new FPostProcessSpecIsNeedPostEffectRetVal();
		val12.Bind((Func<int, bool, bool>)PostProcessSpecIsNeedPostEffect);
		FPostProcessSpecIsDisableInUltraSkillRetVal val13 = new FPostProcessSpecIsDisableInUltraSkillRetVal();
		val13.Bind((Func<int, bool>)PostProcessSpecIsDisableInUltraSkill);
		FActorSystemGetRetVal val14 = new FActorSystemGetRetVal();
		FActorSystemGetRetVal val15 = val14;
		FActorSystemGetRetVal_ScriptDelegate val16 = _003C_003EO._003C17_003E__ActorSystemGet;
		if (val16 == null)
		{
			FActorSystemGetRetVal_ScriptDelegate val17 = ActorSystemGet;
			_003C_003EO._003C17_003E__ActorSystemGet = val17;
			val16 = val17;
		}
		val15.Bind(val16);
		FActorSystemPutRetVal val18 = new FActorSystemPutRetVal();
		val18.Bind((Func<string, AActor, bool>)ActorSystemPut);
		FEffectSystemSetEffectView val19 = new FEffectSystemSetEffectView();
		val19.Bind((Action<AActor, int>)EffectSystemSetEffectView);
		FEffectSystemCheckIsNetPlayerRetVal val20 = new FEffectSystemCheckIsNetPlayerRetVal();
		val20.Bind((Func<int, bool>)EffectSystemCheckIsNetPlayer);
		FEffectSystemCheckMobileBlackEffectRetVal val21 = new FEffectSystemCheckMobileBlackEffectRetVal();
		val21.Bind((Func<string, bool>)EffectSystemCheckMobileBlackEffect);
		FEffectSpecRegisterBodyEffect val22 = new FEffectSpecRegisterBodyEffect();
		val22.Bind((Action<int, AActor, USkeletalMeshComponent, UObject, UEffectModelBase>)EffectSpecRegisterBodyEffect);
		FEffectSpecUnregisterBodyEffect val23 = new FEffectSpecUnregisterBodyEffect();
		val23.Bind((Action<int, AActor, USkeletalMeshComponent, UObject, UEffectModelBase>)EffectSpecUnregisterBodyEffect);
		FMaterialSpecGetRenderingComponentByContextRetVal val24 = new FMaterialSpecGetRenderingComponentByContextRetVal();
		val24.Bind((Func<int, UObject, UKuroCharRenderingComponent>)MaterialSpecGetRenderingComponentByContext);
		FMaterialSpecGetRenderingComponentBySkeletalRetVal val25 = new FMaterialSpecGetRenderingComponentBySkeletalRetVal();
		val25.Bind((Func<USkeletalMeshComponent, UKuroCharRenderingComponent>)MaterialSpecGetRenderingComponentBySkeletal);
		FMaterialSpecSpawnRenderActorRetVal val26 = new FMaterialSpecSpawnRenderActorRetVal();
		val26.Bind((Func<USkeletalMeshComponent, AActor>)MaterialSpecSpawnRenderActor);
		FMaterialSpecGetRenderingComponentByRenderActorRetVal val27 = new FMaterialSpecGetRenderingComponentByRenderActorRetVal();
		val27.Bind((Func<AActor, USkeletalMeshComponent, UKuroCharRenderingComponent>)MaterialSpecGetRenderingComponentByRenderActor);
		FMaterialSpecAddMaterialControllerDataRetVal val28 = new FMaterialSpecAddMaterialControllerDataRetVal();
		val28.Bind((Func<UKuroCharRenderingComponent, UKuroMaterialControllerDataAsset, int>)MaterialSpecAddMaterialControllerData);
		FMaterialSpecRemoveMaterialControllerData val29 = new FMaterialSpecRemoveMaterialControllerData();
		val29.Bind((Action<UKuroCharRenderingComponent, int>)MaterialSpecRemoveMaterialControllerData);
		FMaterialSpecDestroyRenderingComponent val30 = new FMaterialSpecDestroyRenderingComponent();
		val30.Bind((Action<UKuroCharRenderingComponent>)MaterialSpecDestroyRenderingComponent);
		FEffectAudioControllerAddPlayEffectAudioRetVal val31 = new FEffectAudioControllerAddPlayEffectAudioRetVal();
		val31.Bind((Func<UEffectModelAudio, AActor, int, int>)EffectAudioControllerAddPlayEffectAudio);
		FEffectAudioControllerAddPlayEffectAudioPriorityRetVal val32 = new FEffectAudioControllerAddPlayEffectAudioPriorityRetVal();
		val32.Bind((Func<UEffectModelAudio, AActor, int, int, int>)EffectAudioControllerAddPlayEffectAudioPriority);
		FEffectAudioControllerOnStopEffectAudio val33 = new FEffectAudioControllerOnStopEffectAudio();
		val33.Bind((Action<int, string>)EffectAudioControllerOnStopEffectAudio);
		UKuroEffectSystemFunctionLibrary.RegisterJsFunction(ref val, ref val2, ref val3, ref val4, ref val5, ref val6, ref val7, ref val8, ref val9, ref val10, ref val11, ref val12, ref val13, ref val14, ref val18, ref val19, ref val20, ref val21, ref val22, ref val23, ref val24, ref val25, ref val26, ref val27, ref val28, ref val29, ref val30, ref val31, ref val32, ref val33);
		return true;
	}

	public bool Clear()
	{
		HasInitialize = false;
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoaded);
		EventSystem.Instance.Remove<bool>(EEventName.OnSetGamePaused, OnSetGamePaused);
		EventSystem.Instance.Remove<EKuroUI3DState>(EEventName.OnGlobalUiSceneStateChanged, OnGlobalUiSceneStateChanged);
		EventSystem.Instance.Remove(EEventName.AfterGameSettingsAppliedOnOpenLoading, (Action)OnSetNiagaraQuality);
		EventSystem.Instance.Remove(EEventName.SetNiagaraQuality, (Action)OnSetNiagaraQuality);
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnTimeScaleChange);
		UltraSkillStateWatcher.Clear();
		PreviewInitState = false;
		EffectEnvironment.Instance.GameTimeInSeconds = 0.0;
		foreach (KuroEffectHandle value in EffectHandleMap.Values)
		{
			value.Clear();
		}
		EffectHandleMap.Clear();
		EntityEffectHandleMap.Clear();
		UKuroEffectSystemFunctionLibrary.Clear();
		if (Info.Instance.IsGameRunning())
		{
			UKuroTimerSystemFunctionLibrary.Clear();
			UKuroResourceSystemFunctionLibrary.Clear();
		}
		return true;
	}

	public bool ClearPool()
	{
		UKuroEffectSystemFunctionLibrary.ClearPool(false);
		return true;
	}

	private static void OnGlobalUiSceneStateChanged(EKuroUI3DState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		UKuroEffectSystemFunctionLibrary.OnUiSceneStateChange(state);
	}

	private static void OnSetGamePaused(bool paused)
	{
		UKuroEffectSystemFunctionLibrary.OnTickSystemPausedChange(paused);
	}

	private void OnFormationLoaded()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (SceneTeamItems.Num() == 0)
		{
			SceneTeamItems.AddZeroed(4);
		}
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems();
		for (int i = 0; i < 4; i++)
		{
			if (i < teamNormalRoleItems.Count)
			{
				SceneTeamItem sceneTeamItem = teamNormalRoleItems[i];
				EntityHandle entityHandle = sceneTeamItem.EntityHandle;
				if (sceneTeamItem.IsMyRole() && entityHandle != null)
				{
					SceneTeamItems[i] = new FKuroSceneTeamItem
					{
						EntityId = entityHandle.Id,
						IsMyRole = true
					};
				}
				else
				{
					SceneTeamItems[i] = default;
				}
			}
		}
		UKuroEffectSystemFunctionLibrary.OnPlayerEffectContainerFormationLoaded(ref SceneTeamItems);
	}

	public bool InitializeWithPreview(bool refresh)
	{
		if (Info.Instance.IsGameRunning())
		{
			return true;
		}
		if (!refresh && PreviewInitState)
		{
			return true;
		}
		if (refresh && PreviewInitState && UKuroEffectSystemFunctionLibrary.HasInitialize())
		{
			CreateEffectSpecMappingWithJson(withEditor: true);
			TArray<FKuroEffectSpecData> specDataArray = new TArray<FKuroEffectSpecData>();
			TArray<FKuroEffectSpecChildData> specChildDataArray = new TArray<FKuroEffectSpecChildData>();
			UpdateFEffectSystemSpecConfig(specDataArray, specChildDataArray, withEditor: true);
			UKuroEffectSystemFunctionLibrary.RefreshEffectForSpecData(ref specDataArray, ref specChildDataArray, false);
			return true;
		}
		if (HasInitialize)
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)37, "[特效框架]InitializeWithPreview时 FEffectSystem还未Clear,非法", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		PreviewInitState = true;
		return InitFEffectSystem(withEditor: true, refresh: true);
	}

	private void CreateEffectSpecMappingWithDb()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		EffectForSpecArray.Clear();
		EffectForSpecDbCacheArray.Clear();
		IReadOnlyList<EffectSpecData> configList = ConfigEffectSpecDataGetAll.GetConfigList(false);
		if (configList == null)
		{
			return;
		}
		foreach (EffectSpecData item in configList)
		{
			EffectForSpecDbCacheArray.Add(item);
		}
	}

	private void CreateEffectSpecMappingWithJson(bool withEditor = false)
	{
	}

	private void UpdateFEffectSystemSpecConfig(TArray<FKuroEffectSpecData> specDataArray, TArray<FKuroEffectSpecChildData> specChildDataArray, bool withEditor = false)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		if (withEditor)
		{
			foreach (SpecData item in EffectForSpecArray)
			{
				FKuroEffectSpecData val = new FKuroEffectSpecData
				{
					Id = item.Id,
					SpecType = item.SpecType,
					EffectRegularType = (byte)item.EffectRegularType,
					LifeTime = item.LifeTime
				};
				specDataArray.Add(val);
				if (item.Children.Count > 0)
				{
					FKuroEffectSpecChildData val2 = new FKuroEffectSpecChildData();
					val2.Id = item.Id;
					foreach (int child in item.Children)
					{
						val2.Children.Add(child);
					}
					specChildDataArray.Add(val2);
				}
			}
			return;
		}
		foreach (EffectSpecData item2 in EffectForSpecDbCacheArray)
		{
			EffectSpecData current3 = item2;
			FKuroEffectSpecData val3 = new FKuroEffectSpecData
			{
				Id = current3.Id,
				SpecType = (byte)current3.SpecType,
				EffectRegularType = (byte)current3.EffectRegularType,
				LifeTime = current3.LifeTime
			};
			specDataArray.Add(val3);
			if (current3.ChildrenLength <= 0)
			{
				continue;
			}
			FKuroEffectSpecChildData val4 = new FKuroEffectSpecChildData();
			val4.Id = current3.Id;
			foreach (int item3 in current3.ChildrenIter())
			{
				val4.Children.Add(item3);
			}
			specChildDataArray.Add(val4);
		}
	}

	public void Tick(float delta)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		CheckEffectOwnerInterval -= delta;
		if (!(CheckEffectOwnerInterval < 0f))
		{
			return;
		}
		CheckEffectOwnerInterval = 60000f;
		PoolArray<KuroEffectHandle> val = PoolArrayExtensions.ToPoolArray<KuroEffectHandle>((IEnumerable<KuroEffectHandle>)EffectHandleMap.Values);
		try
		{
			PoolArrayEnumerator<KuroEffectHandle> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					KuroEffectHandle current = enumerator.Current;
					if (current.IsLoop && !current.CheckOwner())
					{
						StopEffectById(current.Id, "CheckOwner Failed", immediately: true);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		finally
		{
			((IDisposable)val/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private static void OnTimeScaleChange()
	{
		UKuroEffectSystemFunctionLibrary.OnGlobalTimeScaleChange();
	}

	private static void OpenNiagaraDownSampling()
	{
		Log.Instance.Info((ELogModule)79, (ELogAuthor)37, "Open Niagara Down Sampling", default(ReadOnlySpan<(string, object)>));
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Kuro.Niagara.SystemSimulation.TickDeltaTime 0.033", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Kuro.Niagara.SystemSimulation.SpawnAlignment 0", (APlayerController)null);
	}

	private static void CloseNiagaraDownSampling()
	{
		Log.Instance.Info((ELogModule)79, (ELogAuthor)37, "Close Niagara Down Sampling", default(ReadOnlySpan<(string, object)>));
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Kuro.Niagara.SystemSimulation.TickDeltaTime -1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "Kuro.Niagara.SystemSimulation.SpawnAlignment 0", (APlayerController)null);
	}

	private static void OnSetNiagaraQuality()
	{
		if (Info.Instance.IsMobilePlatform())
		{
			OpenNiagaraDownSampling();
			return;
		}
		int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.NIAGARAQUALITY);
		if (!currentValue.HasValue)
		{
			return;
		}
		if (!Info.Instance.IsPcPlatform())
		{
			if (currentValue < 2)
			{
				OpenNiagaraDownSampling();
			}
			else
			{
				CloseNiagaraDownSampling();
			}
		}
		else if (currentValue < 1)
		{
			OpenNiagaraDownSampling();
		}
		else
		{
			CloseNiagaraDownSampling();
		}
	}

	public int SpawnEffectWithActor(UObject worldContext, AActor? actor, string path, string reason, bool autoPlay = true, EffectContext? context = null, bool isExternalActor = true, EEffectType effectType = EEffectType.Scene)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		FKuroEffectContext val = CreateFEffectContext(context);
		FKuroEffectContext val2 = val ?? new FKuroEffectContext();
		int num = UKuroEffectSystemFunctionLibrary.SpawnEffectWithActor(worldContext, actor, path, reason, ref val2, autoPlay, isExternalActor, (byte)effectType);
		if (!IsValid(num))
		{
			return 0;
		}
		if (EffectHandleMap.ContainsKey(num))
		{
			Log.Instance.Warn((ELogModule)79, (ELogAuthor)37, "[特效框架]SpawnEffectWithActor 生成了一个已经存在的effectId", new ReadOnlySpan<(string, object)>(("id", (object)num)));
			return 0;
		}
		KuroEffectHandle kuroEffectHandle = new KuroEffectHandle();
		kuroEffectHandle.Init(context);
		EffectHandleMap.Add(num, kuroEffectHandle);
		AddEntityEffectHandle(num, kuroEffectHandle);
		kuroEffectHandle.OnAfterSpawn(num);
		return num;
	}

	public void RemoveKuroEffectHandle(int effectId)
	{
		if (EffectHandleMap.Remove(effectId, out KuroEffectHandle value))
		{
			RemoveEntityEffectHandle(effectId, value);
			value.Clear(unbind: true);
			EffectActorHandleMap.Remove(effectId);
			EffectNiagaraHandleMap.Remove(effectId);
		}
	}

	private void AddEntityEffectHandle(int effectId, KuroEffectHandle effectHandle)
	{
		int ownerEntityId = effectHandle.OwnerEntityId;
		if (ownerEntityId != 0)
		{
			if (!EntityEffectHandleMap.TryGetValue(ownerEntityId, out HashSet<int> value))
			{
				value = new HashSet<int>();
				EntityEffectHandleMap.Add(ownerEntityId, value);
			}
			value.Add(effectId);
		}
	}

	private void RemoveEntityEffectHandle(int effectId, KuroEffectHandle effectHandle)
	{
		int ownerEntityId = effectHandle.OwnerEntityId;
		if (ownerEntityId != 0 && EntityEffectHandleMap.TryGetValue(ownerEntityId, out HashSet<int> value))
		{
			value.Remove(effectId);
			if (value.Count == 0)
			{
				EntityEffectHandleMap.Remove(ownerEntityId);
			}
		}
	}

	public IReadOnlyCollection<int>? GetEffectHandlesFromEntity(int entityId)
	{
		if (!EntityEffectHandleMap.TryGetValue(entityId, out HashSet<int> value))
		{
			return null;
		}
		return value;
	}

	public int GetEffectLruCount(string path)
	{
		return UKuroEffectSystemFunctionLibrary.GetEffectLruCount(path);
	}

	public int GetEffectLruCapacity()
	{
		return UKuroEffectSystemFunctionLibrary.GetEffectLruCapacity();
	}

	public void SetEffectLruCapacity(int capacity)
	{
		UKuroEffectSystemFunctionLibrary.SetEffectLruCapacity(capacity);
	}

	public int GetEffectLruSize()
	{
		return UKuroEffectSystemFunctionLibrary.GetEffectLruSize();
	}

	public int SpawnUnloopedEffect(UObject? worldContext, in Nullable transform, string? path, string reason, EffectContext? context = null, EEffectType effectType = EEffectType.Scene, Action<int>? beforeInitCallback = null, Action<ELoadEffectResult, int>? callback = null, Action<int>? beforePlayCallback = null, bool prepare = false, bool forceCreateActor = false)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		if (!HasInitialize)
		{
			return 0;
		}
		if (path == null)
		{
			return 0;
		}
		KuroEffectHandle kuroEffectHandle = new KuroEffectHandle();
		kuroEffectHandle.Init(context, beforeInitCallback, callback, beforePlayCallback);
		FKuroEffectContext val = CreateFEffectContext(context);
		FKuroEffectBeforeInitCallback beforeInitDelegate = null;
		if (beforeInitCallback != null)
		{
			beforeInitDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectBeforeInitCallback>((Delegate)new Action<int>(kuroEffectHandle.OnBeforeInitCallback));
		}
		FKuroEffectInitCallback initDelegate = null;
		if (callback != null)
		{
			initDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectInitCallback>((Delegate)new Action<byte, int>(kuroEffectHandle.OnEffectInitCallback));
		}
		FKuroEffectBeforePlayCallback beforePlayDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectBeforePlayCallback>((Delegate)new Action<int>(kuroEffectHandle.OnBeforePlayCallback));
		FKuroEffectOnClearCallback clearDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectOnClearCallback>((Delegate)new Action(kuroEffectHandle.OnInitCallbackClear));
		kuroEffectHandle.OnSpawnDelegatesRegistered(beforeInitDelegate, initDelegate, beforePlayDelegate, clearDelegate);
		int num;
		switch (val.ContextType)
		{
		case 1:
		{
			FTransformDouble val2 = transform ?? new FTransformDouble();
			FKuroSkeletalMeshEffectContext val4 = (FKuroSkeletalMeshEffectContext)val;
			num = UKuroEffectSystemFunctionLibrary.SpawnUnloopedEffectFromSkeletalContext(worldContext, ref val2, path, reason, ref val4, ref beforeInitDelegate, ref initDelegate, ref beforePlayDelegate, ref clearDelegate, (byte)effectType, prepare, forceCreateActor);
			break;
		}
		case 2:
		{
			FTransformDouble val2 = transform ?? new FTransformDouble();
			FKuroEffectAudioContext val3 = (FKuroEffectAudioContext)val;
			num = UKuroEffectSystemFunctionLibrary.SpawnUnloopedEffectFromAudioContext(worldContext, ref val2, path, reason, ref val3, ref beforeInitDelegate, ref initDelegate, ref beforePlayDelegate, ref clearDelegate, (byte)effectType, prepare, forceCreateActor);
			break;
		}
		case 3:
		{
			FTransformDouble val2 = transform ?? new FTransformDouble();
			FKuroEffectRuntimeGhostEffectContext val5 = (FKuroEffectRuntimeGhostEffectContext)val;
			num = UKuroEffectSystemFunctionLibrary.SpawnUnloopedEffectFromGhostContext(worldContext, ref val2, path, reason, ref val5, ref beforeInitDelegate, ref initDelegate, ref beforePlayDelegate, ref clearDelegate, (byte)effectType, prepare, forceCreateActor);
			break;
		}
		default:
		{
			FTransformDouble val2 = transform ?? new FTransformDouble();
			num = UKuroEffectSystemFunctionLibrary.SpawnUnloopedEffect(worldContext, ref val2, path, reason, ref val, ref beforeInitDelegate, ref initDelegate, ref beforePlayDelegate, ref clearDelegate, (byte)effectType, prepare, forceCreateActor);
			break;
		}
		}
		int num2 = num;
		if (!IsValid(num2))
		{
			return 0;
		}
		if (!EffectHandleMap.TryAdd(num2, kuroEffectHandle))
		{
			Log.Instance.Warn((ELogModule)79, (ELogAuthor)37, "[特效框架]SpawnUnloopedEffect 生成了一个已经存在的effectId", new ReadOnlySpan<(string, object)>(("id", (object)num2)));
			return 0;
		}
		AddEntityEffectHandle(num2, kuroEffectHandle);
		kuroEffectHandle.OnAfterSpawn(num2);
		return num2;
	}

	public int SpawnEffect(UObject? worldContext, in Nullable transform, string? path, string reason, EffectContext? context = null, EEffectType effectType = EEffectType.Scene, Action<int>? beforeInitCallback = null, Action<ELoadEffectResult, int>? callback = null, Action<int>? beforePlayCallback = null, bool prepare = false, bool forceCreateActor = false)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		if (!HasInitialize)
		{
			return 0;
		}
		if (path == null)
		{
			return 0;
		}
		KuroEffectHandle kuroEffectHandle = new KuroEffectHandle();
		kuroEffectHandle.Init(context, beforeInitCallback, callback, beforePlayCallback);
		FKuroEffectContext val = CreateFEffectContext(context);
		FKuroEffectBeforeInitCallback beforeInitDelegate = null;
		if (beforeInitCallback != null)
		{
			beforeInitDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectBeforeInitCallback>((Delegate)new Action<int>(kuroEffectHandle.OnBeforeInitCallback));
		}
		FKuroEffectInitCallback initDelegate = null;
		if (callback != null)
		{
			initDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectInitCallback>((Delegate)new Action<byte, int>(kuroEffectHandle.OnEffectInitCallback));
		}
		FKuroEffectBeforePlayCallback beforePlayDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectBeforePlayCallback>((Delegate)new Action<int>(kuroEffectHandle.OnBeforePlayCallback));
		FKuroEffectOnClearCallback clearDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectOnClearCallback>((Delegate)new Action(kuroEffectHandle.OnInitCallbackClear));
		kuroEffectHandle.OnSpawnDelegatesRegistered(beforeInitDelegate, initDelegate, beforePlayDelegate, clearDelegate);
		int num;
		switch (val.ContextType)
		{
		case 1:
		{
			FTransformDouble val2 = transform ?? new FTransformDouble();
			FKuroSkeletalMeshEffectContext val4 = (FKuroSkeletalMeshEffectContext)val;
			num = UKuroEffectSystemFunctionLibrary.SpawnEffectFromSkeletalContext(worldContext, ref val2, path, reason, ref val4, ref beforeInitDelegate, ref initDelegate, ref beforePlayDelegate, ref clearDelegate, (byte)effectType, prepare, forceCreateActor);
			break;
		}
		case 2:
		{
			FTransformDouble val2 = transform ?? new FTransformDouble();
			FKuroEffectAudioContext val3 = (FKuroEffectAudioContext)val;
			num = UKuroEffectSystemFunctionLibrary.SpawnEffectFromAudioContext(worldContext, ref val2, path, reason, ref val3, ref beforeInitDelegate, ref initDelegate, ref beforePlayDelegate, ref clearDelegate, (byte)effectType, prepare, forceCreateActor);
			break;
		}
		case 3:
		{
			FTransformDouble val2 = transform ?? new FTransformDouble();
			FKuroEffectRuntimeGhostEffectContext val5 = (FKuroEffectRuntimeGhostEffectContext)val;
			num = UKuroEffectSystemFunctionLibrary.SpawnEffectFromGhostContext(worldContext, ref val2, path, reason, ref val5, ref beforeInitDelegate, ref initDelegate, ref beforePlayDelegate, ref clearDelegate, (byte)effectType, prepare, forceCreateActor);
			break;
		}
		default:
		{
			FTransformDouble val2 = transform ?? new FTransformDouble();
			num = UKuroEffectSystemFunctionLibrary.SpawnEffect(worldContext, ref val2, path, reason, ref val, ref beforeInitDelegate, ref initDelegate, ref beforePlayDelegate, ref clearDelegate, (byte)effectType, prepare, forceCreateActor);
			break;
		}
		}
		int num2 = num;
		if (!IsValid(num2))
		{
			return 0;
		}
		if (!EffectHandleMap.TryAdd(num2, kuroEffectHandle))
		{
			Log.Instance.Warn((ELogModule)79, (ELogAuthor)37, "[特效框架]SpawnEffect 生成了一个已经存在的effectId", new ReadOnlySpan<(string, object)>(("id", (object)num2)));
			return 0;
		}
		AddEntityEffectHandle(num2, kuroEffectHandle);
		kuroEffectHandle.OnAfterSpawn(num2);
		return num2;
	}

	public void DynamicRegisterSpawnCallback(int effectId, Action<ELoadEffectResult, int> callback)
	{
		if (HasInitialize && EffectHandleMap.TryGetValue(effectId, out KuroEffectHandle value))
		{
			value.RegisterDynamicEffectInitCallback(callback);
		}
	}

	public void AddFinishCallback(int effectId, Action<int> callback)
	{
		if (HasInitialize && EffectHandleMap.TryGetValue(effectId, out KuroEffectHandle value))
		{
			value.AddFinishCallback(callback);
		}
	}

	public void RemoveFinishCallback(int effectId, Action<int> callback)
	{
		if (HasInitialize && EffectHandleMap.TryGetValue(effectId, out KuroEffectHandle value))
		{
			value.RemoveFinishCallback(callback);
		}
	}

	public void ForceCheckPendingInit(int handle)
	{
		UKuroEffectSystemFunctionLibrary.ForceCheckPendingInit(handle);
	}

	public void SetEffectHidden(int handle, bool bHidden, string? reason = null, bool isLogic = false)
	{
		UKuroEffectSystemFunctionLibrary.SetEffectHidden(handle, bHidden, reason ?? string.Empty, isLogic);
	}

	public bool StopEffectById(int handle, string reason, bool immediately, bool? destroyActor = null)
	{
		return UKuroEffectSystemFunctionLibrary.StopEffectById(handle, reason, immediately, destroyActor == true);
	}

	public bool IsValid(int id)
	{
		return UKuroEffectSystemFunctionLibrary.IsEffectValid(id);
	}

	public OneOf<KuroEffectActorHandle, AActor> GetEffectActor(int id)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (id == 0)
		{
			return default;
		}
		if (UKuroEffectSystemFunctionLibrary.IsEffectActorValid(id))
		{
			AActor sureEffectActor = GetSureEffectActor(id);
			if (sureEffectActor == null)
			{
				return default;
			}
			return OneOf<KuroEffectActorHandle, AActor>.op_Implicit(sureEffectActor);
		}
		if (EffectActorHandleMap.TryGetValue(id, out KuroEffectActorHandle value))
		{
			return OneOf<KuroEffectActorHandle, AActor>.op_Implicit(value);
		}
		KuroEffectActorHandle kuroEffectActorHandle = new KuroEffectActorHandle(id);
		EffectActorHandleMap.Add(id, kuroEffectActorHandle);
		return OneOf<KuroEffectActorHandle, AActor>.op_Implicit(kuroEffectActorHandle);
	}

	public AActor? GetSureEffectActor(int id)
	{
		return UKuroEffectSystemFunctionLibrary.GetSureEffectActor(id);
	}

	public OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> GetNiagaraComponent(int id)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (id == 0)
		{
			return default;
		}
		OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> result = default;
		if (!UKuroEffectSystemFunctionLibrary.HasNiagaraComponentHandle(id))
		{
			result = OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent>.op_Implicit(GetSureNiagaraComponent(id));
		}
		if (!result.HasValue)
		{
			if (EffectNiagaraHandleMap.TryGetValue(id, out KuroEffectNiagaraComponentHandle value))
			{
				return OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent>.op_Implicit(value);
			}
			KuroEffectNiagaraComponentHandle kuroEffectNiagaraComponentHandle = new KuroEffectNiagaraComponentHandle(id);
			EffectNiagaraHandleMap.Add(id, kuroEffectNiagaraComponentHandle);
			result = OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent>.op_Implicit(kuroEffectNiagaraComponentHandle);
		}
		return result;
	}

	public UNiagaraComponent? GetSureNiagaraComponent(int id)
	{
		return UKuroEffectSystemFunctionLibrary.GetSureNiagaraComponent(id);
	}

	public void ReplayEffect(int id, string reason, in Nullable transform)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble val = transform ?? new FTransformDouble();
		UKuroEffectSystemFunctionLibrary.ReplayEffect(id, reason, ref val, transform.HasValue);
	}

	public bool IsPlaying(int id)
	{
		return UKuroEffectSystemFunctionLibrary.IsPlaying(id);
	}

	public void SetHandleLifeCycle(int id, float time)
	{
		UKuroEffectSystemFunctionLibrary.SetHandleLifeCycle(id, time);
	}

	public void SetTimeScale(int id, float timeScale, bool ignoreGlobalTimeScale = false)
	{
		UKuroEffectSystemFunctionLibrary.SetTimeScale(id, timeScale, ignoreGlobalTimeScale);
	}

	public void SetAdditionTimeScale(int sourceType, int id, float timeScale)
	{
		UKuroEffectSystemFunctionLibrary.SetAdditionTimeScale(sourceType, id, timeScale);
	}

	public void SetAdditionTimeScaleEnable(int sourceType, bool enable)
	{
		UKuroEffectSystemFunctionLibrary.SetAdditionTimeScaleEnable(sourceType, enable);
	}

	public bool GetAdditionTimeScaleEnable(int sourceType)
	{
		return UKuroEffectSystemFunctionLibrary.GetAdditionTimeScaleEnable(sourceType);
	}

	public void FreezeHandle(int id, bool freeze, bool force = false)
	{
		UKuroEffectSystemFunctionLibrary.FreezeHandle(id, freeze, force);
	}

	public bool IsHandleFreeze(int id)
	{
		return UKuroEffectSystemFunctionLibrary.IsHandleFreeze(id);
	}

	public bool HandleSeekToTime(int id, float time, bool autoLoop, bool force = false)
	{
		return UKuroEffectSystemFunctionLibrary.HandleSeekToTime(id, time, autoLoop, force);
	}

	public void HandleSeekToTimeWithProcess(int id, float time, bool seekContinue = false, float delta = -1f)
	{
		UKuroEffectSystemFunctionLibrary.HandleSeekToTimeWithProcess(id, time, seekContinue, delta);
	}

	public float GetSeekToTargetTime(int id)
	{
		return UKuroEffectSystemFunctionLibrary.GetSeekToTargetTime(id);
	}

	public void SetEffectNotRecord(int id, bool notRecord = true)
	{
		if (EffectHandleMap.TryGetValue(id, out KuroEffectHandle value))
		{
			value.SetNotRecord(notRecord);
		}
	}

	public string GetPath(int id)
	{
		return UKuroEffectSystemFunctionLibrary.GetPath(id);
	}

	public void SetEffectDataByNiagaraParam(int id, SNiagaraParam niagaraParam, bool resetPassTime)
	{
		if (IsValid(id))
		{
			if (UKuroEffectSystemFunctionLibrary.GetEffectModel(id) is EffectModelNiagara effectModelNiagara)
			{
				((UEffectModelNiagara)effectModelNiagara).FloatParameters = niagaraParam.FloatParameters;
				((UEffectModelNiagara)effectModelNiagara).VectorParameters = niagaraParam.VectorParameters;
				((UEffectModelNiagara)effectModelNiagara).ColorParameters = niagaraParam.ColorParameters;
			}
			UKuroEffectSystemFunctionLibrary.SetThreeStageTime(id, niagaraParam.StartTime, niagaraParam.LoopTime, niagaraParam.EndTime, resetPassTime);
		}
	}

	public void SetEffectParameterNiagara(int id, EffectParameterNiagara? parameter)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		if (parameter != null)
		{
			FKuroEffectNiagaraParametersStruct parameters = new FKuroEffectNiagaraParametersStruct();
			parameter.ToKuroEffectParameterNiagara(parameters);
			UKuroEffectSystemFunctionLibrary.SetEffectParameterNiagara(id, ref parameters);
		}
	}

	public void SetEffectDataFloatConstParam(int id, in FName paramName, float value)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UKuroEffectSystemFunctionLibrary.SetEffectDataFloatConstParam(id, paramName, value);
	}

	public void SetEffectExtraState(int effectId, int extraState)
	{
		UKuroEffectSystemFunctionLibrary.SetEffectExtraState(effectId, extraState);
	}

	public void SetEffectIgnoreVisibilityOptimize(int effectId, bool ignore)
	{
		UKuroEffectSystemFunctionLibrary.SetEffectIgnoreVisibilityOptimize(effectId, ignore);
	}

	public void SetEffectStoppingTime(int effectId, bool stoppingTime, EEffectStoppingTimeSource source = EEffectStoppingTimeSource.ScenePaused)
	{
		UKuroEffectSystemFunctionLibrary.SetEffectStoppingTime(effectId, stoppingTime, (int)source);
	}

	public void SetEffectStoppingTimeFromEntity(int entityId, bool stoppingTime, EEffectStoppingTimeSource source = EEffectStoppingTimeSource.ScenePaused)
	{
		UKuroEffectSystemFunctionLibrary.SetEffectStoppingTimeFromEntity(entityId, stoppingTime, (int)source);
	}

	public void SetEntityUltraSkillState(int entityId, bool inUltraSkill)
	{
		UKuroEffectSystemFunctionLibrary.SetEntityUltraSkillState(entityId, inUltraSkill);
	}

	public bool IsEntityInUltraSkill(int entityId)
	{
		return UKuroEffectSystemFunctionLibrary.IsEntityInUltraSkill(entityId);
	}

	public void ClearUltraSkillState()
	{
		UKuroEffectSystemFunctionLibrary.ClearUltraSkillState();
	}

	public float GlobalStoppingPlayTime(EEffectStoppingTimeSource source = EEffectStoppingTimeSource.ScenePaused)
	{
		return UKuroEffectSystemFunctionLibrary.GlobalStoppingPlayTime((int)source);
	}

	public bool GlobalStoppingTime(EEffectStoppingTimeSource source = EEffectStoppingTimeSource.ScenePaused)
	{
		return UKuroEffectSystemFunctionLibrary.GlobalStoppingTime((int)source);
	}

	public void SetGlobalStoppingTime(bool stoppingTime, float playTime, EEffectStoppingTimeSource source = EEffectStoppingTimeSource.ScenePaused)
	{
		UKuroEffectSystemFunctionLibrary.SetGlobalStoppingTime(stoppingTime, playTime, (int)source);
	}

	public void AttachToEffectSkeletalMesh(int id, AActor attachActor, in Nullable socketName, EAttachmentRule transformRule)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UKuroEffectSystemFunctionLibrary.AttachToEffectSkeletalMesh(id, attachActor, socketName ?? FName.NAME_None, transformRule);
	}

	public void AttachSkeletalMesh(int id, SkeletalMeshEffectContext context)
	{
		FKuroEffectContext val = CreateFEffectContext(context);
		FKuroSkeletalMeshEffectContext val2 = (FKuroSkeletalMeshEffectContext)(object)((val is FKuroSkeletalMeshEffectContext) ? val : null);
		UKuroEffectSystemFunctionLibrary.AttachSkeletalMesh(id, ref val2);
	}

	private static FKuroEffectContext CreateFEffectContext(EffectContext? context)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		FKuroEffectContext val = null;
		if (context is EffectRuntimeGhostEffectContext)
		{
			val = (FKuroEffectContext)new FKuroEffectRuntimeGhostEffectContext();
			val.ContextType = 3;
		}
		else if (context is EffectAudioContext)
		{
			val = (FKuroEffectContext)new FKuroEffectAudioContext();
			val.ContextType = 2;
		}
		else if (context is SkeletalMeshEffectContext)
		{
			val = (FKuroEffectContext)new FKuroSkeletalMeshEffectContext();
			val.ContextType = 1;
		}
		else if (context != null)
		{
			val = new FKuroEffectContext();
			val.ContextType = 0;
		}
		if ((UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null)
		{
			context.ToKuroEffectContext(val);
		}
		else
		{
			val = new FKuroEffectContext();
			val.ContextType = 0;
		}
		return val;
	}

	public void CollectMaterialFloatCurve(int id, in FName key, FKuroCurveFloat value)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UKuroEffectSystemFunctionLibrary.CollectMaterialFloatCurve(id, key, ref value);
	}

	public void CollectMaterialVectorCurve(int id, in FName key, FKuroCurveVector value)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UKuroEffectSystemFunctionLibrary.CollectMaterialVectorCurve(id, key, ref value);
	}

	public void CollectMaterialLinearColorCurve(int id, in FName key, FKuroCurveLinearColor value)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UKuroEffectSystemFunctionLibrary.CollectMaterialLinearColorCurve(id, key, ref value);
	}

	public UEffectModelBase? GetEffectModel(int id)
	{
		return UKuroEffectSystemFunctionLibrary.GetEffectModel(id);
	}

	public float GetTotalPassTime(int id)
	{
		return UKuroEffectSystemFunctionLibrary.GetTotalPassTime(id);
	}

	public float GetPassTime(int id)
	{
		return UKuroEffectSystemFunctionLibrary.GetPassTime(id);
	}

	public bool GetHideOnBurstSkill(int id)
	{
		UEffectModelBase effectModel = GetEffectModel(id);
		if (effectModel == null)
		{
			return false;
		}
		return effectModel.HideOnBurstSkill;
	}

	public void RegisterCustomCheckOwnerFunc(int id, Func<int, bool> func)
	{
		if (EffectHandleMap.TryGetValue(id, out KuroEffectHandle value))
		{
			value.OnCustomCheckOwner = func;
		}
	}

	public void SetEffectQualityLevel(int id, int qualityLevel)
	{
		UKuroEffectSystemFunctionLibrary.SetEffectQualityLevel(id, qualityLevel);
	}

	public void TickHandleInEditor(int id, float delta)
	{
		UKuroEffectSystemFunctionLibrary.TickHandleInEditor(id, delta);
		if (!Info.Instance.IsGameRunning() && EffectHandleMap.TryGetValue(id, out KuroEffectHandle value) && value.IsLoop && !value.CheckOwner() && GetSureEffectActor(value.Id) is BP_EffectPreview_C)
		{
			StopEffectById(value.Id, "TickInEditor CheckOwner Failed", immediately: true);
		}
	}

	public float GetLastPlayTime(int id)
	{
		return UKuroEffectSystemFunctionLibrary.GetLastPlayTime(id);
	}

	public float GetLastStopTime(int id)
	{
		return UKuroEffectSystemFunctionLibrary.GetLastStopTime(id);
	}

	public void UpdateBodyEffect(int id, float opacity, bool visible, bool castShadow)
	{
		UKuroEffectSystemFunctionLibrary.UpdateBodyEffect(id, opacity, visible, castShadow);
	}

	public void DebugUpdate(int id, bool dDebugUpdate)
	{
		UKuroEffectSystemFunctionLibrary.DebugUpdate(id, dDebugUpdate);
	}

	public int GetEffectCount()
	{
		return UKuroEffectSystemFunctionLibrary.GetEffectCount();
	}

	public int GetActiveEffectCount()
	{
		return UKuroEffectSystemFunctionLibrary.GetActiveEffectCount();
	}

	public void DebugPrintAllErrorEffects()
	{
		UKuroEffectSystemFunctionLibrary.DebugPrintAllErrorEffects();
	}

	public void DebugPrintCurrentImportanceEffects()
	{
		UKuroEffectSystemFunctionLibrary.DebugPrintCurrentImportanceEffects();
	}

	public void DebugPrintEffect()
	{
		UKuroEffectSystemFunctionLibrary.DebugPrintEffect();
	}

	public int GetPlayerEffectLruSize(int pos)
	{
		return UKuroEffectSystemFunctionLibrary.GetPlayerEffectLruSize(pos);
	}

	public void SetEffectStartRecording(Vector tempVector, Vector centerLocation, float recordDistSquared, Action<int, AActor> onEffectRecorded)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		foreach (KuroEffectHandle value in EffectHandleMap.Values)
		{
			if (!value.IsDone())
			{
				continue;
			}
			UEffectModelBase effectModel = GetEffectModel(value.Id);
			if (effectModel == null || !((UnrealObject)effectModel).IsValid())
			{
				continue;
			}
			bool flag = false;
			if (flag)
			{
				Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, "Try ", new ReadOnlySpan<(string, object)>(("effectModel", (object)effectModel)));
			}
			if (value.GetNotRecord())
			{
				if (flag)
				{
					Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, "Continue1  ", new ReadOnlySpan<(string, object)>(("handle.GetIsAnimEffect()", (object)value.GetNotRecord())));
				}
				continue;
			}
			AActor sureEffectActor = GetSureEffectActor(value.Id);
			if (sureEffectActor == null)
			{
				continue;
			}
			FVectorDouble val = sureEffectActor.D_K2_GetActorLocation();
			tempVector.FromUeVector(ref val);
			if (Vector.DistSquared(tempVector, centerLocation) > (double)recordDistSquared)
			{
				if (flag)
				{
					Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, $"Continue3 {((object)tempVector).ToString()} {((object)centerLocation).ToString()} {recordDistSquared}", default(ReadOnlySpan<(string, object)>));
				}
			}
			else
			{
				onEffectRecorded(value.Id, sureEffectActor);
			}
		}
	}

	public void RefreshEffectSpecData(Dictionary<string, SpecData> specDataMap)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		TArray<FKuroEffectSpecData> val = new TArray<FKuroEffectSpecData>();
		TArray<FKuroEffectSpecChildData> val2 = new TArray<FKuroEffectSpecChildData>();
		foreach (SpecData value in specDataMap.Values)
		{
			FKuroEffectSpecData val3 = new FKuroEffectSpecData
			{
				Id = value.Id,
				SpecType = value.SpecType,
				EffectRegularType = (byte)value.EffectRegularType,
				LifeTime = value.LifeTime
			};
			val.Add(val3);
			if (value.Children.Count <= 0)
			{
				continue;
			}
			FKuroEffectSpecChildData val4 = new FKuroEffectSpecChildData();
			val4.Id = value.Id;
			foreach (int child in value.Children)
			{
				val4.Children.Add(child);
			}
			val2.Add(val4);
		}
		UKuroEffectSystemFunctionLibrary.RefreshEffectForSpecData(ref val, ref val2, true);
	}

	private static UActorComponent? SkeletalMeshSpecOnBodyEffectChange(float opacity, UActorComponent? renderingComponent, USkeletalMeshComponent skeletalMeshComponent, AActor owner)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		CharRenderingComponent charRenderingComponent = renderingComponent as CharRenderingComponent;
		if (opacity < 1f)
		{
			if (charRenderingComponent == null)
			{
				charRenderingComponent = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent;
			}
			if (charRenderingComponent == null)
			{
				TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass());
				FTransform val2 = new FTransform();
				charRenderingComponent = owner.AddComponentByClass(val, false, ref val2, false, default(FName)) as CharRenderingComponent;
				charRenderingComponent.Init(GlobalData.IsUiSceneOpen ? ECharacterRenderingType.UI : ECharacterRenderingType.Default);
				charRenderingComponent.SetLogicOwner(owner);
				charRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.BodyCase0, (UMeshComponent?)(object)skeletalMeshComponent);
			}
			charRenderingComponent.SetDitherEffect(opacity, ECharacterDitherType.Fight);
		}
		else
		{
			charRenderingComponent?.SetDitherEffect(1f, ECharacterDitherType.Fight);
		}
		return (UActorComponent?)(object)charRenderingComponent;
	}

	private static UActorComponent SkeletalMeshSpecCreateRenderingComponent(UActorComponent? renderingComponent, USkeletalMeshComponent skeletalMeshComponent, AActor owner)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		CharRenderingComponent charRenderingComponent = renderingComponent as CharRenderingComponent;
		if (charRenderingComponent == null)
		{
			charRenderingComponent = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent;
		}
		if (charRenderingComponent == null)
		{
			TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass());
			FTransform val2 = new FTransform();
			charRenderingComponent = owner.AddComponentByClass(val, false, ref val2, false, default(FName)) as CharRenderingComponent;
			charRenderingComponent.Init(GlobalData.IsUiSceneOpen ? ECharacterRenderingType.UI : ECharacterRenderingType.Default);
			charRenderingComponent.SetLogicOwner(owner);
			charRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.BodyCase0, (UMeshComponent?)(object)skeletalMeshComponent);
		}
		return (UActorComponent)(object)charRenderingComponent;
	}

	private static void SkeletalMeshSpecDestroyRenderingComponent(AActor effectActor, UActorComponent? renderingComponent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		CharRenderingComponent charRenderingComponent = (renderingComponent as CharRenderingComponent) ?? (effectActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent);
		if (charRenderingComponent != null)
		{
			charRenderingComponent.ResetAllRenderingState();
			((UActorComponent)charRenderingComponent).K2_DestroyComponent((UObject)(object)charRenderingComponent);
		}
	}

	private static AActor? EffectHandleGetEntityOwnerActor(int entityId)
	{
		if (entityId == 0)
		{
			return null;
		}
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null)
		{
			return val.GetComponent<CharacterActorComponent>()?.Owner;
		}
		return null;
	}

	private static int EffectHandleGetEntityModelConfigId(int entityId)
	{
		if (!Info.Instance.IsGameRunning())
		{
			return 0;
		}
		if (entityId == 0)
		{
			return 0;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById != null && entityById.Valid)
		{
			CreatureDataComponent component = ((Entity)entityById.Entity).GetComponent<CreatureDataComponent>();
			if (component != null)
			{
				SModelConfig modelConfig = component.GetModelConfig();
				if ((UnrealScriptStructProxy)(object)modelConfig != (UnrealScriptStructProxy)null)
				{
					return modelConfig.ID;
				}
			}
		}
		return 0;
	}

	private static FName EffectHandleGetOrAddEffectDynamicGroup(float effectEnableRange)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((TsGameBudgetGroupConfig)GameBudgetAllocatorConfigCreator.Instance.GetEffectDynamicGroup((uint)effectEnableRange)).GroupName;
	}

	private static UAkComponent? AudioSystemGetAkComponent(bool fromPrimaryRole, AActor effectActor)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit(effectActor), (Nullable)FName.NAME_None, (Action<AActor, UAkComponent>)((AActor owner, UAkComponent _) =>
		{
			GameAudioController.Instance.SetRolePriority((!fromPrimaryRole) ? ERoleAudioPriorityType.OtherControl : ERoleAudioPriorityType.PlayerControl, owner);
		}));
	}

	private static void AudioSystemExecuteActionStop(int eventHandle, float fadeOutTime)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		AudioSystem.Instance.ExecuteAction(eventHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
		{
			TransitionDuration = (int)fadeOutTime
		});
	}

	private static int AudioSystemPostEventTransform(string eventName, FTransformDouble transform)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return AudioSystem.Instance.PostEvent(eventName, (Nullable)transform, (Nullable)null);
	}

	private static int AudioSystemPostEventAkComponent(string eventName, UAkComponent? akComponent)
	{
		return AudioSystem.Instance.PostEvent(eventName, akComponent, (Nullable)null);
	}

	private static bool NiagaraSpecIsNeedQualityBias(int entityId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsGameRunning())
		{
			return false;
		}
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId);
		if (handle == null || !handle.Valid)
		{
			return false;
		}
		WorldEntity entity = handle.Entity;
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if ((int)component.GetEntityType() == 0 && !((Entity)entity).GetComponent<CharacterActorComponent>().IsAutonomousProxy)
		{
			return true;
		}
		if ((int)component.GetEntityType() == 10 && !((Entity)entity).GetComponent<VehicleActorComponent>().IsAutonomousProxy)
		{
			return true;
		}
		int entityId2 = CreatureModel.Instance.GetEntityId(component.GetSummonerId());
		Entity val = EntitySystem.Instance.Get(entityId2);
		CreatureDataComponent creatureDataComponent = ((val != null) ? val.GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent != null && (int)creatureDataComponent.GetEntityType() == 0 && !((Entity)entity).GetComponent<CharacterActorComponent>().IsAutonomousProxy)
		{
			return true;
		}
		return false;
	}

	private static bool PostProcessSpecIsNeedPostEffect(int entityId, bool visibleForProtoPlayer)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsGameRunning())
		{
			return true;
		}
		if (visibleForProtoPlayer)
		{
			return true;
		}
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId);
		if (handle == null || !handle.Valid)
		{
			return true;
		}
		WorldEntity entity = handle.Entity;
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if ((int)component.GetEntityType() == 0 && !((Entity)entity).GetComponent<CharacterActorComponent>().IsAutonomousProxy)
		{
			return false;
		}
		int entityId2 = CreatureModel.Instance.GetEntityId(component.GetSummonerId());
		Entity val = EntitySystem.Instance.Get(entityId2);
		CreatureDataComponent creatureDataComponent = ((val != null) ? val.GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent != null && (int)creatureDataComponent.GetEntityType() == 0 && !((Entity)entity).GetComponent<CharacterActorComponent>().IsAutonomousProxy)
		{
			return false;
		}
		return true;
	}

	private static bool PostProcessSpecIsDisableInUltraSkill(int entityId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsGameRunning())
		{
			return true;
		}
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId);
		if (handle == null || !handle.Valid)
		{
			return true;
		}
		WorldEntity entity = handle.Entity;
		if ((int)((Entity)entity).GetComponent<CreatureDataComponent>().GetEntityType() != 0 || !((Entity)entity).GetComponent<CharacterActorComponent>().IsAutonomousProxy)
		{
			return true;
		}
		return false;
	}

	private static AActor? ActorSystemGet(TSubclassOf<AActor> ueClass, in FTransformDouble transform)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ActorSystem.Instance.Get(TSubclassOf<AActor>.op_Implicit(ueClass), transform, (AActor)null, true);
	}

	private static bool ActorSystemPut(string reason, AActor actor)
	{
		return ActorSystem.Instance.Put(reason, actor, (TClearFunction)null);
	}

	private static void EffectSystemSetEffectView(AActor effectActor, int effectId)
	{
		if (effectActor is BP_EffectPreview_C bP_EffectPreview_C)
		{
			bP_EffectPreview_C.EffectView = effectId;
		}
	}

	private static bool EffectSystemCheckIsNetPlayer(int entityId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsGameRunning())
		{
			return false;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById == null || !entityById.Valid)
		{
			return false;
		}
		CreatureDataComponent component = ((Entity)entityById.Entity).GetComponent<CreatureDataComponent>();
		if ((int)component.GetEntityType() != 0)
		{
			return false;
		}
		if (component.GetPlayerId() == CreatureModel.Instance.GetPlayerId())
		{
			return false;
		}
		return true;
	}

	private static bool EffectSystemCheckMobileBlackEffect(string path)
	{
		if (Info.Instance.IsMobilePlatform() && MOBILE_EFFECT_BLACK_LIST.Contains(path))
		{
			return true;
		}
		return false;
	}

	private static CharRenderingComponent? FindRenderingComponent(AActor? effectActor, USkeletalMeshComponent? contextMeshComponent, UObject? contextSourceObject, UEffectModelBase effectModel)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		CharRenderingComponent charRenderingComponent = null;
		AActor val = ((effectActor != null) ? effectActor.GetAttachParentActor() : null);
		if (effectModel.NeedDisableWithActor)
		{
			int num = 0;
			AEffectSystemActor val2 = (AEffectSystemActor)(object)((effectActor is AEffectSystemActor) ? effectActor : null);
			if (val2 != null)
			{
				num = val2.GetOwnerEntityId();
			}
			if (num > 0)
			{
				Entity val3 = EntitySystem.Instance.Get(num);
				if (((val3 == null) ? null : val3.GetComponent<CharacterActorComponent>()?.Owner) is TsBaseCharacter tsBaseCharacter)
				{
					return tsBaseCharacter.CharRenderingComponent;
				}
			}
		}
		if (effectModel.LoopTime > 0f || effectModel.NeedDisableWithActor)
		{
			if (contextMeshComponent != null)
			{
				AActor owner = ((UActorComponent)contextMeshComponent).GetOwner();
				charRenderingComponent = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) : null) as CharRenderingComponent;
			}
			if (charRenderingComponent == null)
			{
				charRenderingComponent = ((val != null) ? val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) : null) as CharRenderingComponent;
			}
		}
		if (charRenderingComponent == null && effectModel.NeedDisableWithActor)
		{
			AActor val4 = (AActor)(object)((contextSourceObject is AActor) ? contextSourceObject : null);
			if (val4 != null && val4 != val)
			{
				charRenderingComponent = val4.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent;
			}
			if (charRenderingComponent == null)
			{
				UObject? obj = ((contextSourceObject is UActorComponent) ? contextSourceObject : null);
				AActor val5 = ((obj != null) ? ((UActorComponent)obj).GetOwner() : null);
				if (val5 != null && val5 != val)
				{
					charRenderingComponent = val5.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent;
				}
			}
		}
		return charRenderingComponent;
	}

	private static void EffectSpecRegisterBodyEffect(int effectId, AActor? effectActor, USkeletalMeshComponent? contextMeshComponent, UObject? contextSourceObject, UEffectModelBase effectModel)
	{
		FindRenderingComponent(effectActor, contextMeshComponent, contextSourceObject, effectModel)?.RegisterBodyEffect(effectId);
	}

	private static void EffectSpecUnregisterBodyEffect(int effectId, AActor? effectActor, USkeletalMeshComponent contextMeshComponent, UObject contextSourceObject, UEffectModelBase effectModel)
	{
		FindRenderingComponent(effectActor, contextMeshComponent, contextSourceObject, effectModel)?.UnregisterBodyEffect(effectId);
	}

	private static UKuroCharRenderingComponent? MaterialSpecGetRenderingComponentByContext(int entityId, UObject? contextSourceObject)
	{
		if (entityId != 0)
		{
			Entity val = EntitySystem.Instance.Get(entityId);
			if (((val == null) ? null : val.GetComponent<CharacterActorComponent>()?.Owner) is TsBaseCharacter tsBaseCharacter)
			{
				return (UKuroCharRenderingComponent?)(object)tsBaseCharacter.CharRenderingComponent;
			}
		}
		if (contextSourceObject is TsBaseCharacter tsBaseCharacter2)
		{
			return (UKuroCharRenderingComponent?)(object)tsBaseCharacter2.CharRenderingComponent;
		}
		return null;
	}

	private static UKuroCharRenderingComponent? MaterialSpecGetRenderingComponentBySkeletal(USkeletalMeshComponent? skeletalMeshComponent)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (skeletalMeshComponent == null)
		{
			return null;
		}
		AActor owner = ((UActorComponent)skeletalMeshComponent).GetOwner();
		if (owner is TsBaseCharacter tsBaseCharacter)
		{
			return (UKuroCharRenderingComponent?)(object)tsBaseCharacter.CharRenderingComponent;
		}
		if (owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) is CharRenderingComponent result)
		{
			return (UKuroCharRenderingComponent?)(object)result;
		}
		return null;
	}

	private static AActor? MaterialSpecSpawnRenderActor(USkeletalMeshComponent? skeletalMeshComponent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TSubclassOf<AActor> val = TSubclassOf<AActor>.op_Implicit(BP_MaterialControllerRenderActor_C.StaticClass());
		FTransformDouble val2 = new FTransformDouble();
		return UKuroRenderingRuntimeBPPluginBPLibrary.D_SpawnActorFromClass((UObject)(object)skeletalMeshComponent, val, ref val2, (ESpawnActorCollisionHandlingMethod)0, (AActor)null, (APawn)null, true);
	}

	private static UKuroCharRenderingComponent? MaterialSpecGetRenderingComponentByRenderActor(AActor? actor, USkeletalMeshComponent? skeletalMeshComponent)
	{
		if (actor == null)
		{
			return null;
		}
		AActor logicOwner = ((skeletalMeshComponent != null) ? ((UActorComponent)skeletalMeshComponent).GetOwner() : null);
		CharRenderingComponent? charRenderingComponent = (actor as BP_MaterialControllerRenderActor_C).CharRenderingComponent;
		charRenderingComponent.Init(GlobalData.IsUiSceneOpen ? ECharacterRenderingType.UI : ECharacterRenderingType.Default);
		charRenderingComponent.SetLogicOwner(logicOwner);
		charRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.BodyCase0, (UMeshComponent?)(object)skeletalMeshComponent);
		return (UKuroCharRenderingComponent?)(object)charRenderingComponent;
	}

	private static int MaterialSpecAddMaterialControllerData(UKuroCharRenderingComponent? renderComponent, UKuroMaterialControllerDataAsset? dataAsset)
	{
		if (dataAsset == null || !(renderComponent is CharRenderingComponent charRenderingComponent))
		{
			return -1;
		}
		return charRenderingComponent.AddMaterialControllerData((UObject?)(object)dataAsset);
	}

	private static void MaterialSpecRemoveMaterialControllerData(UKuroCharRenderingComponent? renderComponent, int materialControllerHandle)
	{
		if (renderComponent is CharRenderingComponent charRenderingComponent && materialControllerHandle != -1)
		{
			charRenderingComponent.RemoveMaterialControllerData(materialControllerHandle);
		}
	}

	private static void MaterialSpecDestroyRenderingComponent(UKuroCharRenderingComponent? renderComponent)
	{
		(renderComponent as CharRenderingComponent)?.Destroy();
	}

	private static int EffectAudioControllerAddPlayEffectAudio(UEffectModelAudio? effectModel, AActor? effectActor, int effectType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (effectModel == null)
		{
			return 0;
		}
		return EffectAudioController.Instance.AddPlayEffectAudio(OneOf<UEffectModelAudio, string>.op_Implicit(effectModel), OneOf<AActor, FTransformDouble>.op_Implicit(effectActor), (EHitEffectType)effectType);
	}

	private static int EffectAudioControllerAddPlayEffectAudioPriority(UEffectModelAudio? effectModel, AActor? effectActor, int effectType, int priority)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (effectModel == null)
		{
			return 0;
		}
		return EffectAudioController.Instance.AddPlayEffectAudio(OneOf<UEffectModelAudio, string>.op_Implicit(effectModel), OneOf<AActor, FTransformDouble>.op_Implicit(effectActor), (EHitEffectType)effectType, (ERoleAudioPriorityType)priority);
	}

	private static void EffectAudioControllerOnStopEffectAudio(int uid, string context)
	{
		EffectAudioController.Instance.OnStopEffectAudio(uid, context);
	}
}
