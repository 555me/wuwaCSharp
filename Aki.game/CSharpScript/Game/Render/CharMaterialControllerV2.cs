using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialControllerV2 : CharRenderBase
{
	private CharMaterialContainerV2? MaterialContainer;

	private readonly Dictionary<int, CharMaterialControllerHandle> EffectsAdded = new Dictionary<int, CharMaterialControllerHandle>();

	public override string GetStatName()
	{
		return "CharMaterialControllerV2";
	}

	public override void Start()
	{
		MaterialContainer = GetRenderingComponent().GetComponent(13) as CharMaterialContainerV2;
		MaterialContainer.AddEffectFinishCallback(OnEffectFinished);
		OnInitSuccess();
	}

	public int GetEffectCount()
	{
		return EffectsAdded.Count;
	}

	public bool GetRuntimeMaterialControllerValid(int handle)
	{
		return EffectsAdded.ContainsKey(handle);
	}

	public bool IsMaterialControllerDataCurrent(int handle, UObject data)
	{
		if (EffectsAdded.TryGetValue(handle, out CharMaterialControllerHandle value))
		{
			return (object)value.AssetData == data;
		}
		return false;
	}

	public void SetEffectProgress(float progress, int handle)
	{
		if (EffectsAdded.ContainsKey(handle))
		{
			MaterialContainer?.SetEffectProgress(handle, progress);
		}
	}

	public int AddMaterialControllerData(PD_CharacterControllerData_C data, UObject? userData = null, USkeletalMeshComponent? animObject = null)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Stat.CreateNoFlameGraph("CharMaterialControllerV2_AddData_" + ((UnrealUObject)data).GetName(), "", "");
		ECharacterRenderingType? eCharacterRenderingType = GetRenderingComponent()?.GetRenderType();
		if (data.OnlyApplyOnLocalPlayer && eCharacterRenderingType != ECharacterRenderingType.LocalPlayer)
		{
			return -1;
		}
		if (data.NeverApplyOnLocalPlayer && eCharacterRenderingType == ECharacterRenderingType.LocalPlayer)
		{
			return -1;
		}
		CharMaterialControllerHandle charMaterialControllerHandle = new CharMaterialControllerHandle();
		bool needLoop = data.DataType == TEnumAsByte<ECharacterControllerType>.op_Implicit(ECharacterControllerType.Runtime);
		bool paused = data.DataType == TEnumAsByte<ECharacterControllerType>.op_Implicit(ECharacterControllerType.Manual);
		bool hiddenAfterEffect = data.HiddenAfterEffect;
		int num = MaterialContainer.AddEffect((UKuroMaterialControllerDataAsset)(object)data, needLoop, paused, animObject, hiddenAfterEffect);
		if (num < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("IdentifyName", MaterialContainer.IdentifyName);
			buffer[1] = ("AssetData", data);
			instance.Error((ELogModule)77, (ELogAuthor)26, "添加材质控制器失败", (ReadOnlySpan<(string, object)>)buffer);
			return num;
		}
		charMaterialControllerHandle.HandleId = num;
		charMaterialControllerHandle.UserData = userData;
		charMaterialControllerHandle.AssetData = data;
		EffectsAdded[num] = charMaterialControllerHandle;
		if (data.ForceUpdateOnAdd)
		{
			MaterialContainer.UpdateEffectsOnly();
		}
		return num;
	}

	public bool RemoveMaterialControllerData(int handle)
	{
		if (EffectsAdded.TryGetValue(handle, out CharMaterialControllerHandle _))
		{
			MaterialContainer?.RemoveEffect(handle);
			return true;
		}
		return false;
	}

	public bool RemoveMaterialControllerDataWithEnding(int handle)
	{
		if (EffectsAdded.TryGetValue(handle, out CharMaterialControllerHandle _))
		{
			MaterialContainer?.SetEffectLoop(handle, needLoop: false);
			MaterialContainer?.SetEffectPause(handle, paused: false);
			return true;
		}
		return false;
	}

	public override void OnResetRenderState()
	{
		foreach (int key in EffectsAdded.Keys)
		{
			EventSystem.Instance.EmitWithTarget(this, EEventName.OnRemoveMaterialController, key);
			RenderComponent.OnRemoveMaterialController(key);
		}
		EffectsAdded.Clear();
	}

	public void CleanOriginEffectByOtherData()
	{
		foreach (KeyValuePair<int, CharMaterialControllerHandle> item in EffectsAdded)
		{
			CharMaterialControllerHandle value = item.Value;
			if (value.AssetData == null || !((UKuroMaterialControllerDataAsset)value.AssetData).NeverBeCleanedByOthers)
			{
				RemoveMaterialControllerData(value.HandleId);
			}
		}
	}

	private void OnEffectFinished(int handle)
	{
		if (EffectsAdded.TryGetValue(handle, out CharMaterialControllerHandle _))
		{
			EffectsAdded.Remove(handle);
			EventSystem.Instance.EmitWithTarget(RenderComponent, EEventName.OnRemoveMaterialController, handle);
			RenderComponent.OnRemoveMaterialController(handle);
		}
	}

	public override void Update()
	{
	}

	public override void LateUpdate()
	{
	}

	public override void Destroy()
	{
	}

	public override int GetComponentId()
	{
		return 14;
	}
}
