using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public static class MechaSystemUtil
{
	public static bool CreateMecha(ref SkeletalObserverHandle? handle, EUiModelUseWay useWay = EUiModelUseWay.MechaInMechaView)
	{
		return UiSceneManager.Instance.InitMechaSkeletalHandle(ref handle, useWay);
	}

	public static void DestroyMecha(SkeletalObserverHandle? handle)
	{
		UiSceneManager.Instance.DestroyMechaSkeletalHandle(handle);
	}

	public static UiModelBase? GetMechaModel(SkeletalObserverHandle? handle)
	{
		return handle?.Model;
	}

	public static void ShowMecha(SkeletalObserverHandle? handle, bool isShow)
	{
		(handle?.Model)?.CheckGetComponent<UiMechaLoadComponent>()?.SetShowIntent(isShow);
	}

	public static void AlignMechaToSceneCase(SkeletalObserverHandle? handle)
	{
		handle?.Model?.CheckGetComponent<UiModelActorComponent>()?.SetTransformByTag("RoleCase");
	}

	public static void SetMechaState(SkeletalObserverHandle? handle, EPerformanceMechaState mechaState)
	{
		(handle?.Model)?.CheckGetComponent<UiMechaStateMachineComponent>()?.SetState(mechaState);
	}

	public static void ForceSetMechaState(SkeletalObserverHandle? handle, EPerformanceMechaState mechaState, bool forceEnterLoop, bool forceBlend)
	{
		(handle?.Model)?.CheckGetComponent<UiMechaStateMachineComponent>()?.ForceSetState(mechaState, forceEnterLoop, forceBlend);
	}

	public static EMechaStateType GetPartStateType(EMechaPartType partType)
	{
		return partType switch
		{
			EMechaPartType.Head => EMechaStateType.MechaPartHead, 
			EMechaPartType.UpperBody => EMechaStateType.MechaPartUpperBody, 
			EMechaPartType.LowerBody => EMechaStateType.MechaPartLowerBody, 
			EMechaPartType.Weapon => EMechaStateType.MechaPartWeapon, 
			EMechaPartType.Propeller => EMechaStateType.MechaPartPropeller, 
			_ => EMechaStateType.None, 
		};
	}

	public static int GetDiyPresetCameraId(int modelId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
		if (mechaModelConfig.HasValue)
		{
			MechaModel value = mechaModelConfig.Value;
			return value.DiyPresetUiCamera;
		}
		return 0;
	}

	public static int GetMechaCameraId(int modelId, EMechaStateType state, bool isOverview = false, bool isMultiSelect = false)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
		if (!mechaModelConfig.HasValue)
		{
			return 0;
		}
		MechaModel value;
		if (isMultiSelect)
		{
			value = mechaModelConfig.Value;
			return value.PaintMultiUiCamera;
		}
		switch (state)
		{
		case EMechaStateType.MechaIdle:
			value = mechaModelConfig.Value;
			return value.PreviewUiCamera;
		case EMechaStateType.MechaDiy:
			value = mechaModelConfig.Value;
			return value.DiyUiCamera;
		default:
		{
			EMechaPartType? statePartType = GetStatePartType(state);
			if (!statePartType.HasValue)
			{
				return 0;
			}
			DicIntInt value2;
			if (isOverview)
			{
				int num = 0;
				while (true)
				{
					int num2 = num;
					value = mechaModelConfig.Value;
					if (num2 >= value.PaintUiCameraLength)
					{
						break;
					}
					value = mechaModelConfig.Value;
					Nullable val = value.PaintUiCamera(num);
					if (val.HasValue)
					{
						value2 = val.Value;
						if (value2.Key == (int)statePartType.Value)
						{
							value2 = val.Value;
							return value2.Value;
						}
					}
					num++;
				}
				return 0;
			}
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				value = mechaModelConfig.Value;
				if (num4 >= value.PartUiCameraLength)
				{
					break;
				}
				value = mechaModelConfig.Value;
				Nullable val2 = value.PartUiCamera(num3);
				if (val2.HasValue)
				{
					value2 = val2.Value;
					if (value2.Key == (int)statePartType.Value)
					{
						value2 = val2.Value;
						return value2.Value;
					}
				}
				num3++;
			}
			return 0;
		}
		}
	}

	private static EMechaPartType? GetStatePartType(EMechaStateType state)
	{
		return state switch
		{
			EMechaStateType.MechaPartHead => (EMechaPartType?)EMechaPartType.Head, 
			EMechaStateType.MechaPartUpperBody => EMechaPartType.UpperBody, 
			EMechaStateType.MechaPartLowerBody => EMechaPartType.LowerBody, 
			EMechaStateType.MechaPartWeapon => EMechaPartType.Weapon, 
			EMechaStateType.MechaPartPropeller => EMechaPartType.Propeller, 
			_ => null, 
		};
	}

	public static void LoadMecha(SkeletalObserverHandle? handle, MechaModelLoadParam param, Action<UiModelBase>? afterLoadCallBack = null)
	{
		UiModelBase model = handle?.Model;
		if (model == null)
		{
			return;
		}
		model.CheckGetComponent<UiMechaLoadComponent>()?.LoadMecha(NormalizeLoadParam(param), waitMeshStreaming: true, () =>
		{
			if (handle?.Model == model)
			{
				afterLoadCallBack?.Invoke(model);
			}
		});
	}

	public static void LoadMechaByData(SkeletalObserverHandle? handle, MechaSuitData suitData, Action<UiModelBase>? afterLoadCallBack = null)
	{
		MechaModelLoadParam param = BuildLoadParam(suitData);
		LoadMecha(handle, param, afterLoadCallBack);
	}

	public static void ReplaceMechaPart(SkeletalObserverHandle? handle, MechaPartLoadParam param, Action? afterLoadCallBack = null)
	{
		UiModelBase uiModelBase = handle?.Model;
		if (uiModelBase == null)
		{
			return;
		}
		UiMechaDataComponent uiMechaDataComponent = uiModelBase.CheckGetComponent<UiMechaDataComponent>();
		if (uiMechaDataComponent == null)
		{
			return;
		}
		MechaPartLoadParam mechaPartLoadParam = NormalizePartLoadParam(uiMechaDataComponent.MechaConfigId, param.PartTypeId, param);
		if (!(mechaPartLoadParam == null))
		{
			UiMechaPartComponent? uiMechaPartComponent = uiModelBase.CheckGetComponent<UiMechaPartComponent>();
			bool flag = uiMechaPartComponent?.IsPartModelReusable(mechaPartLoadParam.PartTypeId, mechaPartLoadParam.PartId) ?? false;
			uiMechaPartComponent?.ReplacePart(mechaPartLoadParam, afterLoadCallBack);
			if (!flag)
			{
				uiModelBase.CheckGetComponent<UiMechaAttachmentComponent>()?.ReloadPartAttachment(mechaPartLoadParam.PartTypeId);
			}
		}
	}

	public static SDecorationMechConfig? GetPartDecorationConfig(int partId, int index)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue && index >= 0)
		{
			MechaPart value = partConfig.Value;
			if (index < value.ModelIdsLength)
			{
				value = partConfig.Value;
				return GetDecorationConfig(value.ModelIds(index));
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("部件Id", partId);
		buffer[1] = ("模型下标", index);
		instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部件缺少UI模型配置", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public static int GetPartModelCount(int partId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (!partConfig.HasValue)
		{
			return 0;
		}
		MechaPart valueOrDefault = partConfig.GetValueOrDefault();
		return valueOrDefault.ModelIdsLength;
	}

	public static Nullable GetPartLguiPos(SkeletalObserverHandle? handle, int partTypeId)
	{
		return handle?.Model?.CheckGetComponent<UiMechaPartComponent>()?.GetPartLguiPos(partTypeId);
	}

	public static void PlayPartZoneHighlight(SkeletalObserverHandle? handle, List<int> partTypeIds, int zoneId)
	{
		UiMechaPartComponent uiMechaPartComponent = handle?.Model?.CheckGetComponent<UiMechaPartComponent>();
		if (uiMechaPartComponent != null)
		{
			uiMechaPartComponent.StopZoneHighlight();
			for (int i = 0; i < partTypeIds.Count; i++)
			{
				uiMechaPartComponent.PlayZoneHighlight(partTypeIds[i], zoneId);
			}
		}
	}

	public static void StopPartZoneHighlight(SkeletalObserverHandle? handle)
	{
		handle?.Model?.CheckGetComponent<UiMechaPartComponent>()?.StopZoneHighlight();
	}

	public static bool IsMechaStateLooping(SkeletalObserverHandle? handle, EPerformanceMechaState mechaState)
	{
		if (handle == null)
		{
			return false;
		}
		return handle.Model?.CheckGetComponent<UiMechaStateMachineComponent>()?.IsStateLooping(mechaState) == true;
	}

	public static bool IsMechaDiyLooping(SkeletalObserverHandle? handle)
	{
		if (handle == null)
		{
			return false;
		}
		return handle.Model?.CheckGetComponent<UiMechaStateMachineComponent>()?.IsDiyLooping() == true;
	}

	public static bool IsMechaSummoned()
	{
		EntityHandle? playerMecha = CharacterUtils.GetPlayerMecha();
		ETeamState? eTeamState;
		if (playerMecha == null)
		{
			eTeamState = null;
		}
		else
		{
			WorldEntity? entity = playerMecha.Entity;
			eTeamState = ((entity == null) ? ((ETeamState?)null) : ((Entity)entity).GetComponent<RoleTeamComponent>()?.GetTeamState());
		}
		ETeamState? eTeamState2 = eTeamState;
		if (eTeamState2.HasValue)
		{
			return eTeamState2 != ETeamState.UnderStage;
		}
		return false;
	}

	public static bool IsTrialMechaEntity(EntityHandle? entityHandle)
	{
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
		if (creatureDataComponent != null && creatureDataComponent.IsMecha())
		{
			return RoleUtils.IsTrialRole(creatureDataComponent.GetRoleId());
		}
		return false;
	}

	public static bool IsTrialMechaTeamItem(SceneTeamItem? teamItem)
	{
		if (teamItem != null && teamItem.IsMecha())
		{
			return RoleUtils.IsTrialRole(teamItem.GetConfigId);
		}
		return false;
	}

	public static bool IsCurrentOnTrialMecha()
	{
		return IsTrialMechaTeamItem(SceneTeamModel.Instance?.GetCurrentTeamItem);
	}

	public static bool IsPlayerMechaTrial()
	{
		return IsTrialMechaEntity(CharacterUtils.GetPlayerMecha());
	}

	public static bool TryGetMechaIdByEntity(EntityHandle? entityHandle, out int mechaId)
	{
		mechaId = 0;
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
		if (creatureDataComponent == null || !creatureDataComponent.IsMecha())
		{
			return false;
		}
		return TryGetMechaIdByEntityRoleId(creatureDataComponent.GetRoleId(), out mechaId);
	}

	public static bool IsMechaDiyForbidden()
	{
		if (IsMechaSummoned())
		{
			return HasDisableMechaDiyTag();
		}
		return false;
	}

	private static bool HasDisableMechaDiyTag()
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.CheckGetComponent<BaseTagComponent>() : null);
			}
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("DisableMechaDiyTags");
		if (baseTagComponent == null || stringArrayConfig == null)
		{
			return false;
		}
		foreach (string item in stringArrayConfig)
		{
			if (!string.IsNullOrEmpty(item) && baseTagComponent.HasTag(GameplayTagUtils.GetTagIdByName(item)))
			{
				return true;
			}
		}
		return false;
	}

	public static SDecorationMechConfig? GetAttachmentDecorationConfig(int partId, int index)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue && index >= 0)
		{
			MechaPart value = partConfig.Value;
			if (index < value.AttachmentModelIdsLength)
			{
				value = partConfig.Value;
				return GetDecorationConfig(value.AttachmentModelIds(index));
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("部件Id", partId);
		buffer[1] = ("附属物下标", index);
		instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部件缺少附属物配置", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public static int GetAttachmentModelCount(int partId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (!partConfig.HasValue)
		{
			return 0;
		}
		MechaPart valueOrDefault = partConfig.GetValueOrDefault();
		return valueOrDefault.AttachmentModelIdsLength;
	}

	private static SDecorationMechConfig? GetDecorationConfig(int modelId)
	{
		return DataTableUtil.GetDataTableRowFromName<SDecorationMechConfig>(EDataTable.DecorationMechConfig, modelId.ToString());
	}

	public static string GetChromaMaterialPath(int chromaId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable chromaConfig = MechaSystemConfig.Instance.GetChromaConfig(chromaId);
		if (!chromaConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "取不到机甲炫彩配置", new ReadOnlySpan<(string, object)>(("炫彩Id", (object)chromaId)));
			return string.Empty;
		}
		MechaChroma value = chromaConfig.Value;
		return value.MaterialPath ?? string.Empty;
	}

	public static string GetPartDefaultMaterialPath(int partId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue)
		{
			MechaPart value = partConfig.Value;
			return UiModelUtil.GetValidAssetPath(value.DefaultMaterial ?? string.Empty);
		}
		return string.Empty;
	}

	public static List<string> GetPartZoneHighlightEffects(int partId, int zoneId)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (!partConfig.HasValue)
		{
			return list;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			MechaPart value = partConfig.Value;
			if (num2 >= value.ZoneHighlightEffectsLength)
			{
				break;
			}
			value = partConfig.Value;
			Nullable val = value.ZoneHighlightEffects(num);
			if (val.HasValue)
			{
				DicIntStringArray value2 = val.Value;
				if (value2.Key == zoneId)
				{
					value2 = val.Value;
					Nullable value3 = value2.Value;
					if (!value3.HasValue)
					{
						break;
					}
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						StringArray value4 = value3.Value;
						if (num4 < value4.ArrayStringLength)
						{
							value4 = value3.Value;
							string text = value4.ArrayString(num3);
							if (!string.IsNullOrEmpty(text))
							{
								list.Add(text);
							}
							num3++;
							continue;
						}
						break;
					}
					break;
				}
			}
			num++;
		}
		return list;
	}

	public static int GetPartZoneMaterialIndex(int partId, int zoneId)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (!partConfig.HasValue)
		{
			return zoneId;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			MechaPart value = partConfig.Value;
			if (num2 >= value.ZoneMaterialIndexLength)
			{
				break;
			}
			value = partConfig.Value;
			Nullable val = value.ZoneMaterialIndex(num);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				if (value2.Key == zoneId)
				{
					value2 = val.Value;
					return value2.Value;
				}
			}
			num++;
		}
		return zoneId;
	}

	public static int[] GetPartMaterialZoneColors(int partId, int[] zoneColors)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue)
		{
			MechaPart value = partConfig.Value;
			if (value.ZoneMaterialIndexLength > 0)
			{
				int num = zoneColors.Length;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					value = partConfig.Value;
					if (num3 >= value.ZoneMaterialIndexLength)
					{
						break;
					}
					value = partConfig.Value;
					Nullable val = value.ZoneMaterialIndex(num2);
					if (val.HasValue)
					{
						DicIntInt value2 = val.Value;
						if (value2.Value > num)
						{
							value2 = val.Value;
							num = value2.Value;
						}
					}
					num2++;
				}
				int[] array = new int[num];
				for (int i = 0; i < zoneColors.Length; i++)
				{
					int num4 = GetPartZoneMaterialIndex(partId, i + 1) - 1;
					if (num4 >= 0 && num4 < num)
					{
						array[num4] = zoneColors[i];
					}
				}
				return array;
			}
		}
		return zoneColors;
	}

	public static FLinearColor GetDyeColorValue(int dyeColorId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (dyeColorId == 0)
		{
			return FLinearColor.White;
		}
		Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(dyeColorId);
		if (!dyeColorConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "取不到机甲染色配置", new ReadOnlySpan<(string, object)>(("染色Id", (object)dyeColorId)));
			return FLinearColor.White;
		}
		MechaDyeColor value = dyeColorConfig.Value;
		string colorValue = value.ColorValue;
		if (string.IsNullOrEmpty(colorValue))
		{
			return FLinearColor.White;
		}
		FColor val = FColor.FromHex(colorValue);
		return new FLinearColor(ref val);
	}

	public static FColor GetDyeColorDisplayColor(int dyeColorId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		FLinearColor val = GetDyeColorValue(dyeColorId);
		FColor val2 = val.ToFColor(true);
		val = val2.ReinterpretAsLinear();
		return val.ToFColor(true);
	}

	public static FColor GetDyeColorDisplayColor(string colorValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		FColor val = FColor.FromHex(colorValue);
		FLinearColor val2 = val.ReinterpretAsLinear();
		return val2.ToFColor(true);
	}

	private static MechaModelLoadParam NormalizeLoadParam(MechaModelLoadParam param)
	{
		Dictionary<int, MechaPartLoadParam> dictionary = new Dictionary<int, MechaPartLoadParam>(5);
		if (param.Parts != null)
		{
			for (int i = 0; i < param.Parts.Count; i++)
			{
				dictionary[param.Parts[i].PartTypeId] = param.Parts[i];
			}
		}
		List<MechaPartLoadParam> list = new List<MechaPartLoadParam>(5);
		for (int j = 1; j <= 5; j++)
		{
			MechaPartLoadParam source = (dictionary.TryGetValue(j, out var value) ? value : null);
			MechaPartLoadParam mechaPartLoadParam = NormalizePartLoadParam(param.ModelId, j, source);
			if (mechaPartLoadParam != null)
			{
				list.Add(mechaPartLoadParam);
			}
		}
		return param with
		{
			Parts = list
		};
	}

	public static MechaPartLoadParam? NormalizePartLoadParam(int modelId, int partTypeId, MechaPartLoadParam? source)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = NormalizePartConfig(modelId, partTypeId, source?.PartId ?? 0);
		if (!val.HasValue)
		{
			return null;
		}
		int num = NormalizeChromaId(modelId, val.Value, source?.ChromaId ?? 0);
		int[] array = ((num != 0) ? null : NormalizeZoneColors(modelId, val.Value, source?.ZoneColors));
		if (num == 0 && array == null)
		{
			array = BuildDefaultZoneColors(val.Value);
		}
		MechaPartLoadParam mechaPartLoadParam = new MechaPartLoadParam
		{
			PartTypeId = partTypeId
		};
		MechaPart value = val.Value;
		mechaPartLoadParam.PartId = value.Id;
		mechaPartLoadParam.ChromaId = num;
		mechaPartLoadParam.ZoneColors = array;
		return mechaPartLoadParam;
	}

	private static Nullable NormalizePartConfig(int modelId, int partTypeId, int partId)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		if (partId == 0)
		{
			return GetDefaultPart(modelId, partTypeId);
		}
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (!partConfig.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("机体Id", modelId);
			buffer[1] = ("部位Id", partTypeId);
			buffer[2] = ("部件Id", partId);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部件配置不存在，回落默认部件", (ReadOnlySpan<(string, object)>)buffer);
			return GetDefaultPart(modelId, partTypeId);
		}
		MechaPart value = partConfig.Value;
		if (value.PartTypeId != partTypeId)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("部位Id", partTypeId);
			buffer2[1] = ("部件Id", partId);
			ref(string, object) reference = ref buffer2[2];
			value = partConfig.Value;
			reference = ("配表部位Id", value.PartTypeId);
			instance2.Error((ELogModule)357, (ELogAuthor)98, "机甲部件与部位不匹配，回落默认部件", (ReadOnlySpan<(string, object)>)buffer2);
			return GetDefaultPart(modelId, partTypeId);
		}
		value = partConfig.Value;
		if (!IsIdAllowed(value.GetLimitModelsArray(), modelId))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("机体Id", modelId);
			buffer3[1] = ("部位Id", partTypeId);
			buffer3[2] = ("部件Id", partId);
			instance3.Error((ELogModule)357, (ELogAuthor)98, "机甲部件不允许装配到该机体，回落默认部件", (ReadOnlySpan<(string, object)>)buffer3);
			return GetDefaultPart(modelId, partTypeId);
		}
		return partConfig;
	}

	private static int NormalizeChromaId(int modelId, MechaPart partConfig, int chromaId)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (chromaId == 0)
		{
			return 0;
		}
		if (!partConfig.SupportChroma || Array.IndexOf(partConfig.GetDisabledChromasArray(), chromaId) >= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("部件Id", partConfig.Id);
			buffer[1] = ("炫彩Id", chromaId);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部件不支持该炫彩，回落默认涂装", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		Nullable chromaConfig = MechaSystemConfig.Instance.GetChromaConfig(chromaId);
		if (!chromaConfig.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("部件Id", partConfig.Id);
			buffer2[1] = ("炫彩Id", chromaId);
			instance2.Error((ELogModule)357, (ELogAuthor)98, "机甲炫彩配置不存在，回落默认涂装", (ReadOnlySpan<(string, object)>)buffer2);
			return 0;
		}
		MechaChroma value = chromaConfig.Value;
		if (IsIdAllowed(value.GetLimitPartIdsArray(), partConfig.Id))
		{
			value = chromaConfig.Value;
			if (IsIdAllowed(value.GetLimitModelsArray(), modelId))
			{
				return chromaId;
			}
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
		buffer3[0] = ("机体Id", modelId);
		buffer3[1] = ("部件Id", partConfig.Id);
		buffer3[2] = ("炫彩Id", chromaId);
		instance3.Error((ELogModule)357, (ELogAuthor)98, "机甲炫彩不允许用于该部件，回落默认涂装", (ReadOnlySpan<(string, object)>)buffer3);
		return 0;
	}

	private static int[]? NormalizeZoneColors(int modelId, MechaPart partConfig, int[]? zoneColors)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (zoneColors == null)
		{
			return null;
		}
		int[] array = null;
		int dyeZoneCount = GetDyeZoneCount();
		int num = Math.Min(zoneColors.Length, dyeZoneCount);
		for (int i = 0; i < num; i++)
		{
			int num2 = zoneColors[i];
			if (num2 != 0 && IsDyeColorValid(modelId, partConfig, i + 1, num2))
			{
				if (array == null)
				{
					array = new int[dyeZoneCount];
				}
				array[i] = num2;
			}
		}
		return array;
	}

	private static bool IsDyeColorValid(int modelId, MechaPart partConfig, int zoneId, int dyeColorId)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		if (Array.IndexOf(partConfig.GetDisabledDyeColorsArray(), dyeColorId) >= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("部件Id", partConfig.Id);
			buffer[1] = ("染色Id", dyeColorId);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部件禁用了该染色，已丢弃", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(dyeColorId);
		if (!dyeColorConfig.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("部件Id", partConfig.Id);
			buffer2[1] = ("染色Id", dyeColorId);
			instance2.Error((ELogModule)357, (ELogAuthor)98, "机甲染色配置不存在，已丢弃", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		MechaDyeColor value = dyeColorConfig.Value;
		if (value.ZoneId != zoneId)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
			buffer3[0] = ("部件Id", partConfig.Id);
			buffer3[1] = ("染色Id", dyeColorId);
			buffer3[2] = ("分区Id", zoneId);
			ref(string, object) reference = ref buffer3[3];
			value = dyeColorConfig.Value;
			reference = ("配表分区Id", value.ZoneId);
			instance3.Error((ELogModule)357, (ELogAuthor)98, "机甲染色与分区不匹配，已丢弃", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		value = dyeColorConfig.Value;
		int partTypeId = value.PartTypeId;
		if (partTypeId != 0 && partTypeId != partConfig.PartTypeId)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("部件Id", partConfig.Id);
			buffer4[1] = ("染色Id", dyeColorId);
			buffer4[2] = ("配表部位Id", partTypeId);
			instance4.Error((ELogModule)357, (ELogAuthor)98, "机甲染色与部位不匹配，已丢弃", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		value = dyeColorConfig.Value;
		if (IsIdAllowed(value.GetLimitPartIdsArray(), partConfig.Id))
		{
			value = dyeColorConfig.Value;
			if (IsIdAllowed(value.GetLimitModelsArray(), modelId))
			{
				return true;
			}
		}
		Log instance5 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer5 = default;
		buffer5[0] = ("机体Id", modelId);
		buffer5[1] = ("部件Id", partConfig.Id);
		buffer5[2] = ("染色Id", dyeColorId);
		instance5.Error((ELogModule)357, (ELogAuthor)98, "机甲染色不允许用于该部件，已丢弃", (ReadOnlySpan<(string, object)>)buffer5);
		return false;
	}

	private static int[]? BuildDefaultZoneColors(MechaPart partConfig)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		int[] array = null;
		int dyeZoneCount = GetDyeZoneCount();
		for (int i = 0; i < partConfig.DefaultDyeColorsLength; i++)
		{
			int num = partConfig.DefaultDyeColors(i);
			Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(num);
			if (!dyeColorConfig.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("部件Id", partConfig.Id);
				buffer[1] = ("染色Id", num);
				instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部件默认染色配置不存在", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			MechaDyeColor value = dyeColorConfig.Value;
			int num2 = value.ZoneId - 1;
			if (num2 < 0 || num2 >= dyeZoneCount)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("部件Id", partConfig.Id);
				buffer2[1] = ("染色Id", num);
				ref(string, object) reference = ref buffer2[2];
				value = dyeColorConfig.Value;
				reference = ("分区Id", value.ZoneId);
				instance2.Error((ELogModule)357, (ELogAuthor)98, "机甲部件默认染色的分区Id越界", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				if (array == null)
				{
					array = new int[dyeZoneCount];
				}
				array[num2] = num;
			}
		}
		return array;
	}

	private static bool IsIdAllowed(int[] limitIds, int id)
	{
		if (limitIds.Length != 0)
		{
			return Array.IndexOf(limitIds, id) >= 0;
		}
		return true;
	}

	public static MechaModelLoadParam BuildLoadParam(MechaSuitData suitData)
	{
		List<MechaPartLoadParam> list = new List<MechaPartLoadParam>(5);
		for (int i = 1; i <= 5; i++)
		{
			int partId = suitData.GetPartId(i);
			if (partId != 0)
			{
				MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
				list.Add(new MechaPartLoadParam
				{
					PartTypeId = i,
					PartId = partId,
					ChromaId = (partPaint?.GetChromaId() ?? 0),
					ZoneColors = partPaint?.GetZoneColors()
				});
			}
		}
		return new MechaModelLoadParam
		{
			ModelId = suitData.GetModelId(),
			Parts = list
		};
	}

	public static bool HasAnyApplicablePresetContent(MechaSuitData suitData)
	{
		MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
		for (int i = 1; i <= 5; i++)
		{
			int partId = suitData.GetPartId(i);
			if (partId == 0)
			{
				continue;
			}
			if (diyData.IsPartOwned(partId))
			{
				return true;
			}
			MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
			if (partPaint == null || !HasAppliedPartPaint(suitData, partId))
			{
				continue;
			}
			int chromaId = partPaint.GetChromaId();
			if (chromaId != 0)
			{
				if (diyData.IsChromaOwned(chromaId))
				{
					return true;
				}
				continue;
			}
			int[] zoneColors = partPaint.GetZoneColors();
			foreach (int num in zoneColors)
			{
				if (num != 0 && diyData.IsDyeColorOwned(num))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasAnyApplicablePresetContent(MechaPresetPlanData preset)
	{
		if (!preset.HasPartRows)
		{
			return HasAnyApplicablePresetContent(preset.GetSuitData());
		}
		MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
		for (int i = 1; i <= 5; i++)
		{
			if (preset.TryGetPartRow(i, out var row))
			{
				if (row.PartId != 0 && diyData.IsPartOwned(row.PartId))
				{
					return true;
				}
				if (HasAnyOwnedRowPaint(diyData, row))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool HasAnyOwnedRowPaint(MechaDiyData diyData, MechaPresetPartRow row)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (row.ChromaId != 0)
		{
			return diyData.IsChromaOwned(row.ChromaId);
		}
		if (row.ZoneColors == null)
		{
			return false;
		}
		Nullable val = ((row.PartId != 0) ? MechaSystemConfig.Instance.GetPartConfig(row.PartId) : ((Nullable)null));
		for (int i = 0; i < row.ZoneColors.Length; i++)
		{
			int num = row.ZoneColors[i];
			if (num != 0 && (!val.HasValue || num != GetDefaultZoneColorId(val.Value, i + 1)) && diyData.IsDyeColorOwned(num))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasUnownedPresetContent(MechaSuitData suitData)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		MechaDiyData diyData = MechaSystemModel.Instance.GetDiyData();
		for (int i = 1; i <= 5; i++)
		{
			int partId = suitData.GetPartId(i);
			if (partId == 0)
			{
				continue;
			}
			if (!diyData.IsPartOwned(partId))
			{
				return true;
			}
			MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
			if (partPaint == null || !HasAppliedPartPaint(suitData, partId))
			{
				continue;
			}
			int chromaId = partPaint.GetChromaId();
			if (chromaId != 0)
			{
				if (!diyData.IsChromaOwned(chromaId))
				{
					return true;
				}
				continue;
			}
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
			if (!partConfig.HasValue)
			{
				continue;
			}
			int[] zoneColors = partPaint.GetZoneColors();
			int num = Math.Min(zoneColors.Length, GetDyeZoneCount());
			for (int j = 0; j < num; j++)
			{
				int num2 = zoneColors[j];
				if (num2 != 0 && num2 != GetDefaultZoneColorId(partConfig.Value, j + 1) && !diyData.IsDyeColorOwned(num2))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void LoadMechaByPreset(SkeletalObserverHandle? handle, int presetId, Action<UiModelBase>? afterLoadCallBack = null)
	{
		if (!MechaSystemConfig.Instance.GetMechaPresetConfig(presetId).HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲预设配置不存在", new ReadOnlySpan<(string, object)>(("预设Id", (object)presetId)));
			return;
		}
		MechaSuitData mechaSuitData = BuildSuitDataFromPreset(presetId);
		if (mechaSuitData != null)
		{
			LoadMechaByData(handle, mechaSuitData, afterLoadCallBack);
		}
	}

	public static MechaSuitData BuildDefaultSuitData(int modelId)
	{
		MechaSuitData mechaSuitData = new MechaSuitData(modelId);
		for (int i = 1; i <= 5; i++)
		{
			mechaSuitData.SetPartId(i, 0);
		}
		return mechaSuitData;
	}

	public static MechaSuitData? BuildSuitDataFromPreset(int presetId)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaPresetConfig = MechaSystemConfig.Instance.GetMechaPresetConfig(presetId);
		if (!mechaPresetConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲预设配置不存在", new ReadOnlySpan<(string, object)>(("预设Id", (object)presetId)));
			return null;
		}
		IReadOnlyList<MechaPresetPart> presetPartConfigList = MechaSystemConfig.Instance.GetPresetPartConfigList(presetId);
		if (presetPartConfigList == null || presetPartConfigList.Count <= 0)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲预设没有部件配置", new ReadOnlySpan<(string, object)>(("预设Id", (object)presetId)));
			return null;
		}
		MechaPreset value = mechaPresetConfig.Value;
		MechaSuitData mechaSuitData = new MechaSuitData(value.ModelId);
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < presetPartConfigList.Count; i++)
		{
			MechaPresetPart row = presetPartConfigList[i];
			if (!hashSet.Add(row.PartTypeId))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("预设Id", presetId);
				buffer[1] = ("行Id", row.Id);
				buffer[2] = ("部位Id", row.PartTypeId);
				buffer[3] = ("部件Id", row.PartId);
				instance.Error((ELogModule)357, (ELogAuthor)98, "机甲预设同一部位配了多个部件，后一行已丢弃", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				mechaSuitData.SetAppearance(row.PartTypeId, row.PartId, row.ChromaId, BuildDyeZoneColors(row));
			}
		}
		return mechaSuitData;
	}

	public static int[]? BuildDyeZoneColors(MechaPresetPart row)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		int[] array = null;
		int dyeZoneCount = GetDyeZoneCount();
		for (int i = 0; i < row.DyeZoneColorsLength; i++)
		{
			Nullable val = row.DyeZoneColors(i);
			if (!val.HasValue)
			{
				continue;
			}
			DicIntInt value = val.Value;
			int key = value.Key;
			if (key < 1 || key > dyeZoneCount)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("行Id", row.Id);
				buffer[1] = ("分区Id", key);
				ref(string, object) reference = ref buffer[2];
				value = val.Value;
				reference = ("染色Id", value.Value);
				instance.Error((ELogModule)357, (ELogAuthor)98, "机甲预设染色的分区Id越界，已丢弃", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				if (array == null)
				{
					array = new int[dyeZoneCount];
				}
				int[] array2 = array;
				int num = key - 1;
				value = val.Value;
				array2[num] = value.Value;
			}
		}
		return array;
	}

	public static bool IsTrialMechaId(int mechaId)
	{
		if (mechaId > 0)
		{
			return mechaId < 10000000;
		}
		return false;
	}

	public static bool TryGetMechaIdByEntityRoleId(int entityRoleId, out int mechaId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		mechaId = 0;
		if (entityRoleId <= 0)
		{
			return false;
		}
		if (RoleUtils.IsTrialRole(entityRoleId))
		{
			Nullable trialMechaConfigByRoleId = MechaSystemConfig.Instance.GetTrialMechaConfigByRoleId(entityRoleId);
			if (!trialMechaConfigByRoleId.HasValue)
			{
				return false;
			}
			TrialMecha value = trialMechaConfigByRoleId.Value;
			mechaId = value.Id;
			return mechaId > 0;
		}
		mechaId = MechaSystemConfig.Instance.GetModelIdByBindRoleId(entityRoleId);
		return mechaId > 0;
	}

	public static int GetEntityRoleIdByMechaId(int mechaId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (mechaId <= 0)
		{
			return 0;
		}
		if (IsTrialMechaId(mechaId))
		{
			Nullable trialMechaConfig = MechaSystemConfig.Instance.GetTrialMechaConfig(mechaId);
			if (!trialMechaConfig.HasValue)
			{
				return 0;
			}
			TrialMecha valueOrDefault = trialMechaConfig.GetValueOrDefault();
			return valueOrDefault.BindToTrialRole;
		}
		return MechaSystemConfig.Instance.GetBindRoleId(mechaId);
	}

	public static int GetTrialMechaIdByTrialRoleId(int trialRoleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialMechaConfigByRoleId = MechaSystemConfig.Instance.GetTrialMechaConfigByRoleId(trialRoleId);
		if (!trialMechaConfigByRoleId.HasValue)
		{
			return 0;
		}
		TrialMecha valueOrDefault = trialMechaConfigByRoleId.GetValueOrDefault();
		return valueOrDefault.Id;
	}

	public static int GetModelIdByMechaId(int mechaId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (mechaId <= 0)
		{
			return 0;
		}
		if (IsTrialMechaId(mechaId))
		{
			Nullable trialMechaConfig = MechaSystemConfig.Instance.GetTrialMechaConfig(mechaId);
			if (!trialMechaConfig.HasValue)
			{
				return 0;
			}
			TrialMecha valueOrDefault = trialMechaConfig.GetValueOrDefault();
			return valueOrDefault.ModelId;
		}
		return mechaId;
	}

	public static int GetMaxLevel(int modelId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaLevel> mechaLevelConfigList = MechaSystemConfig.Instance.GetMechaLevelConfigList(modelId);
		if (mechaLevelConfigList == null || mechaLevelConfigList.Count <= 0)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲找不到等级配置，取不到等级上限", new ReadOnlySpan<(string, object)>(("机体Id", (object)modelId)));
			return 1;
		}
		int num = 1;
		for (int i = 0; i < mechaLevelConfigList.Count; i++)
		{
			MechaLevel val = mechaLevelConfigList[i];
			int level = val.Level;
			if (level > num)
			{
				num = level;
			}
		}
		return num;
	}

	public static Nullable GetBaseProperty(int modelId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
		if (!mechaModelConfig.HasValue)
		{
			return null;
		}
		MechaSystemConfig instance = MechaSystemConfig.Instance;
		MechaModel value = mechaModelConfig.Value;
		Nullable roleInfoConfig = instance.GetRoleInfoConfig(value.BindToRole);
		if (!roleInfoConfig.HasValue)
		{
			return null;
		}
		MechaSystemConfig instance2 = MechaSystemConfig.Instance;
		RoleInfo value2 = roleInfoConfig.Value;
		return instance2.GetBasePropertyConfig(value2.PropertyId);
	}

	public static int GetDyeZoneCount()
	{
		return MechaSystemConfig.Instance.GetDyeZoneConfigList()?.Count ?? 0;
	}

	public static Nullable GetDefaultPart(int modelId, int partTypeId)
	{
		int defaultPartId = MechaSystemConfig.Instance.GetDefaultPartId(modelId, partTypeId);
		if (defaultPartId == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("机体Id", modelId);
			buffer[1] = ("部位Id", partTypeId);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机体缺少默认部件配置", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return MechaSystemConfig.Instance.GetPartConfig(defaultPartId);
	}

	public static bool CanEquipPart(MechaSuitData suitData, int partTypeId, int partId)
	{
		return GetConflictPartId(suitData, partTypeId, partId) == 0;
	}

	public static bool IsPartMatchModel(int modelId, MechaPart partConfig)
	{
		for (int i = 0; i < partConfig.LimitModelsLength; i++)
		{
			if (partConfig.LimitModels(i) == modelId)
			{
				return true;
			}
		}
		return partConfig.LimitModelsLength == 0;
	}

	public static bool IsPartTypeDiyBanned(int modelId, int partTypeId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
		if (!mechaModelConfig.HasValue)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			MechaModel value = mechaModelConfig.Value;
			if (num2 >= value.BanDiyPartTypeLength)
			{
				break;
			}
			value = mechaModelConfig.Value;
			if (value.BanDiyPartType(num) == partTypeId)
			{
				return true;
			}
			num++;
		}
		return false;
	}

	public static bool CanDyePart(int modelId, Nullable partConfig)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (partConfig.HasValue)
		{
			MechaPart val = partConfig.GetValueOrDefault();
			if (val.SupportDyeColor)
			{
				val = partConfig.Value;
				return !IsPartTypeDiyBanned(modelId, val.PartTypeId);
			}
		}
		return false;
	}

	public static bool CanChromaPart(int modelId, Nullable partConfig)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (MechaSystemConfig.Instance.PaintChromaEnabled && partConfig.HasValue)
		{
			MechaPart val = partConfig.GetValueOrDefault();
			if (val.SupportChroma)
			{
				val = partConfig.Value;
				return !IsPartTypeDiyBanned(modelId, val.PartTypeId);
			}
		}
		return false;
	}

	public static bool CanPaintPart(int modelId, int partId)
	{
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (!CanDyePart(modelId, partConfig))
		{
			return CanChromaPart(modelId, partConfig);
		}
		return true;
	}

	public static bool IsDyeColorAvailable(int modelId, MechaPart partConfig, int zoneId, int dyeColorId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (Array.IndexOf(partConfig.GetDisabledDyeColorsArray(), dyeColorId) >= 0)
		{
			return false;
		}
		Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(dyeColorId);
		if (dyeColorConfig.HasValue)
		{
			MechaDyeColor value = dyeColorConfig.Value;
			if (value.ZoneId == zoneId)
			{
				value = dyeColorConfig.Value;
				int partTypeId = value.PartTypeId;
				if (partTypeId != 0 && partTypeId != partConfig.PartTypeId)
				{
					return false;
				}
				value = dyeColorConfig.Value;
				if (IsIdAllowed(value.GetLimitPartIdsArray(), partConfig.Id))
				{
					value = dyeColorConfig.Value;
					return IsIdAllowed(value.GetLimitModelsArray(), modelId);
				}
				return false;
			}
		}
		return false;
	}

	public static int GetDyeConflictZoneId(MechaSuitData suitData, int partId, int zoneId, int dyeColorId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(dyeColorId);
		if (!dyeColorConfig.HasValue)
		{
			return 0;
		}
		MechaDyeColor value = dyeColorConfig.Value;
		int[] conflictIdsArray = value.GetConflictIdsArray();
		if (conflictIdsArray.Length == 0)
		{
			return 0;
		}
		MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
		if (partPaint == null)
		{
			return 0;
		}
		int dyeZoneCount = GetDyeZoneCount();
		for (int i = 1; i <= dyeZoneCount; i++)
		{
			if (i != zoneId)
			{
				int zoneColor = partPaint.GetZoneColor(i);
				if (zoneColor != 0 && Array.IndexOf(conflictIdsArray, zoneColor) >= 0)
				{
					return i;
				}
			}
		}
		return 0;
	}

	public static bool HasAppliedPartPaint(MechaSuitData suitData, int partId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partPaint == null || !partConfig.HasValue)
		{
			return false;
		}
		if (partPaint.GetChromaId() != 0)
		{
			return true;
		}
		int dyeZoneCount = GetDyeZoneCount();
		for (int i = 1; i <= dyeZoneCount; i++)
		{
			if (partPaint.GetZoneColor(i) != GetDefaultZoneColorId(partConfig.Value, i))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasAppliedPartChroma(MechaSuitData suitData, int partId)
	{
		int? num = suitData.GetPartPaint(partId)?.GetChromaId();
		if (num.HasValue)
		{
			return num.GetValueOrDefault() > 0;
		}
		return false;
	}

	public static bool HasAppliedPartDye(MechaSuitData suitData, int partId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partPaint == null || !partConfig.HasValue || partPaint.GetChromaId() != 0)
		{
			return false;
		}
		int dyeZoneCount = GetDyeZoneCount();
		for (int i = 1; i <= dyeZoneCount; i++)
		{
			if (partPaint.GetZoneColor(i) != GetDefaultZoneColorId(partConfig.Value, i))
			{
				return true;
			}
		}
		return false;
	}

	public static int GetDefaultZoneColorId(MechaPart partConfig, int zoneId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		for (int i = 0; i < partConfig.DefaultDyeColorsLength; i++)
		{
			int num = partConfig.DefaultDyeColors(i);
			Nullable dyeColorConfig = MechaSystemConfig.Instance.GetDyeColorConfig(num);
			if (dyeColorConfig.HasValue)
			{
				MechaDyeColor valueOrDefault = dyeColorConfig.GetValueOrDefault();
				if (valueOrDefault.ZoneId == zoneId)
				{
					result = num;
				}
			}
		}
		return result;
	}

	public static int[] FillDefaultZoneColors(MechaPart partConfig, IReadOnlyList<int>? zoneColors)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int dyeZoneCount = GetDyeZoneCount();
		int[] array = new int[dyeZoneCount];
		for (int i = 0; i < dyeZoneCount; i++)
		{
			int num = ((zoneColors != null && i < zoneColors.Count) ? zoneColors[i] : 0);
			array[i] = ((num != 0) ? num : GetDefaultZoneColorId(partConfig, i + 1));
		}
		return array;
	}

	public static HashSet<int> GetOtherPartDefaultDyeColorIds(int partId)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 1; i <= 5; i++)
		{
			IReadOnlyList<MechaPart> partConfigListByPartType = MechaSystemConfig.Instance.GetPartConfigListByPartType(i);
			if (partConfigListByPartType == null)
			{
				continue;
			}
			for (int j = 0; j < partConfigListByPartType.Count; j++)
			{
				MechaPart val = partConfigListByPartType[j];
				if (val.Id != partId)
				{
					for (int k = 0; k < val.DefaultDyeColorsLength; k++)
					{
						hashSet.Add(val.DefaultDyeColors(k));
					}
				}
			}
		}
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue)
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			for (int l = 0; l < valueOrDefault.DefaultDyeColorsLength; l++)
			{
				hashSet.Remove(valueOrDefault.DefaultDyeColors(l));
			}
		}
		return hashSet;
	}

	public static int GetConflictPartId(MechaSuitData suitData, int partTypeId, int partId)
	{
		return GetConflictPartId(suitData, partTypeId, partId, null);
	}

	public static int GetConflictPartId(MechaSuitData suitData, int partTypeId, int partId, IReadOnlyDictionary<EMechaPartType, int>? previewedPartIds)
	{
		int[] partConflictGroups = GetPartConflictGroups(partId);
		if (partConflictGroups.Length == 0)
		{
			return 0;
		}
		for (int i = 1; i <= 5; i++)
		{
			if (i == partTypeId)
			{
				continue;
			}
			int num = previewedPartIds?.GetValueOrDefault((EMechaPartType)i, 0) ?? 0;
			if (num == 0)
			{
				num = suitData.GetPartId(i);
			}
			if (num != 0)
			{
				if (IsGroupsConflict(partConflictGroups, GetPartConflictGroups(num)))
				{
					return num;
				}
				int num2 = suitData.GetPartPaint(num)?.GetChromaId() ?? 0;
				if (num2 != 0 && IsGroupsConflict(partConflictGroups, GetChromaConflictGroups(num2)))
				{
					return num;
				}
			}
		}
		return 0;
	}

	public static bool CanPaintChroma(MechaSuitData suitData, int partId, int chromaId)
	{
		int[] chromaConflictGroups = GetChromaConflictGroups(chromaId);
		if (chromaConflictGroups.Length == 0)
		{
			return true;
		}
		for (int i = 1; i <= 5; i++)
		{
			int partId2 = suitData.GetPartId(i);
			if (partId2 == 0)
			{
				continue;
			}
			if (IsGroupsConflict(chromaConflictGroups, GetPartConflictGroups(partId2)))
			{
				return false;
			}
			if (partId2 != partId)
			{
				int num = suitData.GetPartPaint(partId2)?.GetChromaId() ?? 0;
				if (num != 0 && IsGroupsConflict(chromaConflictGroups, GetChromaConflictGroups(num)))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool IsChromaAvailable(int modelId, MechaPart partConfig, int chromaId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (Array.IndexOf(partConfig.GetDisabledChromasArray(), chromaId) >= 0)
		{
			return false;
		}
		Nullable chromaConfig = MechaSystemConfig.Instance.GetChromaConfig(chromaId);
		if (!chromaConfig.HasValue)
		{
			return false;
		}
		MechaChroma value = chromaConfig.Value;
		if (IsIdAllowed(value.GetLimitPartIdsArray(), partConfig.Id))
		{
			value = chromaConfig.Value;
			return IsIdAllowed(value.GetLimitModelsArray(), modelId);
		}
		return false;
	}

	public static bool IsChromaOwned(int chromaId)
	{
		return MechaSystemModel.Instance.GetDiyData().IsChromaOwned(chromaId);
	}

	private static bool IsGroupsConflict(int[] groups, int[] otherGroups)
	{
		foreach (int num in groups)
		{
			if (num == 0)
			{
				continue;
			}
			foreach (int num2 in otherGroups)
			{
				if (num2 == 0)
				{
					continue;
				}
				if (num == num2)
				{
					if (MechaSystemConfig.Instance.IsGroupSelfExclusive(num))
					{
						return true;
					}
				}
				else if (MechaSystemConfig.Instance.IsGroupConflict(num, num2))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static int[] GetPartConflictGroups(int partId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		if (partConfig.HasValue)
		{
			MechaPart value = partConfig.Value;
			return value.GetConflictGroupIdsArray();
		}
		return Array.Empty<int>();
	}

	private static int[] GetChromaConflictGroups(int chromaId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable chromaConfig = MechaSystemConfig.Instance.GetChromaConfig(chromaId);
		if (chromaConfig.HasValue)
		{
			MechaChroma value = chromaConfig.Value;
			return value.GetConflictGroupIdsArray();
		}
		return Array.Empty<int>();
	}

	public static void RefreshLayoutData<TProxy, TData>(GenericLayout<TProxy, TData>? layout, List<TData> dataList, List<TData> newDataList, bool rebuild, Func<TData, TData, bool> isSameItem, Action<TData, TData> copyItem) where TProxy : class, IGridProxy<TData>
	{
		if (!rebuild && layout != null && !layout.IsLock && layout.GetDisplayGridNum() == newDataList.Count && IsSameItemList(dataList, newDataList, isSameItem))
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				copyItem(dataList[i], newDataList[i]);
			}
			layout.RefreshWithoutDataSync();
		}
		else
		{
			dataList.Clear();
			dataList.AddRange(newDataList);
			layout?.RefreshByData(dataList);
		}
	}

	private static bool IsSameItemList<TData>(List<TData> dataList, List<TData> newDataList, Func<TData, TData, bool> isSameItem)
	{
		if (dataList.Count != newDataList.Count)
		{
			return false;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			if (!isSameItem(dataList[i], newDataList[i]))
			{
				return false;
			}
		}
		return true;
	}
}
