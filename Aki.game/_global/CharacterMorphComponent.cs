using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Core.Fight;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

public class CharacterMorphComponent : EntityComponent
{
	private const string CAPSULE_COMPONENT = "胶囊体组件";

	private const string CAPSULE_HALF_HEIGHT = "胶囊体半高";

	private const string CAPSULE_RADIUS = "胶囊体半径";

	private const string MESH_COMPONENT = "网格体";

	private const string MESH_LOCATION = "位置";

	private const string MOVE_COMPONENT = "角色移动";

	private const string MOVE_MAX_STEP_HEIGHT = "最大步高";

	private const string MOVE_WALKABLE_FLOOR_ANGLE = "可行走地面角度";

	private const string MOVE_MAINTAIN_HORIZONTAL_GROUND_VELOCITY = "维持水平地面速度";

	private const string MOVE_DEFAULT_WATER_MOVEMENT_MODE = "默认水中运动模式";

	private const string MESH_ADJUSTABLE_CAPSULE = "网格体#可变胶囊体碰撞";

	private const string CAPSULE_ADD_RADIUS = "AddRadius";

	private const string CAPSULE_MIN_RADIUS = "MinRadius";

	private const string CAPSULE_MAX_RADIUS = "MaxRadius";

	private const string CAPSULE_BIND_SOCKET_NAMES = "BindSocketNames";

	private const bool IS_ENABLE_OPTIMIZE = true;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, EMorphType> morphTagTypeMap = new Dictionary<int, EMorphType>
	{
		[GameplayTagDefine.EGameplayTagId["角色.Common.角色形态.变装变身形态1"]] = EMorphType.变身形态,
		[GameplayTagDefine.EGameplayTagId["角色.Common.角色形态.变装变身形态2"]] = EMorphType.变身形态2
	};

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnSetMorphType = Stat.Create("[CharacterMorphComponent]SetMorphType", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnUpdateModel = Stat.Create("[CharacterMorphComponent]UpdateModel", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnUpdateMovement = Stat.Create("[CharacterMorphComponent]UpdateMovement", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnUpdateComponents = Stat.Create("[CharacterMorphComponent]UpdateComponents", "", "");

	private EMorphType MorphType;

	private IMorphData? MorphData;

	private bool IsEnableMorphInternal;

	private Dictionary<EMorphType, IMorphData>? MorphDataMap;

	private Dictionary<EMorphType, int>? MorphModelIdMap;

	private Dictionary<EMorphType, AssetElement>? MorphAssetMap;

	private Dictionary<EMorphType, Dictionary<string, UAnimMontage>>? MorphMontageMapByName;

	private Dictionary<EMorphType, Dictionary<string, string>>? MorphMontagePathMapByName;

	private Dictionary<string, EMorphType>? MorphMontagePathMap;

	private Dictionary<string, EMorphType>? SubPathNameMorphTypeMap;

	private CreatureDataComponent? CreatureDataComp;

	private RolePreloadComponent? RolePreloadComp;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private BaseTagComponent? TagComp;

	private CharacterAnimationComponent? CharacterAnimationComp;

	private CharacterFloatingComponent? CharacterFloatingComp;

	private List<ITagTask>? MorphTagListenTasks;

	private bool IsBackupBpCompParams;

	private bool IsBackupDefaultCapsule;

	private Dictionary<EMorphType, int>? LoadingBpInputTypes;

	private Dictionary<EMorphType, int>? LoadingExtraBpInputTypes;

	private Dictionary<EMorphType, int>? LoadingMovementDataTypes;

	private Dictionary<EMorphType, int>? LoadingCameraConfigTypes;

	private UDataTable? CurrentCameraConfig;

	private Vector? TempVector;

	private float DefaultRadiusInternal;

	private float DefaultHalfHeightInternal;

	private Dictionary<string, Dictionary<string, float>>? DefaultAdjustableCapsuleParams;

	private Dictionary<string, Dictionary<string, string>>? DefaultAdjustableCapsuleStringParams;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		return true;
	}

	protected override bool OnStart()
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		RolePreloadComp = ((EntityComponent)this).Entity.GetComponent<RolePreloadComponent>();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		CharacterAnimationComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		CharacterFloatingComp = ((EntityComponent)this).Entity.GetComponent<CharacterFloatingComponent>();
		InitMorphData();
		if (IsEnableMorphInternal)
		{
			if (TagComp != null)
			{
				MorphTagListenTasks = new List<ITagTask>();
				foreach (KeyValuePair<int, EMorphType> item in morphTagTypeMap)
				{
					var (value, morphType) = item;
					Dictionary<EMorphType, IMorphData>? morphDataMap = MorphDataMap;
					if (morphDataMap != null && morphDataMap.ContainsKey(morphType))
					{
						ITagTask tagTask = TagComp.ListenForTagAddOrRemove(value, (int id, bool tagExist) =>
						{
							OnMorphTagChanged(morphType, tagExist);
						});
						if (tagTask != null)
						{
							MorphTagListenTasks.Add(tagTask);
						}
					}
				}
			}
			LoadMorphResource();
			TempVector = Vector.Create();
		}
		return true;
	}

	protected override bool OnEnd()
	{
		if (IsEnableMorphInternal)
		{
			if (MorphType != EMorphType.默认形态)
			{
				UDataTable morphCameraConfig = GetMorphCameraConfig();
				if (morphCameraConfig != null)
				{
					CameraController.Instance.UnloadCharacterCameraConfig(morphCameraConfig);
				}
			}
			if (MorphTagListenTasks != null)
			{
				foreach (ITagTask morphTagListenTask in MorphTagListenTasks)
				{
					morphTagListenTask.EndTask();
				}
				MorphTagListenTasks = null;
			}
			MorphDataMap = null;
			MorphModelIdMap = null;
			MorphAssetMap = null;
			MorphMontageMapByName = null;
			MorphMontagePathMapByName = null;
			MorphMontagePathMap = null;
			EMorphType key;
			int value;
			if (LoadingBpInputTypes != null)
			{
				foreach (KeyValuePair<EMorphType, int> loadingBpInputType in LoadingBpInputTypes)
				{
					loadingBpInputType.Deconstruct(out key, out value);
					int num = value;
					ResourceSystem.Instance.CancelAsyncLoad(num);
				}
				LoadingBpInputTypes = null;
			}
			if (LoadingExtraBpInputTypes != null)
			{
				foreach (KeyValuePair<EMorphType, int> loadingExtraBpInputType in LoadingExtraBpInputTypes)
				{
					loadingExtraBpInputType.Deconstruct(out key, out value);
					int num2 = value;
					ResourceSystem.Instance.CancelAsyncLoad(num2);
				}
				LoadingExtraBpInputTypes = null;
			}
			if (LoadingMovementDataTypes != null)
			{
				foreach (KeyValuePair<EMorphType, int> loadingMovementDataType in LoadingMovementDataTypes)
				{
					loadingMovementDataType.Deconstruct(out key, out value);
					int num3 = value;
					ResourceSystem.Instance.CancelAsyncLoad(num3);
				}
				LoadingMovementDataTypes = null;
			}
			if (LoadingCameraConfigTypes != null)
			{
				foreach (KeyValuePair<EMorphType, int> loadingCameraConfigType in LoadingCameraConfigTypes)
				{
					loadingCameraConfigType.Deconstruct(out key, out value);
					int num4 = value;
					ResourceSystem.Instance.CancelAsyncLoad(num4);
				}
				LoadingCameraConfigTypes = null;
			}
			CurrentCameraConfig = null;
			TempVector = null;
			IsEnableMorphInternal = false;
		}
		return true;
	}

	private void OnMorphTagChanged(EMorphType morphType, bool tagExist)
	{
		if (tagExist)
		{
			SetMorphType(morphType);
		}
		else
		{
			SetMorphType(GetActiveMorphTypeFromTags());
		}
	}

	private EMorphType GetActiveMorphTypeFromTags()
	{
		if (TagComp == null)
		{
			return EMorphType.默认形态;
		}
		foreach (var (tagId, eMorphType2) in morphTagTypeMap)
		{
			Dictionary<EMorphType, IMorphData>? morphDataMap = MorphDataMap;
			if (morphDataMap != null && morphDataMap.ContainsKey(eMorphType2) && TagComp.HasTag(tagId))
			{
				return eMorphType2;
			}
		}
		return EMorphType.默认形态;
	}

	private void InitMorphData()
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		InitModelIdMap();
		if (MorphModelIdMap == null)
		{
			return;
		}
		TMap<TEnumAsByte<EMorphType>, SCharacterMorphInfo> val = RolePreloadComp?.GetFightInfo()?.MorphModelInfoMap;
		Dictionary<EMorphType, IMorphData> dictionary = new Dictionary<EMorphType, IMorphData>();
		foreach (KeyValuePair<EMorphType, int> item in MorphModelIdMap)
		{
			EMorphType key = item.Key;
			int value = item.Value;
			if (value == 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ModelId", value);
				buffer[1] = ("MorphType", key);
				instance.Error((ELogModule)35, (ELogAuthor)68, "[CharacterMorphComponent]初始化获取ModelId有误", (ReadOnlySpan<(string, object)>)buffer);
				dictionary[key] = new MorphData
				{
					ModelId = 0
				};
				continue;
			}
			SModelConfig modelConfig = ModelUtil.GetModelConfig(value);
			SCharacterMorphInfo sCharacterMorphInfo = val?.GetValueOrDefault(TEnumAsByte<EMorphType>.op_Implicit(key));
			MorphData morphData = new MorphData
			{
				ModelId = value,
				SkeletalMesh = ResourceSystem.Instance.GetLoadedAsset<USkeletalMesh>(((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName()),
				AnimClass = ResourceSystem.Instance.GetLoadedAsset<UClass>(((FSoftObjectPtr)modelConfig.动画蓝图).ToAssetPathName()),
				ComponentFloatParams = new Dictionary<string, Dictionary<string, float>>(),
				ComponentVectorParams = new Dictionary<string, Dictionary<string, Vector>>(),
				ComponentStringParams = new Dictionary<string, Dictionary<string, string>>()
			};
			if (key != EMorphType.默认形态)
			{
				morphData.DtBaseMovementSetting = sCharacterMorphInfo?.DtBaseMovementSetting;
				morphData.DtCameraConfig = sCharacterMorphInfo?.DtCameraConfig;
				morphData.InputComponentClass = sCharacterMorphInfo?.InputComponentClass;
				morphData.ExtraInputComponentClass = GetExtraBpInputClass(sCharacterMorphInfo);
				InitComponentFloatParams(morphData, sCharacterMorphInfo?.ComponentFloatParams);
				InitComponentVectorParams(morphData, sCharacterMorphInfo?.ComponentVectorParams);
				InitComponentStringParams(morphData, sCharacterMorphInfo?.ComponentStringParams);
			}
			if (morphData.SkeletalMesh == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("ModelId", value);
				buffer2[1] = ("MorphType", key);
				buffer2[2] = ("SkeletalMeshPath", ((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName());
				instance2.Error((ELogModule)35, (ELogAuthor)68, "[CharacterMorphComponent]初始化资源有误", (ReadOnlySpan<(string, object)>)buffer2);
			}
			if (morphData.AnimClass == null)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("ModelId", value);
				buffer3[1] = ("MorphType", key);
				buffer3[2] = ("AnimClassPath", ((FSoftObjectPtr)modelConfig.动画蓝图).ToAssetPathName());
				instance3.Error((ELogModule)35, (ELogAuthor)68, "[CharacterMorphComponent]初始化资源有误", (ReadOnlySpan<(string, object)>)buffer3);
			}
			dictionary[key] = morphData;
		}
		MorphDataMap = dictionary;
		IsEnableMorphInternal = dictionary.Count != 0;
	}

	private void InitModelIdMap()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (MorphModelIdMap != null)
		{
			return;
		}
		TMap<TEnumAsByte<EMorphType>, SCharacterMorphInfo> val = RolePreloadComp?.GetFightInfo()?.MorphModelInfoMap;
		if (val == null || val.Num() <= 0)
		{
			return;
		}
		Dictionary<EMorphType, int> dictionary = new Dictionary<EMorphType, int>();
		Enumerator<TEnumAsByte<EMorphType>, SCharacterMorphInfo> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val3, sCharacterMorphInfo2) = enumerator.Current;
				if (!(val3 == TEnumAsByte<EMorphType>.op_Implicit(EMorphType.默认形态)) && sCharacterMorphInfo2.ModelId != 0)
				{
					dictionary[TEnumAsByte<EMorphType>.op_Implicit(val3)] = sCharacterMorphInfo2.ModelId;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (dictionary.Count > 0)
		{
			int num = CreatureDataComp?.GetModelId() ?? 0;
			if (num != 0)
			{
				dictionary[EMorphType.默认形态] = num;
				MorphModelIdMap = dictionary;
			}
		}
	}

	private void InitComponentFloatParams(IMorphData morphData, TMap<string, float>? componentFloatParams)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (componentFloatParams == null)
		{
			return;
		}
		Dictionary<string, Dictionary<string, float>> componentFloatParams2 = morphData.ComponentFloatParams;
		Enumerator<string, float> enumerator = componentFloatParams.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (text2, value) = enumerator.Current;
				string[] array = text2.Split('.');
				if (array.Length >= 2)
				{
					if (array.Length > 2 && array[1] == "可变胶囊体碰撞")
					{
						array = ProcessAdjustableCapsuleParamName(array);
					}
					string key = array[0];
					string key2 = array[1];
					if (!componentFloatParams2.TryGetValue(key, out var value2))
					{
						value2 = (componentFloatParams2[key] = new Dictionary<string, float>());
					}
					value2[key2] = value;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void InitComponentVectorParams(IMorphData morphData, TMap<string, FVector>? componentVectorParams)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (componentVectorParams == null)
		{
			return;
		}
		Dictionary<string, Dictionary<string, Vector>> componentVectorParams2 = morphData.ComponentVectorParams;
		Enumerator<string, FVector> enumerator = componentVectorParams.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (text2, val2) = enumerator.Current;
				string[] array = text2.Split('.');
				if (array.Length >= 2)
				{
					string key = array[0];
					string key2 = array[1];
					if (!componentVectorParams2.TryGetValue(key, out var value))
					{
						value = (componentVectorParams2[key] = new Dictionary<string, Vector>());
					}
					Vector val3 = Vector.Create();
					val3.FromUeVector(ref val2);
					value[key2] = val3;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void InitComponentStringParams(IMorphData morphData, TMap<string, string>? componentStringParams)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (componentStringParams == null)
		{
			return;
		}
		Dictionary<string, Dictionary<string, string>> componentStringParams2 = morphData.ComponentStringParams;
		Enumerator<string, string> enumerator = componentStringParams.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (text3, text4) = enumerator.Current;
				string[] array = text3.Split('.');
				if (text4 != null && array.Length >= 2)
				{
					if (array.Length > 2 && array[1] == "可变胶囊体碰撞")
					{
						array = ProcessAdjustableCapsuleParamName(array);
					}
					string key = array[0];
					string key2 = array[1];
					if (!componentStringParams2.TryGetValue(key, out var value))
					{
						value = (componentStringParams2[key] = new Dictionary<string, string>());
					}
					value[key2] = text4;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private static string[] ProcessAdjustableCapsuleParamName(string[] sp)
	{
		string text = sp[0] + "#" + sp[1];
		string text2 = "";
		for (int i = 2; i < sp.Length; i++)
		{
			if (i > 2)
			{
				text2 += "#";
			}
			text2 += sp[i];
		}
		return new string[2] { text, text2 };
	}

	private static UKuroAdjustableCapsuleComponent? FindAdjustableCapsuleByName(string capsuleName, USkeletalMeshComponent mesh)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)mesh).GetOwner();
		if (owner == null)
		{
			return null;
		}
		TArray<UActorComponent> val = owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroAdjustableCapsuleComponent.StaticClass()));
		for (int i = 0; i < val.Num(); i++)
		{
			UActorComponent val2 = val.Get(i);
			UKuroAdjustableCapsuleComponent val3 = (UKuroAdjustableCapsuleComponent)(object)((val2 is UKuroAdjustableCapsuleComponent) ? val2 : null);
			string text = ((val3 != null) ? ((UnrealUObject)val3).GetName() : null);
			if (val3 != null && text == capsuleName)
			{
				return val3;
			}
		}
		return null;
	}

	public EMorphType GetMorphType()
	{
		return MorphType;
	}

	public IMorphData? GetMorphData(EMorphType? morphType = null)
	{
		if (morphType.HasValue)
		{
			if (MorphDataMap != null && MorphDataMap.TryGetValue(morphType.Value, out IMorphData value))
			{
				return value;
			}
			return null;
		}
		return MorphData;
	}

	public UDataTable? GetMorphCameraConfig(EMorphType? morphType = null)
	{
		EMorphType value = morphType ?? MorphType;
		return GetMorphData(value)?.CameraConfig;
	}

	public Dictionary<EMorphType, IMorphData>? GetMorphDataMap()
	{
		return MorphDataMap;
	}

	public BP_InputBase_C? GetMorphBpInputComp(EMorphType morphType)
	{
		return GetMorphData(morphType)?.InputComponent;
	}

	public BP_InputBase_C? GetMorphExtraBpInputComp(EMorphType morphType)
	{
		return GetMorphData(morphType)?.ExtraInputComponent;
	}

	public bool HasAnyMorphExtraBpInput()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (MorphDataMap == null)
		{
			return false;
		}
		foreach (var (eMorphType2, morphData2) in MorphDataMap)
		{
			if (eMorphType2 != EMorphType.默认形态)
			{
				FSoftClassPath? extraInputComponentClass = morphData2.ExtraInputComponentClass;
				string text = ((extraInputComponentClass != null) ? ((object)((FSoftObjectPath)extraInputComponentClass).AssetPathName/*cast due to constrained. prefix*/).ToString() : null);
				if (!string.IsNullOrEmpty(text) && text != "None")
				{
					return true;
				}
			}
		}
		return false;
	}

	private FSoftClassPath? GetExtraBpInputClass(SCharacterMorphInfo? morphInfo)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ECharacterLoadType> readOnlyList = RolePreloadComp?.GetCharacterLoadTypeList();
		TMap<TEnumAsByte<ECharacterLoadType>, FSoftClassPath> val = morphInfo?.BpInputMap;
		if (readOnlyList == null || val == null)
		{
			return null;
		}
		FSoftClassPath val2 = default;
		foreach (ECharacterLoadType item in readOnlyList)
		{
			if (val.TryGetValue(TEnumAsByte<ECharacterLoadType>.op_Implicit(item), ref val2))
			{
				string text = ((object)((FSoftObjectPath)val2).AssetPathName/*cast due to constrained. prefix*/).ToString();
				if (!string.IsNullOrEmpty(text) && text != "None")
				{
					return val2;
				}
			}
		}
		return null;
	}

	private bool IsValidMorphType(EMorphType morphType)
	{
		return (int)morphType < 3;
	}

	public bool IsEnableMorph()
	{
		return IsEnableMorphInternal;
	}

	public bool IsMorphing()
	{
		return MorphType != EMorphType.默认形态;
	}

	public bool IsMorphingFirstType()
	{
		return MorphType == EMorphType.变身形态;
	}

	public bool HasComponentFloatParam(EMorphType morphType, string compName, string paramName)
	{
		IMorphData morphData = GetMorphData(morphType);
		if (morphData == null)
		{
			return false;
		}
		if (morphData.ComponentFloatParams == null)
		{
			return false;
		}
		if (!morphData.ComponentFloatParams.TryGetValue(compName, out Dictionary<string, float> value) || value == null)
		{
			return false;
		}
		if (!value.TryGetValue(paramName, out var _))
		{
			return false;
		}
		return true;
	}

	public void SetComponentFloatParam(EMorphType morphType, string compName, string paramName, float value)
	{
		IMorphData morphData = GetMorphData(morphType);
		if (morphData == null)
		{
			return;
		}
		Dictionary<string, Dictionary<string, float>> componentFloatParams = morphData.ComponentFloatParams;
		if (componentFloatParams != null)
		{
			if (!componentFloatParams.TryGetValue(compName, out var value2) || value2 == null)
			{
				value2 = (componentFloatParams[compName] = new Dictionary<string, float>());
			}
			value2[paramName] = value;
		}
	}

	public bool HasComponentVectorParam(EMorphType morphType, string compName, string paramName)
	{
		IMorphData morphData = GetMorphData(morphType);
		if (morphData == null)
		{
			return false;
		}
		if (morphData.ComponentVectorParams == null)
		{
			return false;
		}
		if (!morphData.ComponentVectorParams.TryGetValue(compName, out Dictionary<string, Vector> value) || value == null)
		{
			return false;
		}
		if (!value.TryGetValue(paramName, out var _))
		{
			return false;
		}
		return true;
	}

	public void SetComponentVectorParam(EMorphType morphType, string compName, string paramName, Vector value)
	{
		IMorphData morphData = GetMorphData(morphType);
		if (morphData == null)
		{
			return;
		}
		Dictionary<string, Dictionary<string, Vector>> componentVectorParams = morphData.ComponentVectorParams;
		if (componentVectorParams != null)
		{
			if (!componentVectorParams.TryGetValue(compName, out var value2) || value2 == null)
			{
				value2 = (componentVectorParams[compName] = new Dictionary<string, Vector>());
			}
			value2[paramName] = value;
		}
	}

	public bool HasComponentStringParam(EMorphType morphType, string compName, string paramName)
	{
		IMorphData morphData = GetMorphData(morphType);
		if (morphData == null)
		{
			return false;
		}
		if (morphData.ComponentStringParams == null)
		{
			return false;
		}
		if (!morphData.ComponentStringParams.TryGetValue(compName, out Dictionary<string, string> value) || value == null)
		{
			return false;
		}
		if (!value.TryGetValue(paramName, out var _))
		{
			return false;
		}
		return true;
	}

	public void SetComponentStringParam(EMorphType morphType, string compName, string paramName, string value)
	{
		IMorphData morphData = GetMorphData(morphType);
		if (morphData == null)
		{
			return;
		}
		Dictionary<string, Dictionary<string, string>> componentStringParams = morphData.ComponentStringParams;
		if (componentStringParams != null)
		{
			if (!componentStringParams.TryGetValue(compName, out var value2) || value2 == null)
			{
				value2 = (componentStringParams[compName] = new Dictionary<string, string>());
			}
			value2[paramName] = value;
		}
	}

	public void SetAssetElement(EMorphType morphType, AssetElement assetElement)
	{
		if (MorphAssetMap == null)
		{
			MorphAssetMap = new Dictionary<EMorphType, AssetElement>();
		}
		MorphAssetMap[morphType] = assetElement;
	}

	public void AddMontage(string name, UAnimMontage montage, string path)
	{
		EMorphType? eMorphType = MorphMontagePathMap?.GetValueOrDefault(path);
		if (eMorphType.HasValue && eMorphType != EMorphType.默认形态)
		{
			if (MorphMontageMapByName == null)
			{
				MorphMontageMapByName = new Dictionary<EMorphType, Dictionary<string, UAnimMontage>>();
			}
			if (!MorphMontageMapByName.TryGetValue(eMorphType.Value, out Dictionary<string, UAnimMontage> value) || value == null)
			{
				value = new Dictionary<string, UAnimMontage>();
				MorphMontageMapByName[eMorphType.Value] = value;
			}
			value[name] = montage;
			if (MorphMontagePathMapByName == null)
			{
				MorphMontagePathMapByName = new Dictionary<EMorphType, Dictionary<string, string>>();
			}
			if (!MorphMontagePathMapByName.TryGetValue(eMorphType.Value, out Dictionary<string, string> value2) || value2 == null)
			{
				value2 = new Dictionary<string, string>();
				MorphMontagePathMapByName[eMorphType.Value] = value2;
			}
			value2[name] = path;
		}
	}

	public void AddMorphMontagePath(string path, EMorphType morphType)
	{
		if (MorphMontagePathMap == null)
		{
			MorphMontagePathMap = new Dictionary<string, EMorphType>();
		}
		MorphMontagePathMap[path] = morphType;
	}

	public void SetMontageSubPathMorphType(string name, EMorphType morphType)
	{
		if (SubPathNameMorphTypeMap == null)
		{
			SubPathNameMorphTypeMap = new Dictionary<string, EMorphType>();
		}
		SubPathNameMorphTypeMap[name] = morphType;
	}

	public EMorphType GetMontagePathMorphType(string path)
	{
		if (SubPathNameMorphTypeMap != null)
		{
			foreach (KeyValuePair<string, EMorphType> item in SubPathNameMorphTypeMap)
			{
				if (path.Contains(item.Key))
				{
					return item.Value;
				}
			}
		}
		return EMorphType.默认形态;
	}

	public UAnimMontage? GetMontageByName(string name)
	{
		if (MorphMontageMapByName == null)
		{
			return null;
		}
		if (!MorphMontageMapByName.TryGetValue(MorphType, out Dictionary<string, UAnimMontage> value) || value == null)
		{
			return null;
		}
		if (!value.TryGetValue(name, out var value2))
		{
			return null;
		}
		return value2;
	}

	public string? GetMontagePathByName(string name)
	{
		if (MorphMontagePathMapByName == null)
		{
			return null;
		}
		if (!MorphMontagePathMapByName.TryGetValue(MorphType, out Dictionary<string, string> value) || value == null)
		{
			return null;
		}
		if (!value.TryGetValue(name, out var value2))
		{
			return null;
		}
		return value2;
	}

	public Nullable GetCenterActorLocationOffset()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (IsMorphing() && MorphData?.CenterActorLocationOffset != null)
		{
			return MorphData.CenterActorLocationOffset.ToUeVector(false);
		}
		return null;
	}

	public void SetMorphType(EMorphType morphType)
	{
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		if (morphType == MorphType)
		{
			return;
		}
		if (!IsValidMorphType(morphType))
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[CharacterMorphComponent]设置了无效的形态类型", new ReadOnlySpan<(string, object)>(("MorphType", (object)morphType)));
			return;
		}
		IMorphData morphData = MorphDataMap?.GetValueOrDefault(morphType);
		if (morphData == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)68, "[CharacterMorphComponent]设置形态失败, 无对应形态数据", new ReadOnlySpan<(string, object)>(("MorphType", (object)morphType)));
			return;
		}
		if (morphData.SkeletalMesh == null || morphData.AnimClass == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MorphType", morphType);
			buffer[1] = ("SkeletalMesh", morphData.SkeletalMesh);
			buffer[2] = ("AnimClass", morphData.AnimClass);
			instance.Warn((ELogModule)35, (ELogAuthor)68, "[CharacterMorphComponent]设置形态失败, 对应形态数据有误", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (ActorComp != null && !ActorComp.IsAutonomousProxy)
		{
			Entity entity = ((EntityComponent)this).Entity;
			entity.GetComponent<CharacterCombatMessageComponent>()?.FlushPendingMessagesBeforeMorph();
			if (entity.IsEnd || morphType == MorphType)
			{
				return;
			}
		}
		SetBpCompParamsBackup();
		CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "设置形态成功, 开始切换", ("MorphType", (object)morphType));
		EMorphType morphType2 = MorphType;
		MorphType = morphType;
		MorphData = morphData;
		EventSystem.Instance.EmitWithTarget<Entity, EMorphType, EMorphType>(((EntityComponent)this).Entity, EEventName.OnBeforeCharacterMorphTypeChanged, ((EntityComponent)this).Entity, morphType, morphType2);
		ActorComp?.ChangeMeshAnim(morphData.SkeletalMesh, TSubclassOf<UAnimInstance>.op_Implicit(morphData.AnimClass));
		CreatureDataComp?.SetModelConfig(morphData.ModelId);
		ActorComp?.UpdateModelResPath();
		UpdateMovementData();
		UpdateMoveComp();
		UpdateCapsuleComp();
		UpdateCameraConfig();
		UpdateMeshComp();
		UpdateAdjustableCapsule();
		EventSystem.Instance.Emit<Entity, EMorphType, EMorphType>(EEventName.OnCharacterMorphTypeChanged, ((EntityComponent)this).Entity, morphType, morphType2);
		EventSystem.Instance.EmitWithTarget<Entity, EMorphType, EMorphType>(((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, ((EntityComponent)this).Entity, morphType, morphType2);
	}

	private void UpdateMovementData()
	{
		if (MoveComp == null)
		{
			return;
		}
		UDataTable val = null;
		val = ((MorphType != EMorphType.默认形态) ? MorphData?.BaseMovementSetting : ActorComp?.Actor.DtBaseMovementSetting);
		if (val != null)
		{
			SMovementSetting_State dataTableRow = DataTableUtil.GetDataTableRow<SMovementSetting_State>(val, ((object)CharacterNameDefines.Instance.NORMAL/*cast due to constrained. prefix*/).ToString());
			if ((UnrealScriptStructProxy)(object)dataTableRow != (UnrealScriptStructProxy)null)
			{
				MoveComp.SetMovementData(dataTableRow, refresh: true);
			}
		}
	}

	private void UpdateMoveComp()
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		CharacterMoveComponent moveComp = MoveComp;
		if (moveComp == null)
		{
			return;
		}
		IMorphData? morphData = MorphData;
		object obj;
		if (morphData == null)
		{
			obj = null;
		}
		else
		{
			Dictionary<string, Dictionary<string, float>>? componentFloatParams = morphData.ComponentFloatParams;
			obj = ((componentFloatParams != null) ? componentFloatParams.GetValueOrDefault("角色移动") : null);
		}
		object obj2 = obj;
		float? num = ((obj2 != null) ? new float?(((IReadOnlyDictionary<string, float>)obj2).GetValueOrDefault("最大步高")) : ((float?)null));
		object obj3 = obj;
		float? num2 = ((obj3 != null) ? new float?(((IReadOnlyDictionary<string, float>)obj3).GetValueOrDefault("可行走地面角度")) : ((float?)null));
		object obj4 = obj;
		float? num3 = ((obj4 != null) ? new float?(((IReadOnlyDictionary<string, float>)obj4).GetValueOrDefault("维持水平地面速度")) : ((float?)null));
		float? num4 = ((obj != null) ? new float?(((IReadOnlyDictionary<string, float>)obj).GetValueOrDefault("默认水中运动模式")) : ((float?)null));
		if (MorphType != EMorphType.默认形态)
		{
			if (num.HasValue)
			{
				moveComp.SetStepHeight(num.Value);
			}
			if (num2.HasValue)
			{
				moveComp.SetWalkableFloorAngle(num2.Value);
			}
		}
		else
		{
			moveComp.ResetStepHeight();
			moveComp.ResetWalkableFloorAngle();
		}
		UCharacterMovementComponent characterMovement = moveComp.CharacterMovement;
		if (characterMovement != null)
		{
			if (num3.HasValue)
			{
				characterMovement.bMaintainHorizontalGroundVelocity = num3.Value != 0f;
			}
			if (num4.HasValue)
			{
				characterMovement.DefaultWaterMovementMode = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)(byte)num4.Value);
			}
		}
	}

	private void UpdateMeshComp()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (((actorComp != null) ? ((ACharacter)actorComp.Actor).Mesh : null) != null)
		{
			IMorphData morphData = MorphData;
			if (morphData != null && morphData.ComponentVectorParams != null && morphData.ComponentVectorParams.TryGetValue("网格体", out Dictionary<string, Vector> value) && value != null && value.TryGetValue("位置", out var value2) && value2 != null)
			{
				value2.X = 0.0;
				value2.Y = 0.0;
				CharacterAnimationComp?.SetOriginLocation(value2);
			}
		}
	}

	private Dictionary<string, Dictionary<string, float>>? ParseAdjustableCapsuleParams(Dictionary<string, float>? capsuleParams)
	{
		if (capsuleParams == null)
		{
			return null;
		}
		Dictionary<string, Dictionary<string, float>> dictionary = new Dictionary<string, Dictionary<string, float>>();
		foreach (KeyValuePair<string, float> capsuleParam in capsuleParams)
		{
			string key = capsuleParam.Key;
			float value = capsuleParam.Value;
			string[] array = key.Split('#');
			if (array.Length >= 2)
			{
				string key2 = array[0];
				string key3 = array[1];
				if (!dictionary.TryGetValue(key2, out var value2) || value2 == null)
				{
					value2 = (dictionary[key2] = new Dictionary<string, float>());
				}
				value2[key3] = value;
			}
		}
		return dictionary;
	}

	private Dictionary<string, Dictionary<string, string>>? ParseAdjustableCapsuleStringParams(Dictionary<string, string>? capsuleParams)
	{
		if (capsuleParams == null)
		{
			return null;
		}
		Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
		foreach (KeyValuePair<string, string> capsuleParam in capsuleParams)
		{
			string key = capsuleParam.Key;
			string value = capsuleParam.Value;
			string[] array = key.Split('#');
			if (array.Length >= 2)
			{
				string key2 = array[0];
				string key3 = array[1];
				if (!dictionary.TryGetValue(key2, out var value2) || value2 == null)
				{
					value2 = (dictionary[key2] = new Dictionary<string, string>());
				}
				value2[key3] = value;
			}
		}
		return dictionary;
	}

	private static string[] ParseSocketNamesString(string value)
	{
		string text = value.Trim();
		if (text.StartsWith("["))
		{
			text = text.Substring(1);
		}
		if (text.EndsWith("]"))
		{
			text = text.Substring(0, text.Length - 1);
		}
		if (text.Length == 0)
		{
			return Array.Empty<string>();
		}
		List<string> list = new List<string>();
		string[] array = text.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length > 0)
			{
				list.Add(text2);
			}
		}
		return list.ToArray();
	}

	private static void SetAdjustableCapsuleBindSocketNames(UKuroAdjustableCapsuleComponent adjustableCapsule, string[] socketNames)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> val = new TArray<FName>();
		foreach (string text in socketNames)
		{
			val.Add(new FName(text));
		}
		adjustableCapsule.BindSocketNames = val;
	}

	private static string GetAdjustableCapsuleBindSocketNames(UKuroAdjustableCapsuleComponent adjustableCapsule)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> bindSocketNames = adjustableCapsule.BindSocketNames;
		List<string> list = new List<string>();
		for (int i = 0; i < bindSocketNames.Num(); i++)
		{
			list.Add(((object)bindSocketNames.Get(i)/*cast due to constrained. prefix*/).ToString());
		}
		return "[" + string.Join(",", list) + "]";
	}

	private void UpdateAdjustableCapsule()
	{
		CharacterActorComponent? actorComp = ActorComp;
		USkeletalMeshComponent val = ((actorComp != null) ? ((ACharacter)actorComp.Actor).Mesh : null);
		if (val == null)
		{
			return;
		}
		if (MorphType == EMorphType.默认形态)
		{
			Dictionary<string, Dictionary<string, float>> defaultAdjustableCapsuleParams = DefaultAdjustableCapsuleParams;
			if (defaultAdjustableCapsuleParams != null && defaultAdjustableCapsuleParams.Count > 0)
			{
				foreach (KeyValuePair<string, Dictionary<string, float>> item in defaultAdjustableCapsuleParams)
				{
					string key = item.Key;
					Dictionary<string, float> value = item.Value;
					UKuroAdjustableCapsuleComponent val2 = FindAdjustableCapsuleByName(key, val);
					if (val2 == null)
					{
						continue;
					}
					foreach (KeyValuePair<string, float> item2 in value)
					{
						switch (item2.Key)
						{
						case "AddRadius":
							val2.AddRadius = item2.Value;
							break;
						case "MinRadius":
							val2.MinRadius = item2.Value;
							break;
						case "MaxRadius":
							val2.MaxRadius = item2.Value;
							break;
						}
					}
				}
			}
			Dictionary<string, Dictionary<string, string>> defaultAdjustableCapsuleStringParams = DefaultAdjustableCapsuleStringParams;
			if (defaultAdjustableCapsuleStringParams == null || defaultAdjustableCapsuleStringParams.Count <= 0)
			{
				return;
			}
			{
				foreach (KeyValuePair<string, Dictionary<string, string>> item3 in defaultAdjustableCapsuleStringParams)
				{
					string key2 = item3.Key;
					Dictionary<string, string> value2 = item3.Value;
					UKuroAdjustableCapsuleComponent val3 = FindAdjustableCapsuleByName(key2, val);
					if (val3 == null)
					{
						continue;
					}
					foreach (KeyValuePair<string, string> item4 in value2)
					{
						if (item4.Key == "BindSocketNames")
						{
							SetAdjustableCapsuleBindSocketNames(val3, ParseSocketNamesString(item4.Value));
						}
					}
				}
				return;
			}
		}
		if (MorphData == null)
		{
			return;
		}
		Dictionary<string, Dictionary<string, float>>? componentFloatParams = MorphData.ComponentFloatParams;
		Dictionary<string, float> capsuleParams = ((componentFloatParams != null) ? componentFloatParams.GetValueOrDefault("网格体#可变胶囊体碰撞") : null);
		Dictionary<string, Dictionary<string, float>> dictionary = ParseAdjustableCapsuleParams(capsuleParams);
		if (dictionary != null)
		{
			foreach (KeyValuePair<string, Dictionary<string, float>> item5 in dictionary)
			{
				string key3 = item5.Key;
				Dictionary<string, float> value3 = item5.Value;
				UKuroAdjustableCapsuleComponent val4 = FindAdjustableCapsuleByName(key3, val);
				if (val4 == null)
				{
					continue;
				}
				foreach (KeyValuePair<string, float> item6 in value3)
				{
					switch (item6.Key)
					{
					case "AddRadius":
						val4.AddRadius = item6.Value;
						break;
					case "MinRadius":
						val4.MinRadius = item6.Value;
						break;
					case "MaxRadius":
						val4.MaxRadius = item6.Value;
						break;
					}
				}
			}
		}
		Dictionary<string, Dictionary<string, string>>? componentStringParams = MorphData.ComponentStringParams;
		Dictionary<string, string> capsuleParams2 = ((componentStringParams != null) ? componentStringParams.GetValueOrDefault("网格体#可变胶囊体碰撞") : null);
		Dictionary<string, Dictionary<string, string>> dictionary2 = ParseAdjustableCapsuleStringParams(capsuleParams2);
		if (dictionary2 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Dictionary<string, string>> item7 in dictionary2)
		{
			string key4 = item7.Key;
			Dictionary<string, string> value4 = item7.Value;
			UKuroAdjustableCapsuleComponent val5 = FindAdjustableCapsuleByName(key4, val);
			if (val5 == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, string> item8 in value4)
			{
				if (item8.Key == "BindSocketNames")
				{
					SetAdjustableCapsuleBindSocketNames(val5, ParseSocketNamesString(item8.Value));
				}
			}
		}
	}

	private void UpdateCapsuleComp()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent actorComp = ActorComp;
		if (actorComp == null)
		{
			return;
		}
		if (!IsBackupDefaultCapsule)
		{
			DefaultHalfHeightInternal = actorComp.DefaultHalfHeight;
			DefaultRadiusInternal = actorComp.DefaultRadius;
			IsBackupDefaultCapsule = true;
		}
		float num = 0f;
		bool isRoleAndCtrlByMe = actorComp.IsRoleAndCtrlByMe;
		if (MorphType == EMorphType.默认形态)
		{
			num = DefaultHalfHeightInternal - actorComp.HalfHeight;
			actorComp.SetDefaultRadiusAndHalfHeight(DefaultRadiusInternal, DefaultHalfHeightInternal);
			actorComp.SetRadiusAndHalfHeight(DefaultRadiusInternal, DefaultHalfHeightInternal, bUpdateOverlaps: false);
			if (isRoleAndCtrlByMe)
			{
				GameBudgetController.Instance.SetCenterOffset(Vector.ZeroVectorDouble);
			}
		}
		else
		{
			IMorphData morphData = MorphData;
			object obj;
			if (morphData == null)
			{
				obj = null;
			}
			else
			{
				Dictionary<string, Dictionary<string, float>>? componentFloatParams = morphData.ComponentFloatParams;
				obj = ((componentFloatParams != null) ? componentFloatParams.GetValueOrDefault("胶囊体组件") : null);
			}
			object obj2 = obj;
			float? num2 = ((obj2 != null) ? new float?(((IReadOnlyDictionary<string, float>)obj2).GetValueOrDefault("胶囊体半高")) : ((float?)null));
			float? num3 = ((obj != null) ? new float?(((IReadOnlyDictionary<string, float>)obj).GetValueOrDefault("胶囊体半径")) : ((float?)null));
			if (num2.HasValue || num3.HasValue)
			{
				num2 = num2 ?? actorComp.HalfHeight;
				num3 = num3 ?? actorComp.Radius;
				if (num2.Value > 0f && num3.Value > 0f)
				{
					num = num2.Value - actorComp.HalfHeight;
					actorComp.SetRadiusAndHalfHeight(num3.Value, num2.Value, bUpdateOverlaps: false);
					if (isRoleAndCtrlByMe && morphData != null)
					{
						float defaultHalfHeightInternal = DefaultHalfHeightInternal;
						float defaultRadiusInternal = DefaultRadiusInternal;
						if (defaultHalfHeightInternal > 0f && defaultRadiusInternal > 0f)
						{
							if (morphData.CenterActorLocationOffset == null)
							{
								morphData.CenterActorLocationOffset = Vector.Create(0.0, 0.0, (double)(0f - (num2.Value + num3.Value - defaultHalfHeightInternal - defaultRadiusInternal)));
							}
							GameBudgetController.Instance.SetCenterOffset(morphData.CenterActorLocationOffset.ToUeVector(false));
						}
					}
					actorComp.SetDefaultRadiusAndHalfHeight(num3.Value, num2.Value);
				}
			}
		}
		if (!isRoleAndCtrlByMe)
		{
			return;
		}
		CharacterFloatingComponent? characterFloatingComp = CharacterFloatingComp;
		float num4 = ((characterFloatingComp != null && characterFloatingComp.IsNearGround) ? (num - CharacterFloatingComp.NearGroundDist) : num);
		if (num4 == 0f)
		{
			return;
		}
		UCharacterMovementComponent characterMovement = ((ACharacter)actorComp.Actor).CharacterMovement;
		Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
		UCharacterMovementComponent characterMovement2 = ((ACharacter)actorComp.Actor).CharacterMovement;
		byte? b = ((characterMovement2 != null) ? new byte?(characterMovement2.CustomMovementMode) : ((byte?)null));
		Nullable val2 = val;
		TEnumAsByte<EMovementMode> val3 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
		if (!val2.HasValue || !(val2.GetValueOrDefault() == val3))
		{
			val2 = val;
			val3 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)2);
			if (!val2.HasValue || !(val2.GetValueOrDefault() == val3))
			{
				val2 = val;
				val3 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)0);
				if (!val2.HasValue || !(val2.GetValueOrDefault() == val3))
				{
					if (b != 15)
					{
						return;
					}
					CharacterFloatingComponent? characterFloatingComp2 = CharacterFloatingComp;
					if (characterFloatingComp2 == null || !characterFloatingComp2.IsNearGround)
					{
						return;
					}
				}
			}
		}
		if (TempVector == null)
		{
			TempVector = Vector.Create();
		}
		Vector? tempVector = TempVector;
		FVectorDouble actorLocation = actorComp.ActorLocation;
		tempVector.FromUeVector(ref actorLocation);
		Vector? tempVector2 = TempVector;
		tempVector2.Z += (double)num4;
		actorComp.SetActorLocation(TempVector.ToUeVector(false), "角色形态改变修改胶囊体的位置修正优化");
	}

	private void UpdateCameraConfig()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsRoleAndCtrlByMe)
		{
			return;
		}
		UDataTable val = ActorComp?.Actor.DtCameraConfig;
		if (val == null)
		{
			return;
		}
		if (CurrentCameraConfig == null)
		{
			CurrentCameraConfig = val;
		}
		UDataTable val2 = GetMorphCameraConfig() ?? val;
		if (val2 != CurrentCameraConfig)
		{
			if (CurrentCameraConfig != null)
			{
				CameraController.Instance.UnloadCharacterCameraConfig(CurrentCameraConfig);
				CurrentCameraConfig = null;
			}
			if (val2 != null)
			{
				CameraController.Instance.LoadCharacterCameraConfig(val2);
				CurrentCameraConfig = val2;
			}
		}
	}

	private Dictionary<string, float>? CollectMorphFloatParams(string compName)
	{
		if (MorphDataMap == null)
		{
			return null;
		}
		Dictionary<string, float> dictionary = null;
		foreach (var (eMorphType2, morphData2) in MorphDataMap)
		{
			if (eMorphType2 == EMorphType.默认形态)
			{
				continue;
			}
			Dictionary<string, Dictionary<string, float>>? componentFloatParams = morphData2.ComponentFloatParams;
			Dictionary<string, float> dictionary2 = ((componentFloatParams != null) ? componentFloatParams.GetValueOrDefault(compName) : null);
			if (dictionary2 == null)
			{
				continue;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, float>();
			}
			foreach (var (key, value) in dictionary2)
			{
				dictionary[key] = value;
			}
		}
		return dictionary;
	}

	private Dictionary<string, string>? CollectMorphStringParams(string compName)
	{
		if (MorphDataMap == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = null;
		foreach (var (eMorphType2, morphData2) in MorphDataMap)
		{
			if (eMorphType2 == EMorphType.默认形态)
			{
				continue;
			}
			Dictionary<string, Dictionary<string, string>>? componentStringParams = morphData2.ComponentStringParams;
			Dictionary<string, string> dictionary2 = ((componentStringParams != null) ? componentStringParams.GetValueOrDefault(compName) : null);
			if (dictionary2 == null)
			{
				continue;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, string>();
			}
			foreach (var (key, value) in dictionary2)
			{
				dictionary[key] = value;
			}
		}
		return dictionary;
	}

	private bool HasAnyMorphFloatParam(string compName, string paramName)
	{
		if (MorphDataMap == null)
		{
			return false;
		}
		foreach (EMorphType key in MorphDataMap.Keys)
		{
			if (key != EMorphType.默认形态 && HasComponentFloatParam(key, compName, paramName))
			{
				return true;
			}
		}
		return false;
	}

	private bool HasAnyMorphVectorParam(string compName, string paramName)
	{
		if (MorphDataMap == null)
		{
			return false;
		}
		foreach (EMorphType key in MorphDataMap.Keys)
		{
			if (key != EMorphType.默认形态 && HasComponentVectorParam(key, compName, paramName))
			{
				return true;
			}
		}
		return false;
	}

	private void SetBpCompParamsBackup()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (MorphType != EMorphType.默认形态 || IsBackupBpCompParams)
		{
			return;
		}
		IsBackupBpCompParams = true;
		UCharacterMovementComponent val = MoveComp?.CharacterMovement;
		if (val != null)
		{
			if (HasAnyMorphFloatParam("角色移动", "维持水平地面速度"))
			{
				SetComponentFloatParam(EMorphType.默认形态, "角色移动", "维持水平地面速度", val.bMaintainHorizontalGroundVelocity ? 1f : 0f);
			}
			if (HasAnyMorphFloatParam("角色移动", "默认水中运动模式"))
			{
				SetComponentFloatParam(EMorphType.默认形态, "角色移动", "默认水中运动模式", (int)TEnumAsByte<EMovementMode>.op_Implicit(val.DefaultWaterMovementMode));
			}
		}
		CharacterActorComponent? actorComp = ActorComp;
		USkeletalMeshComponent val2 = ((actorComp != null) ? ((ACharacter)actorComp.Actor).Mesh : null);
		if (val2 == null)
		{
			return;
		}
		if (HasAnyMorphVectorParam("网格体", "位置"))
		{
			Vector val3 = Vector.Create();
			FVector relativeLocation = ((USceneComponent)val2).RelativeLocation;
			val3.FromUeVector(ref relativeLocation);
			SetComponentVectorParam(EMorphType.默认形态, "网格体", "位置", val3);
		}
		Dictionary<string, float> capsuleParams = CollectMorphFloatParams("网格体#可变胶囊体碰撞");
		Dictionary<string, Dictionary<string, float>> dictionary = ParseAdjustableCapsuleParams(capsuleParams);
		if (dictionary != null && dictionary.Count > 0)
		{
			DefaultAdjustableCapsuleParams = new Dictionary<string, Dictionary<string, float>>();
			foreach (KeyValuePair<string, Dictionary<string, float>> item in dictionary)
			{
				string key = item.Key;
				Dictionary<string, float> value = item.Value;
				UKuroAdjustableCapsuleComponent val4 = FindAdjustableCapsuleByName(key, val2);
				if (val4 == null)
				{
					continue;
				}
				Dictionary<string, float> dictionary2 = new Dictionary<string, float>();
				foreach (KeyValuePair<string, float> item2 in value)
				{
					switch (item2.Key)
					{
					case "AddRadius":
						dictionary2["AddRadius"] = val4.AddRadius;
						break;
					case "MinRadius":
						dictionary2["MinRadius"] = val4.MinRadius;
						break;
					case "MaxRadius":
						dictionary2["MaxRadius"] = val4.MaxRadius;
						break;
					}
				}
				DefaultAdjustableCapsuleParams[key] = dictionary2;
			}
		}
		Dictionary<string, string> capsuleParams2 = CollectMorphStringParams("网格体#可变胶囊体碰撞");
		Dictionary<string, Dictionary<string, string>> dictionary3 = ParseAdjustableCapsuleStringParams(capsuleParams2);
		if (dictionary3 == null || dictionary3.Count <= 0)
		{
			return;
		}
		DefaultAdjustableCapsuleStringParams = new Dictionary<string, Dictionary<string, string>>();
		foreach (KeyValuePair<string, Dictionary<string, string>> item3 in dictionary3)
		{
			string key2 = item3.Key;
			Dictionary<string, string> value2 = item3.Value;
			UKuroAdjustableCapsuleComponent val5 = FindAdjustableCapsuleByName(key2, val2);
			if (val5 == null)
			{
				continue;
			}
			Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> item4 in value2)
			{
				if (item4.Key == "BindSocketNames")
				{
					dictionary4["BindSocketNames"] = GetAdjustableCapsuleBindSocketNames(val5);
				}
			}
			DefaultAdjustableCapsuleStringParams[key2] = dictionary4;
		}
	}

	private void LoadMorphResource()
	{
		if (MorphDataMap == null)
		{
			return;
		}
		bool flag = ActorComp?.IsRoleAndCtrlByMe ?? false;
		foreach (var (eMorphType2, morphData2) in MorphDataMap)
		{
			if (eMorphType2 != EMorphType.默认形态)
			{
				LoadMovementDataForType(eMorphType2, morphData2);
				if (flag)
				{
					LoadCameraConfigForType(eMorphType2, morphData2);
					LoadBpInputCompForType(eMorphType2, morphData2);
					LoadExtraBpInputCompForType(eMorphType2, morphData2);
				}
			}
		}
	}

	private void LoadMovementDataForType(EMorphType morphType, IMorphData morphData)
	{
		if (morphData.BaseMovementSetting != null)
		{
			return;
		}
		Dictionary<EMorphType, int>? loadingMovementDataTypes = LoadingMovementDataTypes;
		if (loadingMovementDataTypes != null && loadingMovementDataTypes.ContainsKey(morphType))
		{
			return;
		}
		TSoftObjectPtr<UDataTable>? dtBaseMovementSetting = morphData.DtBaseMovementSetting;
		string text = ((dtBaseMovementSetting != null) ? ((FSoftObjectPtr)dtBaseMovementSetting).ToAssetPathName() : null);
		if (string.IsNullOrEmpty(text) || text == "None")
		{
			return;
		}
		if (LoadingMovementDataTypes == null)
		{
			LoadingMovementDataTypes = new Dictionary<EMorphType, int>();
		}
		bool isLoadFinish = false;
		int value = ResourceSystem.Instance.LoadAsync<UDataTable>(text, (Action<UDataTable, string>)((UDataTable? movementData, string _) =>
		{
			isLoadFinish = true;
			if (movementData != null && MorphDataMap?.GetValueOrDefault(morphType) == morphData)
			{
				morphData.BaseMovementSetting = movementData;
				if (MorphType == morphType)
				{
					UpdateMovementData();
				}
			}
			LoadingMovementDataTypes?.Remove(morphType);
		}), 100, "js_undefined");
		if (!isLoadFinish)
		{
			LoadingMovementDataTypes.Add(morphType, value);
		}
	}

	private void LoadCameraConfigForType(EMorphType morphType, IMorphData morphData)
	{
		if (morphData.CameraConfig != null)
		{
			return;
		}
		Dictionary<EMorphType, int>? loadingCameraConfigTypes = LoadingCameraConfigTypes;
		if (loadingCameraConfigTypes != null && loadingCameraConfigTypes.ContainsKey(morphType))
		{
			return;
		}
		TSoftObjectPtr<UDataTable>? dtCameraConfig = morphData.DtCameraConfig;
		string text = ((dtCameraConfig != null) ? ((FSoftObjectPtr)dtCameraConfig).ToAssetPathName() : null);
		if (string.IsNullOrEmpty(text) || text == "None")
		{
			return;
		}
		if (LoadingCameraConfigTypes == null)
		{
			LoadingCameraConfigTypes = new Dictionary<EMorphType, int>();
		}
		bool isLoadFinish = false;
		int value = ResourceSystem.Instance.LoadAsync<UDataTable>(text, (Action<UDataTable, string>)((UDataTable? cameraConfig, string _) =>
		{
			isLoadFinish = true;
			if (cameraConfig != null && MorphDataMap?.GetValueOrDefault(morphType) == morphData)
			{
				morphData.CameraConfig = cameraConfig;
				if (MorphType == morphType)
				{
					UpdateCameraConfig();
				}
			}
			LoadingCameraConfigTypes?.Remove(morphType);
		}), 100, "js_undefined");
		if (!isLoadFinish)
		{
			LoadingCameraConfigTypes.Add(morphType, value);
		}
	}

	private void LoadBpInputCompForType(EMorphType morphType, IMorphData morphData)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (morphData.InputComponent != null)
		{
			return;
		}
		Dictionary<EMorphType, int>? loadingBpInputTypes = LoadingBpInputTypes;
		if (loadingBpInputTypes != null && loadingBpInputTypes.ContainsKey(morphType))
		{
			return;
		}
		FSoftClassPath? inputComponentClass = morphData.InputComponentClass;
		string text = ((inputComponentClass != null) ? ((object)((FSoftObjectPath)inputComponentClass).AssetPathName/*cast due to constrained. prefix*/).ToString() : null);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (LoadingBpInputTypes == null)
		{
			LoadingBpInputTypes = new Dictionary<EMorphType, int>();
		}
		bool isLoadFinish = false;
		int value = ResourceSystem.Instance.LoadAsync<UClass>(text, (Action<UClass, string>)((UClass? val, string _) =>
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			isLoadFinish = true;
			TsBaseCharacter tsBaseCharacter = ActorComp?.Actor;
			if (tsBaseCharacter != null)
			{
				BP_InputBase_C bP_InputBase_C = ((AActor)tsBaseCharacter).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(val), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as BP_InputBase_C;
				bP_InputBase_C.OwnerActor = (ABaseCharacter?)(object)tsBaseCharacter;
				morphData.InputComponent = bP_InputBase_C;
				if (MorphType == morphType && ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>() != null)
				{
					(InputController.Instance.GetInputLayer(((ObjectBase)((EntityComponent)this).Entity).Id, EInputLayer.Character) as CharacterInputLayer)?.SetBpInputComp(bP_InputBase_C);
				}
			}
			LoadingBpInputTypes?.Remove(morphType);
		}), 100, "js_undefined");
		if (!isLoadFinish)
		{
			LoadingBpInputTypes.Add(morphType, value);
		}
	}

	private void LoadExtraBpInputCompForType(EMorphType morphType, IMorphData morphData)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (morphData.ExtraInputComponent != null)
		{
			return;
		}
		Dictionary<EMorphType, int>? loadingExtraBpInputTypes = LoadingExtraBpInputTypes;
		if (loadingExtraBpInputTypes != null && loadingExtraBpInputTypes.ContainsKey(morphType))
		{
			return;
		}
		FSoftClassPath? extraInputComponentClass = morphData.ExtraInputComponentClass;
		string text = ((extraInputComponentClass != null) ? ((object)((FSoftObjectPath)extraInputComponentClass).AssetPathName/*cast due to constrained. prefix*/).ToString() : null);
		if (string.IsNullOrEmpty(text) || text == "None")
		{
			return;
		}
		if (LoadingExtraBpInputTypes == null)
		{
			LoadingExtraBpInputTypes = new Dictionary<EMorphType, int>();
		}
		bool isLoadFinish = false;
		int value = ResourceSystem.Instance.LoadAsync<UClass>(text, (Action<UClass, string>)((UClass? inputComponentClass, string _) =>
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			isLoadFinish = true;
			TsBaseCharacter tsBaseCharacter = ActorComp?.Actor;
			if (tsBaseCharacter != null && ((UnrealObject)tsBaseCharacter).IsValid() && MorphDataMap?.GetValueOrDefault(morphType) == morphData && ((AActor)tsBaseCharacter).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(inputComponentClass), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) is BP_InputBase_C bP_InputBase_C)
			{
				bP_InputBase_C.OwnerActor = (ABaseCharacter?)(object)tsBaseCharacter;
				((UActorComponent)bP_InputBase_C).SetActive(false, false);
				morphData.ExtraInputComponent = bP_InputBase_C;
				if (MorphType == morphType)
				{
					((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>()?.RefreshMorphExtraBpInput(morphType);
				}
			}
			LoadingExtraBpInputTypes?.Remove(morphType);
		}), 100, "js_undefined");
		if (!isLoadFinish)
		{
			LoadingExtraBpInputTypes.Add(morphType, value);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterMorphComponent characterMorphComponent = (CharacterMorphComponent)(object)componentTemplate;
		MorphType = characterMorphComponent.MorphType;
		if (characterMorphComponent.MorphData == null)
		{
			MorphData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphData), "MorphData"))
		{
			return false;
		}
		IsEnableMorphInternal = characterMorphComponent.IsEnableMorphInternal;
		if (characterMorphComponent.MorphDataMap == null)
		{
			MorphDataMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphDataMap), "MorphDataMap"))
		{
			return false;
		}
		if (characterMorphComponent.MorphModelIdMap == null)
		{
			MorphModelIdMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphModelIdMap), "MorphModelIdMap"))
		{
			return false;
		}
		if (characterMorphComponent.MorphAssetMap == null)
		{
			MorphAssetMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphAssetMap), "MorphAssetMap"))
		{
			return false;
		}
		if (characterMorphComponent.MorphMontageMapByName == null)
		{
			MorphMontageMapByName = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphMontageMapByName), "MorphMontageMapByName"))
		{
			return false;
		}
		if (characterMorphComponent.MorphMontagePathMapByName == null)
		{
			MorphMontagePathMapByName = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphMontagePathMapByName), "MorphMontagePathMapByName"))
		{
			return false;
		}
		if (characterMorphComponent.MorphMontagePathMap == null)
		{
			MorphMontagePathMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphMontagePathMap), "MorphMontagePathMap"))
		{
			return false;
		}
		if (characterMorphComponent.SubPathNameMorphTypeMap == null)
		{
			SubPathNameMorphTypeMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SubPathNameMorphTypeMap), "SubPathNameMorphTypeMap"))
		{
			return false;
		}
		if (characterMorphComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (characterMorphComponent.RolePreloadComp == null)
		{
			RolePreloadComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RolePreloadComp), "RolePreloadComp"))
		{
			return false;
		}
		if (characterMorphComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterMorphComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterMorphComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterMorphComponent.CharacterAnimationComp == null)
		{
			CharacterAnimationComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterAnimationComp), "CharacterAnimationComp"))
		{
			return false;
		}
		if (characterMorphComponent.CharacterFloatingComp == null)
		{
			CharacterFloatingComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterFloatingComp), "CharacterFloatingComp"))
		{
			return false;
		}
		if (characterMorphComponent.MorphTagListenTasks == null)
		{
			MorphTagListenTasks = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphTagListenTasks), "MorphTagListenTasks"))
		{
			return false;
		}
		IsBackupBpCompParams = characterMorphComponent.IsBackupBpCompParams;
		IsBackupDefaultCapsule = characterMorphComponent.IsBackupDefaultCapsule;
		if (characterMorphComponent.LoadingBpInputTypes == null)
		{
			LoadingBpInputTypes = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LoadingBpInputTypes), "LoadingBpInputTypes"))
		{
			return false;
		}
		if (characterMorphComponent.LoadingExtraBpInputTypes == null)
		{
			LoadingExtraBpInputTypes = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LoadingExtraBpInputTypes), "LoadingExtraBpInputTypes"))
		{
			return false;
		}
		if (characterMorphComponent.LoadingMovementDataTypes == null)
		{
			LoadingMovementDataTypes = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LoadingMovementDataTypes), "LoadingMovementDataTypes"))
		{
			return false;
		}
		if (characterMorphComponent.LoadingCameraConfigTypes == null)
		{
			LoadingCameraConfigTypes = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LoadingCameraConfigTypes), "LoadingCameraConfigTypes"))
		{
			return false;
		}
		if (characterMorphComponent.CurrentCameraConfig == null)
		{
			CurrentCameraConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentCameraConfig), "CurrentCameraConfig"))
		{
			return false;
		}
		if (characterMorphComponent.TempVector == null)
		{
			TempVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		DefaultRadiusInternal = characterMorphComponent.DefaultRadiusInternal;
		DefaultHalfHeightInternal = characterMorphComponent.DefaultHalfHeightInternal;
		if (characterMorphComponent.DefaultAdjustableCapsuleParams == null)
		{
			DefaultAdjustableCapsuleParams = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultAdjustableCapsuleParams), "DefaultAdjustableCapsuleParams"))
		{
			return false;
		}
		if (characterMorphComponent.DefaultAdjustableCapsuleStringParams == null)
		{
			DefaultAdjustableCapsuleStringParams = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultAdjustableCapsuleStringParams), "DefaultAdjustableCapsuleStringParams"))
		{
			return false;
		}
		return true;
	}
}
