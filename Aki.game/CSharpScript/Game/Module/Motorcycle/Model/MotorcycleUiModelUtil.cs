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

	public void CreateMotor(EUiModelUseWay useWay = EUiModelUseWay.MotorInMotorView)
	{
		UiSceneManager.Instance.InitMotorSkeletalHandle(useWay);
	}

	public void DestroyMotor()
	{
		UiSceneManager.Instance.DestroyMotorSkeletalHandle();
	}

	public void ClearMotorBuff()
	{
		GetMotorModel()?.CheckGetComponent<UiModelBuffComponent>()?.RemoveAllBuffId();
	}

	public UiModelBase? GetMotorModel()
	{
		return UiSceneManager.Instance.GetMotorSkeletalHandle()?.Model;
	}

	public void InitAutoRotateParam(float autoRotateDuration, ERotateAxis axis = ERotateAxis.Yaw, bool isPlus = true)
	{
		(GetMotorModel()?.CheckGetComponent<UiModelRotateComponent>())?.SetRotateParam(autoRotateDuration * 1000f, axis, isPlus);
	}

	public void SetAutoRotate(bool isAutoRotate)
	{
		UiModelRotateComponent uiModelRotateComponent = GetMotorModel()?.CheckGetComponent<UiModelRotateComponent>();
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

	public bool IsMotorCreated()
	{
		return GetMotorModel() != null;
	}

	public void ShowMotor(bool isShow)
	{
		UiModelBase motorModel = GetMotorModel();
		if (motorModel != null)
		{
			UiModelUtil.Instance.SetVisible(motorModel, isShow);
			motorModel.CheckGetComponent<UiMotorDecorationComponent>()?.ShowAllDecoration(isShow);
			motorModel.CheckGetComponent<UiMotorSoarWingComponent>()?.TrySetActive(isShow);
		}
	}

	public void SetSoarWingEnabled(bool isEnabled)
	{
		GetMotorModel()?.CheckGetComponent<UiMotorSoarWingComponent>()?.SetCanShowSoarWing(isEnabled);
	}

	public void ShowSoarWing(bool isShow)
	{
		GetMotorModel()?.CheckGetComponent<UiMotorSoarWingComponent>()?.TrySetActive(isShow);
	}

	public void ShowMotorLoadingIcon(bool isShow)
	{
		GetMotorModel()?.CheckGetComponent<UiModelLoadingIconComponent>()?.SetLoadingActive(isShow);
	}

	public void LoadEquippedMotor(Action<UiModelBase>? afterLoadCallBack = null)
	{
		MotorcycleUiModelParam motorEquipParam = GetMotorEquipParam();
		LoadMotorByParam(motorEquipParam, afterLoadCallBack);
	}

	public void LoadEquippedMotorAndRole(int roleId, int roleSkinId, string? animPath = null)
	{
		(GetMotorModel()?.CheckGetComponent<UiMotorDataComponent>())?.SetRoleData(roleId, roleSkinId, animPath);
		MotorcycleUiModelParam motorEquipParam = GetMotorEquipParam();
		LoadMotorByParam(motorEquipParam);
	}

	public void LoadMotorBySkinId(int skinId, Action<UiModelBase>? afterLoadCallBack = null)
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
			LoadMotorByParam(param, afterLoadCallBack);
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

	public void LoadMotorByParam(MotorcycleUiModelParam param, Action<UiModelBase>? afterLoadCallBack = null)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		UiModelBase model = GetMotorModel();
		if (model == null)
		{
			return;
		}
		UiModelLoadComponent uiModelLoadComponent = model.CheckGetComponent<UiModelLoadComponent>();
		UiModelActorComponent uiModelActorComponent = model.CheckGetComponent<UiModelActorComponent>();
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
			HandleSticker(stickerIds);
			LoadDecorations(list);
			motorSoarWingComponent.RefreshCurSoarWing();
			afterLoadCallBack?.Invoke(model);
			return;
		}
		ShowMotor(isShow: false);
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
		uiModelActorComponent.SetTransformByTag("RoleCase");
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
		LoadDecorations(list, CheckAllLoadFinish);
		void CheckAllLoadFinish()
		{
			if (!IsStale())
			{
				finishCount++;
				if (finishCount >= totalLoadCount)
				{
					PlayFrameBuff(frameBuffIds);
					PlayFrameAnim(frameAnimPath);
					HandleSticker(stickerIds);
					ShowMotor(isShow: true);
					motorSoarWingComponent.RefreshCurSoarWing();
					afterLoadCallBack?.Invoke(model);
				}
			}
		}
		bool IsStale()
		{
			return motorDataComponent.GetLoadSeq() != loadSeq;
		}
	}

	public void SetEmptySticker(int stickerPart)
	{
		if (stickerPart > 0)
		{
			GetMotorModel()?.CheckGetComponent<UiMotorStickerComponent>()?.RemoveStickerMaterial(stickerPart);
		}
	}

	public void AddMaterialByStickerId(int stickerId)
	{
		if (stickerId > 0)
		{
			GetMotorModel()?.CheckGetComponent<UiMotorStickerComponent>()?.AddStickerMaterial(stickerId);
		}
	}

	private void PlayFrameBuff(long[] frameBuffIds)
	{
		UiModelBase motorModel = GetMotorModel();
		if (motorModel == null)
		{
			return;
		}
		UiModelBuffComponent uiModelBuffComponent = motorModel.CheckGetComponent<UiModelBuffComponent>();
		if (uiModelBuffComponent != null)
		{
			uiModelBuffComponent.RemoveAllBuffId();
			foreach (long buffId in frameBuffIds)
			{
				uiModelBuffComponent.AddBuffByBuffId(buffId);
			}
		}
	}

	private void PlayFrameAnim(string frameAnimPath)
	{
		if (StringUtils.IsBlank(frameAnimPath))
		{
			return;
		}
		UiModelBase motorModel = GetMotorModel();
		if (motorModel == null)
		{
			return;
		}
		UiModelLoadComponent uiModelLoadComponent = motorModel.CheckGetComponent<UiModelLoadComponent>();
		UiModelAnimationComponent uiModelAnimationComponent = motorModel.CheckGetComponent<UiModelAnimationComponent>();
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

	private void HandleSticker(List<int> stickerIds)
	{
		int[] mOTORCYCLE_DIY_STICKER_PART = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART;
		for (int i = 0; i < mOTORCYCLE_DIY_STICKER_PART.Length; i++)
		{
			int num = ((stickerIds.Count > i) ? stickerIds[i] : 0);
			if (num == 0)
			{
				SetEmptySticker(mOTORCYCLE_DIY_STICKER_PART[i]);
			}
			else
			{
				AddMaterialByStickerId(num);
			}
		}
	}

	private void LoadDecorations(List<int> decorationIds, Action? oneLoadCallBack = null)
	{
		int[] mOTORCYCLE_DIY_DECORATION_PART = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART;
		for (int i = 0; i < mOTORCYCLE_DIY_DECORATION_PART.Length; i++)
		{
			int num = ((decorationIds.Count > i) ? decorationIds[i] : 0);
			if (num == 0)
			{
				SetEmptyDecoration(mOTORCYCLE_DIY_DECORATION_PART[i]);
			}
			else
			{
				AddDecoration(num, oneLoadCallBack);
			}
		}
	}

	public void SetEmptyDecoration(int decorationPart)
	{
		UiModelBase motorModel = GetMotorModel();
		if (motorModel != null)
		{
			UiMotorDataComponent uiMotorDataComponent = motorModel.CheckGetComponent<UiMotorDataComponent>();
			UiMotorDecorationComponent? uiMotorDecorationComponent = motorModel.CheckGetComponent<UiMotorDecorationComponent>();
			uiMotorDataComponent?.SetDecorationId(decorationPart, 0);
			uiMotorDecorationComponent?.RemoveDecorationSkeletalObserver(decorationPart);
		}
	}

	public void AddDecoration(int decorationId, Action? finishCallBack = null)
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
		UiModelBase motorModel = GetMotorModel();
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
		UiModelBase model = decorationHandle.Model;
		if (model == null)
		{
			return;
		}
		UiDecorationLoadComponent uiDecorationLoadComponent2 = model.CheckGetComponent<UiDecorationLoadComponent>();
		if (uiDecorationLoadComponent2 != null)
		{
			uiDecorationLoadComponent2.SetAttachActorComponent(uiModelActorComponent);
			uiDecorationLoadComponent2.SetAttachSkinId(motorDataComponent.GetSkinId());
			uiDecorationLoadComponent2.LoadModelByModelId(modelId, 0, waitMeshStreaming: true, () =>
			{
				motorDataComponent.SetDecorationId(partId, decorationId);
				finishCallBack?.Invoke();
			});
			if (!uiMotorDecorationComponent.IsMotorModelLoaded())
			{
				UiModelUtil.Instance.SetVisible(model, visible: false);
			}
		}
	}

	public void RefreshRoleInMotor(int roleId, int skinId, string? animPath = null)
	{
		SkeletalObserverHandle motorSkeletalHandle = UiSceneManager.Instance.GetMotorSkeletalHandle();
		if (motorSkeletalHandle == null)
		{
			return;
		}
		UiModelBase model = motorSkeletalHandle.Model;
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
