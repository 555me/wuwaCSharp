using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialContainer : CharRenderBase
{
	public Dictionary<string, CharBodyInfo>? AllBodyInfoList;

	private string OwnerActorName = string.Empty;

	private readonly List<string> TempReplaceMaterialBodies = new List<string>();

	private Stat? StatTick;

	private int UpdateCounter;

	private bool ForceUpdateThisFrame;

	private int MaxUpdateParamsPerFrame = -1;

	public void MarkForceUpdateThisFrame()
	{
		ForceUpdateThisFrame = true;
	}

	public int GetMaxUpdateParamsPerFrame()
	{
		if (MaxUpdateParamsPerFrame < 0)
		{
			ref int maxUpdateParamsPerFrame = ref MaxUpdateParamsPerFrame;
			int num;
			if (Info.Instance.IsGameRunning())
			{
				num = (GlobalData.IsEs3 ? 16 : 32);
			}
			else
			{
				num = 9999;
			}
			maxUpdateParamsPerFrame = num;
		}
		return MaxUpdateParamsPerFrame;
	}

	public override void Awake(CharRenderingComponent renderComponent)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		base.Awake(renderComponent);
		AActor owner = ((UActorComponent)RenderComponent).GetOwner();
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)13, "Actor 为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		OwnerActorName = ((UnrealUObject)owner).GetName();
		AllBodyInfoList = new Dictionary<string, CharBodyInfo>();
		TArray<UActorComponent> val = owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		int num = val.Num();
		bool flag = false;
		bool flag2 = false;
		List<USkeletalMeshComponent> list = new List<USkeletalMeshComponent>();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
			if (val3 == null || !((UnrealObject)val3).IsValid())
			{
				Log.Instance.Error((ELogModule)77, (ELogAuthor)41, "材质容器初始化失败，组件不可用", new ReadOnlySpan<(string, object)>(("Actor", (object)OwnerActorName)));
				continue;
			}
			string name = ((UnrealUObject)val3).GetName();
			if (((USkinnedMeshComponent)val3).SkeletalMesh == null || !((UnrealObject)((USkinnedMeshComponent)val3).SkeletalMesh).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Actor", OwnerActorName);
				buffer[1] = ("SkeletalName", name);
				instance.Warn((ELogModule)77, (ELogAuthor)41, "资产的SkeletalMeshComponent的SkeletalMesh为空", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				if (RenderConfig.GetBodyTypeByName(name) == ECharacterBodyType.Body)
				{
					flag2 = true;
				}
				flag = flag || AddSkeletalComponent(val3, name);
			}
		}
		if (!flag2 && list.Count > 0)
		{
			flag = flag || AddSkeletalComponent(list[0], RenderConfig.MaterialControlBodyCaseArray[0]);
			list.RemoveAt(0);
		}
		foreach (USkeletalMeshComponent item in list)
		{
			flag = flag || AddSkeletalComponent(item, ((UnrealUObject)item).GetName());
		}
		if (!flag)
		{
			Log.Instance.Info((ELogModule)77, (ELogAuthor)13, "无Mesh类型材质控制器初始化", new ReadOnlySpan<(string, object)>(("Actor", (object)OwnerActorName)));
		}
		OnInitSuccess();
		string text = "Render_CharMaterialContainer_" + OwnerActorName;
		StatTick = Stat.CreateNoFlameGraph(text, "", "");
	}

	public bool AddSkeletalComponent(USkeletalMeshComponent skeletalComp, string skelName, bool useEmptyMaterial = false)
	{
		if (string.IsNullOrEmpty(skelName))
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)13, "角色骨骼名称错误", new ReadOnlySpan<(string, object)>(("Actor", (object)OwnerActorName)));
			return false;
		}
		if (skeletalComp == null)
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)13, "外部传入了空的SkeletalMeshComponent", new ReadOnlySpan<(string, object)>(("Actor", (object)OwnerActorName)));
			return false;
		}
		if (((UActorComponent)skeletalComp).GetOwner() == null)
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)41, "外部传入的SkeletalMeshComponent的Owner为空", new ReadOnlySpan<(string, object)>(("Actor", (object)OwnerActorName)));
			return false;
		}
		if (((USkinnedMeshComponent)skeletalComp).SkeletalMesh == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", OwnerActorName);
			buffer[1] = ("SkeletalName", skelName);
			instance.Error((ELogModule)77, (ELogAuthor)13, "外部传入的SkeletalMeshComponent的SkeletalMesh为空", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		bool bHiddenInGame = ((USceneComponent)skeletalComp).bHiddenInGame;
		if (bHiddenInGame)
		{
			((USceneComponent)skeletalComp).SetHiddenInGame(false, false);
		}
		CharBodyInfo charBodyInfo = new CharBodyInfo();
		charBodyInfo.Init(OwnerActorName, skelName, skeletalComp, this, useEmptyMaterial);
		AllBodyInfoList.Add(skelName, charBodyInfo);
		if (bHiddenInGame)
		{
			((USceneComponent)skeletalComp).SetHiddenInGame(true, false);
		}
		return true;
	}

	public bool RemoveSkeletalComponent(string bodyName)
	{
		if (AllBodyInfoList.ContainsKey(bodyName))
		{
			AllBodyInfoList.Remove(bodyName);
			return true;
		}
		return false;
	}

	public void ResetAllState()
	{
		foreach (CharBodyInfo value in AllBodyInfoList.Values)
		{
			value.ResetAllState();
		}
	}

	public void UseAlphaTestCommon()
	{
		foreach (CharBodyInfo value in AllBodyInfoList.Values)
		{
			value.UseAlphaTestCommon();
		}
	}

	public void RevertAlphaTestCommon()
	{
		foreach (CharBodyInfo value in AllBodyInfoList.Values)
		{
			value.RevertAlphaTestCommon();
		}
	}

	public void SetColor(Nullable propertyName, FLinearColor color, ECharacterBodySpecifiedType specifiedBodyType = ECharacterBodySpecifiedType.All, ECharacterSlotSpecifiedType specifiedSlotType = ECharacterSlotSpecifiedType.All)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (FNameUtil.IsEmpty(propertyName))
		{
			return;
		}
		string[] bodyNamesByBodyType = RenderConfig.GetBodyNamesByBodyType(specifiedBodyType);
		foreach (string key in bodyNamesByBodyType)
		{
			if (AllBodyInfoList.TryGetValue(key, out CharBodyInfo value))
			{
				value?.SetColor(propertyName.Value, color, specifiedSlotType);
			}
		}
	}

	public void RevertColor(FName propertyName, ECharacterBodySpecifiedType specifiedBodyType = ECharacterBodySpecifiedType.All, ECharacterSlotSpecifiedType specifiedSlotType = ECharacterSlotSpecifiedType.All)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (FNameUtil.IsEmpty((Nullable)propertyName))
		{
			return;
		}
		string[] bodyNamesByBodyType = RenderConfig.GetBodyNamesByBodyType(specifiedBodyType);
		foreach (string key in bodyNamesByBodyType)
		{
			if (AllBodyInfoList.TryGetValue(key, out CharBodyInfo value))
			{
				value?.RevertColor(propertyName, specifiedSlotType);
			}
		}
	}

	public void SetFloat(Nullable propertyName, float value, ECharacterBodySpecifiedType specifiedBodyType = ECharacterBodySpecifiedType.All, ECharacterSlotSpecifiedType specifiedSlotType = ECharacterSlotSpecifiedType.All)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (FNameUtil.IsEmpty(propertyName))
		{
			return;
		}
		string[] bodyNamesByBodyType = RenderConfig.GetBodyNamesByBodyType(specifiedBodyType);
		foreach (string key in bodyNamesByBodyType)
		{
			if (AllBodyInfoList.TryGetValue(key, out CharBodyInfo value2))
			{
				value2?.SetFloat(propertyName.Value, value, specifiedSlotType);
			}
		}
	}

	public void RevertFloat(FName propertyName, ECharacterBodySpecifiedType specifiedBodyType = ECharacterBodySpecifiedType.All, ECharacterSlotSpecifiedType specifiedSlotType = ECharacterSlotSpecifiedType.All)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (FNameUtil.IsEmpty((Nullable)propertyName))
		{
			return;
		}
		string[] bodyNamesByBodyType = RenderConfig.GetBodyNamesByBodyType(specifiedBodyType);
		foreach (string key in bodyNamesByBodyType)
		{
			if (AllBodyInfoList.TryGetValue(key, out CharBodyInfo value))
			{
				value?.RevertFloat(propertyName, specifiedSlotType);
			}
		}
	}

	public void SetTexture(FName propertyName, UTexture? texture, ECharacterBodySpecifiedType specifiedBodyType = ECharacterBodySpecifiedType.All, ECharacterSlotSpecifiedType specifiedSlotType = ECharacterSlotSpecifiedType.All)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (FNameUtil.IsEmpty((Nullable)propertyName) || texture == null)
		{
			return;
		}
		string[] bodyNamesByBodyType = RenderConfig.GetBodyNamesByBodyType(specifiedBodyType);
		foreach (string key in bodyNamesByBodyType)
		{
			if (AllBodyInfoList.TryGetValue(key, out CharBodyInfo value))
			{
				value?.SetTexture(propertyName, texture, specifiedSlotType);
			}
		}
	}

	public void RevertTexture(FName propertyName, ECharacterBodySpecifiedType specifiedBodyType = ECharacterBodySpecifiedType.All, int sectionIndex = -1, ECharacterSlotSpecifiedType specifiedSlotType = ECharacterSlotSpecifiedType.All)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (FNameUtil.IsEmpty((Nullable)propertyName))
		{
			return;
		}
		if (sectionIndex >= 0)
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)41, "SetColor: 不支持指定SectionIndex", default(ReadOnlySpan<(string, object)>));
		}
		string[] bodyNamesByBodyType = RenderConfig.GetBodyNamesByBodyType(specifiedBodyType);
		foreach (string key in bodyNamesByBodyType)
		{
			if (AllBodyInfoList.TryGetValue(key, out CharBodyInfo value))
			{
				value?.RevertTexture(propertyName, specifiedSlotType);
			}
		}
	}

	public void SetStarScarEnergy(float value)
	{
		foreach (CharBodyInfo value2 in AllBodyInfoList.Values)
		{
			value2.SetStarScarEnergy(value);
		}
	}

	public void SetNoWater(bool value)
	{
		foreach (CharBodyInfo value2 in AllBodyInfoList.Values)
		{
			value2.SetNoWater(value);
		}
	}

	public override void LateUpdate()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UpdateCounter++;
		AActor? cachedOwner = GetRenderingComponent().GetCachedOwner();
		Nullable meshShadingRate = null;
		ACharacter val = (ACharacter)(object)((cachedOwner is ACharacter) ? cachedOwner : null);
		if (val != null && (object)val != Global.BaseCharacter)
		{
			FVectorDouble val2 = ((AActor)val).D_GetVelocity();
			double num = val2.SizeSquared();
			int[] motionVelocitySquared = CharRenderingComponent.MotionVelocitySquared;
			meshShadingRate = (EMaterialShadingRate)0;
			for (int num2 = motionVelocitySquared.Length - 1; num2 >= 0; num2--)
			{
				if (num > (double)motionVelocitySquared[num2])
				{
					meshShadingRate = CharRenderingComponent.MotionMeshShadingRate[num2];
					break;
				}
			}
		}
		List<CharBodyInfo> list = new List<CharBodyInfo>();
		foreach (CharBodyInfo value in AllBodyInfoList.Values)
		{
			bool flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].LastUpdateCounter > value.LastUpdateCounter)
				{
					list.Insert(i, value);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(value);
			}
		}
		int num3 = (ForceUpdateThisFrame ? 9999 : GetMaxUpdateParamsPerFrame());
		ForceUpdateThisFrame = false;
		int num4 = 0;
		foreach (CharBodyInfo item in list)
		{
			num4 += item.Update(meshShadingRate);
			item.LastUpdateCounter = UpdateCounter;
			if (num4 > num3)
			{
				break;
			}
		}
	}

	public override void Destroy()
	{
		foreach (CharBodyInfo value in AllBodyInfoList.Values)
		{
			if (value.SkeletalComp != null && ((UnrealObject)value.SkeletalComp).IsValid())
			{
				value.Update();
			}
		}
		AllBodyInfoList.Clear();
	}

	public override int GetComponentId()
	{
		return 1;
	}

	public override string GetStatName()
	{
		return "CharMaterialContainer";
	}

	public void StateEnter(CharMaterialControlRuntimeData runtimeData)
	{
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		runtimeData.HasReverted = false;
		if (dataCache.MaterialModifyType == ECharacterControllerApplyType.ModifyProperty)
		{
			if (dataCache.UseRim)
			{
				StartRim(runtimeData);
			}
			if (dataCache.UseDissolve)
			{
				OnStartDissolve(runtimeData);
			}
			if (dataCache.UseOutline)
			{
				OnStartOutline(runtimeData);
			}
			if (dataCache.UseColor)
			{
				StartColor(runtimeData);
			}
			if (dataCache.UseTextureSample)
			{
				StartSampleTexture(runtimeData);
			}
			if (dataCache.UseMotionOffset)
			{
				OnStartMotionOffset(runtimeData);
			}
			if (dataCache.UseDitherEffect)
			{
				OnStartDither(runtimeData);
			}
		}
		else if (dataCache.MaterialModifyType == ECharacterControllerApplyType.ReplaceMaterial)
		{
			OnStartMaterialReplace(runtimeData);
		}
	}

	public void StateUpdate(CharMaterialControlRuntimeData runtimeData)
	{
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		if (dataCache.MaterialModifyType == ECharacterControllerApplyType.ModifyProperty)
		{
			if (dataCache.UseRim)
			{
				OnUpdateRim(runtimeData);
			}
			if (dataCache.UseDissolve)
			{
				OnUpdateDissolve(runtimeData);
			}
			if (dataCache.UseOutline)
			{
				OnUpdateOutline(runtimeData);
			}
			if (dataCache.UseColor)
			{
				OnUpdateColor(runtimeData);
			}
			if (dataCache.UseTextureSample)
			{
				OnUpdateSampleTexture(runtimeData);
			}
			if (dataCache.UseMotionOffset)
			{
				OnUpdateMotionOffset(runtimeData);
			}
			if (dataCache.UseDitherEffect)
			{
				OnUpdateDither(runtimeData);
			}
			if (dataCache.UseCustomMaterialEffect)
			{
				OnUpdateCustomMaterialEffect(runtimeData);
			}
		}
		else if (dataCache.MaterialModifyType == ECharacterControllerApplyType.ReplaceMaterial)
		{
			OnUpdateMaterialReplace(runtimeData);
		}
	}

	public void StateRevert(CharMaterialControlRuntimeData runtimeData)
	{
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		if (runtimeData.HasReverted)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", OwnerActorName);
			buffer[1] = ("DataAsset", dataCache.DataName);
			instance.Error((ELogModule)77, (ELogAuthor)13, "已经执行过Revert逻辑", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		runtimeData.HasReverted = true;
		if (dataCache.MaterialModifyType == ECharacterControllerApplyType.ModifyProperty)
		{
			if (dataCache.UseRim)
			{
				OnRevertRim(runtimeData);
			}
			if (dataCache.UseDissolve)
			{
				OnRevertDissolve(runtimeData);
			}
			if (dataCache.UseOutline)
			{
				OnRevertOutline(runtimeData);
			}
			if (dataCache.UseColor)
			{
				OnRevertColor(runtimeData);
			}
			if (dataCache.UseTextureSample)
			{
				OnRevertSampleTexture(runtimeData);
			}
			if (dataCache.UseMotionOffset)
			{
				OnRevertMotionOffset(runtimeData);
			}
			if (dataCache.UseDitherEffect)
			{
				OnRevertDither(runtimeData);
			}
			if (dataCache.UseCustomMaterialEffect)
			{
				OnRevertCustomMaterialEffect(runtimeData);
			}
		}
		else if (dataCache.MaterialModifyType == ECharacterControllerApplyType.ReplaceMaterial)
		{
			OnRevertMaterialReplace(runtimeData);
		}
		if (!dataCache.HiddenAfterEffect)
		{
			return;
		}
		foreach (string key in runtimeData.SpecifiedMaterialIndexMap.Keys)
		{
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (valueOrDefault.SkeletalComp != null && ((UnrealObject)valueOrDefault.SkeletalComp).IsValid())
			{
				((USceneComponent)valueOrDefault.SkeletalComp).SetHiddenInGame(true, false);
			}
		}
	}

	private void OnStartMaterialReplace(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		if (dataCache.ReplaceMaterialInterface == null)
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)13, "材质替换失败，不存在替换材质", new ReadOnlySpan<(string, object)>(("替换材质名称", (object)dataCache.DataName)));
			return;
		}
		runtimeData.ReplaceMaterial = UKismetMaterialLibrary.CreateDynamicMaterialInstance((UObject)(object)GetRenderingComponent(), dataCache.ReplaceMaterialInterface, default(FName), (EMIDCreationFlags)0);
		if (runtimeData.ReplaceMaterial == null)
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)13, "材质替换失败，不存在替换材质:", new ReadOnlySpan<(string, object)>(("替换材质名称", (object)dataCache.DataName)));
			return;
		}
		TempReplaceMaterialBodies.Clear();
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			TempReplaceMaterialBodies.Add(key);
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				if (dataCache.RevertMaterial)
				{
					charMaterialSlot.SetReplaceMaterial(runtimeData.ReplaceMaterial);
				}
				else
				{
					charMaterialSlot.SetDynamicMaterial(runtimeData.ReplaceMaterial);
				}
			}
		}
	}

	private void OnUpdateMaterialReplace(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		if (!dataCache.UseParameterModify)
		{
			return;
		}
		UMaterialInstanceDynamic replaceMaterial = runtimeData.ReplaceMaterial;
		InterpolateFactor interpolateFactor = runtimeData.InterpolateFactor;
		if (dataCache.FloatParameterNames != null)
		{
			for (int i = 0; i < dataCache.FloatParameterNames.Length; i++)
			{
				float floatFromGroup = RenderUtil.GetFloatFromGroup(dataCache.FloatParameterValues[i], interpolateFactor);
				replaceMaterial.SetScalarParameterValue(dataCache.FloatParameterNames[i], floatFromGroup);
			}
		}
		if (dataCache.ColorParameterNames != null)
		{
			for (int j = 0; j < dataCache.ColorParameterNames.Length; j++)
			{
				FLinearColor colorFromGroup = RenderUtil.GetColorFromGroup(dataCache.ColorParameterValues[j], interpolateFactor);
				replaceMaterial.SetVectorParameterValue(dataCache.ColorParameterNames[j], colorFromGroup);
			}
		}
	}

	private void OnRevertMaterialReplace(CharMaterialControlRuntimeData runtimeData)
	{
		if (!runtimeData.DataCache.RevertMaterial)
		{
			return;
		}
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value.Count; i++)
			{
				valueOrDefault.MaterialSlotList[value[i]].RevertReplaceMaterial(runtimeData.ReplaceMaterial);
			}
		}
		runtimeData.ReplaceMaterial = null;
	}

	private void StartRim(CharMaterialControlRuntimeData runtimeData)
	{
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.UseBattleCommon();
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				if (charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.UseBattle(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void OnUpdateRim(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		InterpolateFactor interpolateFactor = runtimeData.InterpolateFactor;
		float floatFromGroup = RenderUtil.GetFloatFromGroup(dataCache.RimRange, interpolateFactor);
		FLinearColor colorFromGroup = RenderUtil.GetColorFromGroup(dataCache.RimColor, interpolateFactor);
		float floatFromGroup2 = RenderUtil.GetFloatFromGroup(dataCache.RimIntensity, interpolateFactor);
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot obj = valueOrDefault.MaterialSlotList[value[i]];
				obj.SetFloat(RenderConfig.UseRim, 1f);
				obj.SetFloat(RenderConfig.RimUseTex, dataCache.RimUseTex);
				obj.SetColor(RenderConfig.RimChannel, dataCache.RimChannel.Value);
				obj.SetFloat(RenderConfig.RimRange, floatFromGroup);
				obj.SetColor(RenderConfig.RimColor, colorFromGroup);
				obj.SetFloat(RenderConfig.RimIntensity, floatFromGroup2);
			}
		}
	}

	private void OnRevertRim(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.RevertBattleCommon();
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				charMaterialSlot.RevertProperty(RenderConfig.UseRim);
				charMaterialSlot.RevertProperty(RenderConfig.RimUseTex);
				charMaterialSlot.RevertProperty(RenderConfig.RimChannel);
				charMaterialSlot.RevertProperty(RenderConfig.RimRange);
				charMaterialSlot.RevertProperty(RenderConfig.RimColor);
				charMaterialSlot.RevertProperty(RenderConfig.RimIntensity);
				if (!selectedAllParts && charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.RevertBattle(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void OnStartDissolve(CharMaterialControlRuntimeData runtimeData)
	{
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.UseBattleMaskCommon();
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				if (charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.UseBattleMask(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void OnUpdateDissolve(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		InterpolateFactor interpolateFactor = runtimeData.InterpolateFactor;
		float floatFromGroup = RenderUtil.GetFloatFromGroup(dataCache.DissolveProgress, interpolateFactor);
		float floatFromGroup2 = RenderUtil.GetFloatFromGroup(dataCache.DissolveSmooth, interpolateFactor);
		float floatFromGroup3 = RenderUtil.GetFloatFromGroup(dataCache.DissolveColorIntensity, interpolateFactor);
		FLinearColor colorFromGroup = RenderUtil.GetColorFromGroup(dataCache.DissolveColor, interpolateFactor);
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot obj = valueOrDefault.MaterialSlotList[value[i]];
				obj.SetFloat(RenderConfig.UseDissolve, 1f);
				obj.SetColor(RenderConfig.DissolveChannelSwitch, dataCache.DissolveChannel.Value);
				obj.SetFloat(RenderConfig.DissolveProgress, floatFromGroup);
				obj.SetFloat(RenderConfig.DissolveSmooth, floatFromGroup2);
				obj.SetFloat(RenderConfig.DissolveMulti, floatFromGroup3);
				obj.SetColor(RenderConfig.DissolveEmission, colorFromGroup);
			}
		}
	}

	private void OnRevertDissolve(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.RevertBattleMaskCommon();
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				charMaterialSlot.RevertProperty(RenderConfig.UseDissolve);
				charMaterialSlot.RevertProperty(RenderConfig.DissolveChannelSwitch);
				charMaterialSlot.RevertProperty(RenderConfig.DissolveProgress);
				charMaterialSlot.RevertProperty(RenderConfig.DissolveSmooth);
				charMaterialSlot.RevertProperty(RenderConfig.DissolveMulti);
				charMaterialSlot.RevertProperty(RenderConfig.DissolveEmission);
				if (!selectedAllParts && charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.RevertBattleMask(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void OnStartOutline(CharMaterialControlRuntimeData runtimeData)
	{
		if (!runtimeData.DataCache.UseOuterOutlineEffect)
		{
			return;
		}
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.UseOutlineStencilTestCommon();
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				if (charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.UseOutlineStencilTest(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void OnUpdateOutline(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		InterpolateFactor interpolateFactor = runtimeData.InterpolateFactor;
		float floatFromGroup = RenderUtil.GetFloatFromGroup(dataCache.OutlineWidth, interpolateFactor);
		FLinearColor colorFromGroup = RenderUtil.GetColorFromGroup(dataCache.OutlineColor, interpolateFactor);
		float floatFromGroup2 = RenderUtil.GetFloatFromGroup(dataCache.OutlineIntensity, interpolateFactor);
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot obj = valueOrDefault.MaterialSlotList[value[i]];
				obj.SetFloat(RenderConfig.OutlineUseTex, dataCache.OutlineUseTex);
				obj.SetFloat(RenderConfig.OutlineWidth, floatFromGroup);
				obj.SetColor(RenderConfig.OutlineColor, colorFromGroup);
				obj.SetFloat(RenderConfig.OutlineColorIntensity, floatFromGroup2);
			}
		}
	}

	private void OnRevertOutline(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.RevertOutlineStencilTestCommon();
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				charMaterialSlot.RevertProperty(RenderConfig.OutlineUseTex);
				charMaterialSlot.RevertProperty(RenderConfig.OutlineWidth);
				charMaterialSlot.RevertProperty(RenderConfig.OutlineColor);
				charMaterialSlot.RevertProperty(RenderConfig.OutlineColorIntensity);
				if (!selectedAllParts && charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.RevertOutlineStencilTest(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void StartColor(CharMaterialControlRuntimeData runtimeData)
	{
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.UseBattleCommon();
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				if (charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.UseBattle(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void OnUpdateColor(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		if (!dataCache.UseColor)
		{
			return;
		}
		InterpolateFactor interpolateFactor = runtimeData.InterpolateFactor;
		FLinearColor colorFromGroup = RenderUtil.GetColorFromGroup(dataCache.BaseColor, interpolateFactor);
		FLinearColor colorFromGroup2 = RenderUtil.GetColorFromGroup(dataCache.EmissionColor, interpolateFactor);
		float floatFromGroup = RenderUtil.GetFloatFromGroup(dataCache.EmissionIntensity, interpolateFactor);
		float floatFromGroup2 = RenderUtil.GetFloatFromGroup(dataCache.BaseColorIntensity, interpolateFactor);
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot obj = valueOrDefault.MaterialSlotList[value[i]];
				obj.SetFloat(RenderConfig.BaseUseTex, dataCache.BaseUseTex);
				obj.SetColor(RenderConfig.BaseColor, colorFromGroup);
				obj.SetFloat(RenderConfig.BaseColorIntensity, floatFromGroup2);
				obj.SetFloat(RenderConfig.EmissionUseTex, dataCache.EmissionUseTex);
				obj.SetColor(RenderConfig.EmissionColor, colorFromGroup2);
				obj.SetFloat(RenderConfig.EmissionIntensity, floatFromGroup);
			}
		}
	}

	private void OnRevertColor(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.RevertBattleCommon();
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				charMaterialSlot.RevertProperty(RenderConfig.BaseUseTex);
				charMaterialSlot.RevertProperty(RenderConfig.BaseColor);
				charMaterialSlot.RevertProperty(RenderConfig.BaseColorIntensity);
				charMaterialSlot.RevertProperty(RenderConfig.EmissionUseTex);
				charMaterialSlot.RevertProperty(RenderConfig.EmissionColor);
				charMaterialSlot.RevertProperty(RenderConfig.EmissionIntensity);
				if (!selectedAllParts && charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.RevertBattle(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void StartSampleTexture(CharMaterialControlRuntimeData runtimeData)
	{
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.UseBattleCommon();
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				if (charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.UseBattle(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void OnUpdateSampleTexture(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		InterpolateFactor interpolateFactor = runtimeData.InterpolateFactor;
		FLinearColor colorFromGroup = RenderUtil.GetColorFromGroup(dataCache.TextureScaleAndOffset, interpolateFactor);
		FLinearColor colorFromGroup2 = RenderUtil.GetColorFromGroup(dataCache.TextureSpeed, interpolateFactor);
		FLinearColor colorFromGroup3 = RenderUtil.GetColorFromGroup(dataCache.TextureColorTint, interpolateFactor);
		float floatFromGroup = RenderUtil.GetFloatFromGroup(dataCache.Rotation, interpolateFactor);
		float floatFromGroup2 = RenderUtil.GetFloatFromGroup(dataCache.TextureMaskRange, interpolateFactor);
		UTexture2D maskTexture = dataCache.MaskTexture;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				charMaterialSlot.SetFloat(RenderConfig.UseTexture, 1f);
				charMaterialSlot.SetFloat(RenderConfig.TextureUseMask, dataCache.UseAlphaToMask);
				charMaterialSlot.SetFloat(RenderConfig.TextureMaskRange, floatFromGroup2);
				charMaterialSlot.SetColor(RenderConfig.TextureScaleAndOffset, colorFromGroup);
				charMaterialSlot.SetColor(RenderConfig.TextureSpeed, colorFromGroup2);
				charMaterialSlot.SetColor(RenderConfig.TextureColor, colorFromGroup3);
				charMaterialSlot.SetFloat(RenderConfig.TextureRotation, floatFromGroup);
				charMaterialSlot.SetFloat(RenderConfig.TextureUseScreenUv, dataCache.UseScreenUv);
				if (maskTexture != null)
				{
					charMaterialSlot.SetTexture(RenderConfig.NoiseTexture, (UTexture)(object)maskTexture);
				}
				charMaterialSlot.SetColor(RenderConfig.TextureUvSwitch, dataCache.UvSelection.Value);
			}
		}
	}

	private void OnRevertSampleTexture(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.RevertBattleCommon();
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				charMaterialSlot.RevertProperty(RenderConfig.UseTexture);
				charMaterialSlot.RevertProperty(RenderConfig.TextureUseScreenUv);
				charMaterialSlot.RevertProperty(RenderConfig.TextureUseMask);
				charMaterialSlot.RevertProperty(RenderConfig.TextureMaskRange);
				charMaterialSlot.RevertProperty(RenderConfig.TextureUvSwitch);
				charMaterialSlot.RevertProperty(RenderConfig.TextureScaleAndOffset);
				charMaterialSlot.RevertProperty(RenderConfig.TextureSpeed);
				charMaterialSlot.RevertProperty(RenderConfig.TextureColor);
				charMaterialSlot.RevertProperty(RenderConfig.TextureRotation);
				charMaterialSlot.RevertProperty(RenderConfig.NoiseTexture);
				if (!selectedAllParts && charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.RevertBattle(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void OnStartMotionOffset(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (valueOrDefault.SkeletalComp != null && ((UnrealObject)valueOrDefault.SkeletalComp).IsValid())
			{
				runtimeData.TargetSkeletalMesh = valueOrDefault.SkeletalComp;
				runtimeData.MotionStartLocation = ((USceneComponent)runtimeData.TargetSkeletalMesh).D_GetSocketLocation(RenderConfig.RootName);
				if (runtimeData.MotionEndLocation == null)
				{
					runtimeData.MotionEndLocation = new List<double> { 0.0, 0.0, 0.0 };
				}
				break;
			}
		}
	}

	private void OnUpdateMotionOffset(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		if (runtimeData.TargetSkeletalMesh == null)
		{
			return;
		}
		InterpolateFactor interpolateFactor = runtimeData.InterpolateFactor;
		double alpha = Math.Pow(interpolateFactor.Factor, dataCache.MotionOffsetLength);
		FVectorDouble val = ((USceneComponent)runtimeData.TargetSkeletalMesh).D_GetSocketLocation(RenderConfig.RootName);
		RenderUtil.LerpVector(runtimeData.MotionStartLocation.Value, val, alpha, runtimeData.MotionEndLocation.ToArray());
		double num = runtimeData.MotionEndLocation[0] - val.X;
		double num2 = runtimeData.MotionEndLocation[1] - val.Y;
		double num3 = runtimeData.MotionEndLocation[2] - val.Z;
		float num4 = (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		FLinearColor value = ((!(num4 < 100f)) ? new FLinearColor(0f, 0f, 0f, 0f) : new FLinearColor((float)num, (float)num2, (float)num3, num4));
		float value2 = ((num4 < 100f) ? RenderUtil.GetFloatFromGroup(dataCache.MotionNoiseSpeed, interpolateFactor) : 0f);
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value3 = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value3.Count; i++)
			{
				CharMaterialSlot obj = valueOrDefault.MaterialSlotList[value3[i]];
				obj.SetFloat(RenderConfig.MotionRange, dataCache.MotionAffectVertexRange);
				obj.SetColor(RenderConfig.MotionOffset, value);
				obj.SetFloat(RenderConfig.MotionNoiseSpeed, value2);
			}
		}
	}

	private void OnRevertMotionOffset(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot obj = valueOrDefault.MaterialSlotList[value[i]];
				obj.RevertProperty(RenderConfig.MotionRange);
				obj.RevertProperty(RenderConfig.MotionOffset);
				obj.RevertProperty(RenderConfig.MotionNoiseSpeed);
			}
		}
	}

	private void OnStartDither(CharMaterialControlRuntimeData runtimeData)
	{
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.UseAlphaTestCommon();
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				if (charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.UseAlphaTest(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void OnUpdateDither(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache? dataCache = runtimeData.DataCache;
		float value = RenderUtil.GetFloatFromGroup(factor: runtimeData.InterpolateFactor, floatInfo: dataCache.DitherValue);
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value2 = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value2.Count; i++)
			{
				CharMaterialSlot obj = valueOrDefault.MaterialSlotList[value2[i]];
				obj.SetFloat(RenderConfig.UseDitherEffect2, 1f);
				obj.SetFloat(RenderConfig.DitherValue2, value);
			}
		}
	}

	private void OnRevertDither(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		bool selectedAllParts = runtimeData.SelectedAllParts;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			if (selectedAllParts)
			{
				valueOrDefault.RevertAlphaTestCommon();
			}
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				charMaterialSlot.RevertProperty(RenderConfig.DitherValue2);
				charMaterialSlot.RevertProperty(RenderConfig.UseDitherEffect2);
				if (!selectedAllParts && charMaterialSlot.SectionIndex != 99999)
				{
					valueOrDefault.RevertAlphaTest(charMaterialSlot.SectionIndex);
				}
			}
		}
	}

	private void OnUpdateCustomMaterialEffect(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		InterpolateFactor interpolateFactor = runtimeData.InterpolateFactor;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				if (dataCache.CustomTextureParameterNames != null)
				{
					for (int j = 0; j < dataCache.CustomTextureParameterNames.Length; j++)
					{
						UTexture2D textureFromGroup = RenderUtil.GetTextureFromGroup(dataCache.CustomTextureParameterValues[j], interpolateFactor);
						if (textureFromGroup != null)
						{
							charMaterialSlot.SetTexture(dataCache.CustomTextureParameterNames[j], (UTexture)(object)textureFromGroup);
						}
					}
				}
				if (dataCache.CustomFloatParameterNames != null)
				{
					for (int k = 0; k < dataCache.CustomFloatParameterNames.Length; k++)
					{
						float floatFromGroup = RenderUtil.GetFloatFromGroup(dataCache.CustomFloatParameterValues[k], interpolateFactor);
						charMaterialSlot.SetFloat(dataCache.CustomFloatParameterNames[k], floatFromGroup);
					}
				}
				if (dataCache.CustomColorParameterNames != null)
				{
					for (int l = 0; l < dataCache.CustomColorParameterNames.Length; l++)
					{
						FLinearColor colorFromGroup = RenderUtil.GetColorFromGroup(dataCache.CustomColorParameterValues[l], interpolateFactor);
						charMaterialSlot.SetColor(dataCache.CustomColorParameterNames[l], colorFromGroup);
					}
				}
			}
		}
	}

	private void OnRevertCustomMaterialEffect(CharMaterialControlRuntimeData runtimeData)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		CharMaterialControlDataCache dataCache = runtimeData.DataCache;
		foreach (KeyValuePair<string, List<int>> item in runtimeData.SpecifiedMaterialIndexMap)
		{
			string key = item.Key;
			List<int> value = item.Value;
			CharBodyInfo valueOrDefault = AllBodyInfoList.GetValueOrDefault(key);
			for (int i = 0; i < value.Count; i++)
			{
				CharMaterialSlot charMaterialSlot = valueOrDefault.MaterialSlotList[value[i]];
				if (dataCache.CustomTextureParameterNames != null)
				{
					for (int j = 0; j < dataCache.CustomTextureParameterNames.Length; j++)
					{
						charMaterialSlot.RevertProperty(dataCache.CustomTextureParameterNames[j]);
					}
				}
				if (dataCache.CustomFloatParameterNames != null)
				{
					for (int k = 0; k < dataCache.CustomFloatParameterNames.Length; k++)
					{
						charMaterialSlot.RevertProperty(dataCache.CustomFloatParameterNames[k]);
					}
				}
				if (dataCache.CustomColorParameterNames != null)
				{
					for (int l = 0; l < dataCache.CustomColorParameterNames.Length; l++)
					{
						charMaterialSlot.RevertProperty(dataCache.CustomColorParameterNames[l]);
					}
				}
			}
		}
	}
}
