using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Motorcycle.Model;

public class MotorcycleUiModelUtil : Singleton
{
	private static MotorcycleUiModelUtil? _instance;

	public static MotorcycleUiModelUtil Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MotorcycleUiModelUtil();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool CreateMotor(ref SkeletalObserverHandle? handle, EUiModelUseWay useWay = EUiModelUseWay.MotorInMotorView)
	{
		return UiSceneManager.Instance.InitMotorSkeletalHandle(ref handle, useWay);
	}

	public void AlignMotorToSceneCase(SkeletalObserverHandle? handle)
	{
		handle?.Model?.CheckGetComponent<UiModelActorComponent>()?.SetTransformByTag("RoleCase");
	}

	public void DestroyMotor(SkeletalObserverHandle? handle)
	{
		UiSceneManager.Instance.DestroyMotorSkeletalHandle(handle);
	}

	public void ClearMotorBuff(SkeletalObserverHandle? handle)
	{
		(handle?.Model)?.CheckGetComponent<UiModelBuffComponent>()?.RemoveAllBuffId();
	}

	public UiModelBase? GetMotorModel(SkeletalObserverHandle? handle)
	{
		return handle?.Model;
	}

	public void InitAutoRotateParam(SkeletalObserverHandle? handle, float autoRotateDuration, ERotateAxis axis = ERotateAxis.Yaw, bool isPlus = true)
	{
		((handle?.Model)?.CheckGetComponent<UiModelRotateComponent>())?.SetRotateParam(autoRotateDuration * 1000f, axis, isPlus);
	}

	public void SetAutoRotate(SkeletalObserverHandle? handle, bool isAutoRotate)
	{
		UiModelRotateComponent uiModelRotateComponent = (handle?.Model)?.CheckGetComponent<UiModelRotateComponent>();
		if (uiModelRotateComponent != null)
		{
			if (isAutoRotate)
			{
				uiModelRotateComponent.StartRotate();
			}
			else
			{
				uiModelRotateComponent.StopRotate();
			}
		}
	}

	private MotorcycleUiModelParam GetMotorEquipParam()
	{
		int equippedFrameId = MotorcycleDiyModel.Instance.GetEquippedFrameId();
		List<int> equippedStickerIdList = MotorcycleDiyModel.Instance.GetEquippedStickerIdList();
		List<int> equippedDecorationIdList = MotorcycleDiyModel.Instance.GetEquippedDecorationIdList();
		return new MotorcycleUiModelParam
		{
			FrameId = equippedFrameId,
			StickerIds = equippedStickerIdList.ToArray(),
			DecorationIds = equippedDecorationIdList.ToArray()
		};
	}

	public bool IsMotorCreated(SkeletalObserverHandle? handle)
	{
		return handle?.Model != null;
	}

	public void ShowMotor(SkeletalObserverHandle? handle, bool isShow)
	{
		ShowMotor(handle?.Model, isShow);
	}

	private void ShowMotor(UiModelBase? model, bool isShow)
	{
		if (model != null)
		{
			UiModelUtil.Instance.SetVisible(model, isShow);
			model.CheckGetComponent<UiMotorDecorationComponent>()?.ShowAllDecoration(isShow);
			model.CheckGetComponent<UiMotorSoarWingComponent>()?.TrySetActive(isShow);
		}
	}

	public void SetSoarWingEnabled(SkeletalObserverHandle? handle, bool isEnabled)
	{
		(handle?.Model)?.CheckGetComponent<UiMotorSoarWingComponent>()?.SetCanShowSoarWing(isEnabled);
	}

	public void ShowSoarWing(SkeletalObserverHandle? handle, bool isShow)
	{
		(handle?.Model)?.CheckGetComponent<UiMotorSoarWingComponent>()?.TrySetActive(isShow);
	}

	public void ShowMotorLoadingIcon(SkeletalObserverHandle? handle, bool isShow)
	{
		(handle?.Model)?.CheckGetComponent<UiModelLoadingIconComponent>()?.SetLoadingActive(isShow);
	}

	public void LoadEquippedMotor(SkeletalObserverHandle? handle, Action<UiModelBase>? afterLoadCallBack = null)
	{
		MotorcycleUiModelParam motorEquipParam = GetMotorEquipParam();
		LoadMotorByParam(handle, motorEquipParam, afterLoadCallBack);
	}

	public void LoadEquippedMotorAndRole(SkeletalObserverHandle? handle, int roleId, int roleSkinId, string? animPath = null)
	{
		((handle?.Model)?.CheckGetComponent<UiMotorDataComponent>())?.SetRoleData(roleId, roleSkinId, animPath);
		MotorcycleUiModelParam motorEquipParam = GetMotorEquipParam();
		LoadMotorByParam(handle, motorEquipParam);
	}

	public void LoadMotorBySkinId(SkeletalObserverHandle? handle, int skinId, Action<UiModelBase>? afterLoadCallBack = null)
	{
		MotorcycleDiySkinEquipRecord skinSuitRecord = MotorcycleDiyModel.Instance.GetSkinSuitRecord(skinId);
		if (skinSuitRecord != null)
		{
			MotorcycleUiModelParam param = new MotorcycleUiModelParam
			{
				FrameId = skinSuitRecord.FrameId,
				StickerIds = skinSuitRecord.StickerIds,
				DecorationIds = skinSuitRecord.DecorateIds
			};
			LoadMotorByParam(handle, param, afterLoadCallBack);
		}
	}

	private List<int> AutoFixStickerIds(int[] stickerIds)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int> { 0, 0, 0 };
		foreach (int num in stickerIds)
		{
			if (num <= 0)
			{
				continue;
			}
			Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(num);
			if (motorStickerConfig.HasValue)
			{
				MotorSticker value = motorStickerConfig.Value;
				int partId = value.PartId;
				int num2 = Array.IndexOf(MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART, partId);
				if (num2 != -1)
				{
					list[num2] = num;
				}
			}
		}
		return list;
	}

	private List<int> AutoFixDecorationIds(int[] decorateIds)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<int> defaultDecorationIdList = MotorcycleDiyModel.Instance.GetDefaultDecorationIdList();
		foreach (int num in decorateIds)
		{
			if (num <= 0)
			{
				continue;
			}
			Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(num);
			if (motorDecorationConfig.HasValue)
			{
				MotorDecorations value = motorDecorationConfig.Value;
				int partId = value.PartId;
				int num2 = Array.IndexOf(MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART, partId);
				if (num2 != -1)
				{
					defaultDecorationIdList[num2] = num;
				}
			}
		}
		return defaultDecorationIdList;
	}

	public void LoadMotorByParam(SkeletalObserverHandle? handle, MotorcycleUiModelParam param, Action<UiModelBase>? afterLoadCallBack = null)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		UiModelBase model = handle?.Model;
		if (model == null)
		{
			return;
		}
		UiModelLoadComponent uiModelLoadComponent = model.CheckGetComponent<UiModelLoadComponent>();
		UiMotorDataComponent motorDataComponent = model.CheckGetComponent<UiMotorDataComponent>();
		UiMotorSoarWingComponent motorSoarWingComponent = model.CheckGetComponent<UiMotorSoarWingComponent>();
		int frameId = param.FrameId;
		List<int> stickerIds = AutoFixStickerIds(param.StickerIds ?? Array.Empty<int>());
		List<int> list = AutoFixDecorationIds(param.DecorationIds ?? Array.Empty<int>());
		int loadSeq = motorDataComponent.NextLoadSeq();
		int requestedFrameId = motorDataComponent.GetRequestedFrameId();
		motorDataComponent.SetRequestedFrameId(frameId);
		Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(frameId);
		if (!motorFrameConfig.HasValue)
		{
			return;
		}
		MotorFrame value = motorFrameConfig.Value;
		long[] frameBuffIds = value.GetModelBuffArray();
		value = motorFrameConfig.Value;
		string frameAnimPath = value.ModelAnim ?? "";
		UiMotorSoarWingComponent uiMotorSoarWingComponent = motorSoarWingComponent;
		if (uiMotorSoarWingComponent != null)
		{
			value = motorFrameConfig.Value;
			uiMotorSoarWingComponent.SetSoarWingId(value.Wing);
		}
		if (requestedFrameId == frameId && motorDataComponent.GetFrameId() == frameId)
		{
			PlayFrameBuff(model, frameBuffIds, clearExisting: false);
			HandleSticker(model, stickerIds);
			LoadDecorations(model, list);
			motorSoarWingComponent.RefreshCurSoarWing();
			afterLoadCallBack?.Invoke(model);
			return;
		}
		ShowMotor(model, isShow: false);
		List<string> list2 = new List<string>();
		if (!StringUtils.IsBlank(frameAnimPath))
		{
			list2.Add(frameAnimPath);
		}
		foreach (int item in stickerIds)
		{
			if (item <= 0)
			{
				continue;
			}
			Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(item);
			if (motorStickerConfig.HasValue)
			{
				MotorSticker value2 = motorStickerConfig.Value;
				if (!StringUtils.IsBlank(value2.MaterialDA))
				{
					value2 = motorStickerConfig.Value;
					list2.Add(value2.MaterialDA);
				}
			}
		}
		int totalLoadCount = 1;
		int[] mOTORCYCLE_DIY_DECORATION_PART = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART;
		for (int i = 0; i < mOTORCYCLE_DIY_DECORATION_PART.Length; i++)
		{
			if (i < list.Count && list[i] != 0)
			{
				totalLoadCount++;
			}
		}
		int finishCount = 0;
		value = motorFrameConfig.Value;
		uiModelLoadComponent.LoadModelByModelId(value.ModelId, waitMeshStreaming: true, () =>
		{
			if (!IsStale())
			{
				motorDataComponent.SetFrameId(frameId);
				motorDataComponent.SetStickerIdList(stickerIds);
				CheckAllLoadFinish();
			}
		}, list2);
		LoadDecorations(model, list, CheckAllLoadFinish);
		void CheckAllLoadFinish()
		{
			if (!IsStale())
			{
				finishCount++;
				if (finishCount >= totalLoadCount)
				{
					PlayFrameBuff(model, frameBuffIds);
					PlayFrameAnim(model, frameAnimPath);
					HandleSticker(model, stickerIds);
					ShowMotor(model, isShow: true);
					motorSoarWingComponent.RefreshCurSoarWing();
					afterLoadCallBack?.Invoke(model);
				}
			}
		}
		bool IsStale()
		{
			if (handle?.Model == model)
			{
				return motorDataComponent.GetLoadSeq() != loadSeq;
			}
			return true;
		}
	}

	public void SetEmptySticker(SkeletalObserverHandle? handle, int stickerPart)
	{
		SetEmptySticker(handle?.Model, stickerPart);
	}

	private void SetEmptySticker(UiModelBase? model, int stickerPart)
	{
		if (stickerPart > 0)
		{
			model?.CheckGetComponent<UiMotorStickerComponent>()?.RemoveStickerMaterial(stickerPart);
		}
	}

	public void AddMaterialByStickerId(SkeletalObserverHandle? handle, int stickerId)
	{
		AddMaterialByStickerId(handle?.Model, stickerId);
	}

	private void AddMaterialByStickerId(UiModelBase? model, int stickerId)
	{
		if (stickerId > 0)
		{
			model?.CheckGetComponent<UiMotorStickerComponent>()?.AddStickerMaterial(stickerId);
		}
	}

	private void PlayFrameBuff(UiModelBase? model, long[] frameBuffIds, bool clearExisting = true)
	{
		if (model == null)
		{
			return;
		}
		UiModelBuffComponent uiModelBuffComponent = model.CheckGetComponent<UiModelBuffComponent>();
		if (uiModelBuffComponent != null)
		{
			if (clearExisting)
			{
				uiModelBuffComponent.RemoveAllBuffId();
			}
			foreach (long buffId in frameBuffIds)
			{
				uiModelBuffComponent.AddBuffByBuffId(buffId);
			}
		}
	}

	private void PlayFrameAnim(UiModelBase? model, string frameAnimPath)
	{
		if (StringUtils.IsBlank(frameAnimPath) || model == null)
		{
			return;
		}
		UiModelLoadComponent uiModelLoadComponent = model.CheckGetComponent<UiModelLoadComponent>();
		UiModelAnimationComponent uiModelAnimationComponent = model.CheckGetComponent<UiModelAnimationComponent>();
		if (uiModelAnimationComponent != null && uiModelLoadComponent != null)
		{
			UObject? loadedResource = uiModelLoadComponent.GetLoadedResource(frameAnimPath);
			UAnimationAsset val = (UAnimationAsset)(object)((loadedResource is UAnimationAsset) ? loadedResource : null);
			if (val != null)
			{
				uiModelAnimationComponent.PlayAnimation(val, bLoop: false);
			}
		}
	}

	private void HandleSticker(UiModelBase? model, List<int> stickerIds)
	{
		int[] mOTORCYCLE_DIY_STICKER_PART = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART;
		for (int i = 0; i < mOTORCYCLE_DIY_STICKER_PART.Length; i++)
		{
			int num = ((stickerIds.Count > i) ? stickerIds[i] : 0);
			if (num == 0)
			{
				SetEmptySticker(model, mOTORCYCLE_DIY_STICKER_PART[i]);
			}
			else
			{
				AddMaterialByStickerId(model, num);
			}
		}
	}

	private void LoadDecorations(UiModelBase? motorModel, List<int> decorationIds, Action? oneLoadCallBack = null)
	{
		int[] mOTORCYCLE_DIY_DECORATION_PART = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART;
		for (int i = 0; i < mOTORCYCLE_DIY_DECORATION_PART.Length; i++)
		{
			int num = ((decorationIds.Count > i) ? decorationIds[i] : 0);
			if (num == 0)
			{
				SetEmptyDecoration(motorModel, mOTORCYCLE_DIY_DECORATION_PART[i]);
			}
			else
			{
				AddDecoration(motorModel, num, oneLoadCallBack);
			}
		}
	}

	public void SetEmptyDecoration(SkeletalObserverHandle? handle, int decorationPart)
	{
		SetEmptyDecoration(handle?.Model, decorationPart);
	}

	private void SetEmptyDecoration(UiModelBase? motorModel, int decorationPart)
	{
		if (motorModel != null)
		{
			UiMotorDataComponent? uiMotorDataComponent = motorModel.CheckGetComponent<UiMotorDataComponent>();
			UiMotorDecorationComponent uiMotorDecorationComponent = motorModel.CheckGetComponent<UiMotorDecorationComponent>();
			uiMotorDataComponent?.SetDecorationId(decorationPart, 0);
			uiMotorDecorationComponent?.RemoveDecorationSkeletalObserver(decorationPart);
		}
	}

	public void AddDecoration(SkeletalObserverHandle? handle, int decorationId, Action? finishCallBack = null)
	{
		AddDecoration(handle?.Model, decorationId, finishCallBack);
	}

	private void AddDecoration(UiModelBase? motorModel, int decorationId, Action? finishCallBack = null)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(decorationId);
		if (!motorDecorationConfig.HasValue)
		{
			return;
		}
		MotorDecorations value = motorDecorationConfig.Value;
		int partId = value.PartId;
		value = motorDecorationConfig.Value;
		int modelId = value.ModelId;
		if (motorModel == null)
		{
			return;
		}
		UiModelActorComponent uiModelActorComponent = motorModel.CheckGetComponent<UiModelActorComponent>();
		UiMotorDataComponent motorDataComponent = motorModel.CheckGetComponent<UiMotorDataComponent>();
		if (uiModelActorComponent == null || motorDataComponent == null)
		{
			return;
		}
		UiMotorDecorationComponent uiMotorDecorationComponent = motorModel.CheckGetComponent<UiMotorDecorationComponent>();
		if (uiMotorDecorationComponent == null)
		{
			return;
		}
		if (motorDataComponent.IsSameDecorationId(partId, decorationId))
		{
			UiDecorationLoadComponent? uiDecorationLoadComponent = uiMotorDecorationComponent.GetDecorationHandle(partId, 0).Model.CheckGetComponent<UiDecorationLoadComponent>();
			uiDecorationLoadComponent.SetAttachActorComponent(uiModelActorComponent);
			uiDecorationLoadComponent.SetAttachSkinId(motorDataComponent.GetSkinId());
			uiDecorationLoadComponent.AttachToTarget();
			finishCallBack?.Invoke();
			return;
		}
		SkeletalObserverHandle decorationHandle = uiMotorDecorationComponent.GetDecorationHandle(partId, 0);
		if (decorationHandle == null)
		{
			uiMotorDecorationComponent.AddDecorationMesh(partId, decorationId);
			decorationHandle = uiMotorDecorationComponent.GetDecorationHandle(partId, 0);
		}
		if (decorationHandle == null)
		{
			return;
		}
		UiModelBase decorationModel = decorationHandle.Model;
		if (decorationModel == null)
		{
			return;
		}
		UiDecorationLoadComponent uiDecorationLoadComponent2 = decorationModel.CheckGetComponent<UiDecorationLoadComponent>();
		if (uiDecorationLoadComponent2 == null)
		{
			return;
		}
		uiDecorationLoadComponent2.SetAttachActorComponent(uiModelActorComponent);
		uiDecorationLoadComponent2.SetAttachSkinId(motorDataComponent.GetSkinId());
		int loadSeq = motorDataComponent.GetLoadSeq();
		uiDecorationLoadComponent2.LoadModelByModelId(modelId, 0, waitMeshStreaming: true, () =>
		{
			if (decorationHandle.Model == decorationModel && motorDataComponent.GetLoadSeq() == loadSeq)
			{
				motorDataComponent.SetDecorationId(partId, decorationId);
				finishCallBack?.Invoke();
			}
		});
		if (!uiMotorDecorationComponent.IsMotorModelLoaded())
		{
			UiModelUtil.Instance.SetVisible(decorationModel, visible: false);
		}
	}

	public void RefreshRoleInMotor(SkeletalObserverHandle? handle, int roleId, int skinId, string? animPath = null)
	{
		if (handle == null)
		{
			return;
		}
		UiModelBase model = handle.Model;
		if (model != null)
		{
			UiMotorRoleComponent uiMotorRoleComponent = model.CheckGetComponent<UiMotorRoleComponent>();
			UiMotorDataComponent uiMotorDataComponent = model.CheckGetComponent<UiMotorDataComponent>();
			if (uiMotorRoleComponent != null && uiMotorDataComponent != null)
			{
				uiMotorDataComponent.SetRoleData(roleId, skinId, animPath);
				uiMotorRoleComponent.Refresh();
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		MotorcycleUiModelUtil? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static MotorcycleUiModelUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
