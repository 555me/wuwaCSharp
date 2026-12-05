using System;
using System.Collections.Generic;
using UnrealEngine;

public static class SpecialItemSummonUiModelUtil
{
	public static void CreateSummon()
	{
		UiSceneManager.Instance.InitSpecialItemSummonSkeletalHandle();
	}

	public static void DestroySummon()
	{
		UiSceneManager.Instance.DestroySpecialItemSummonSkeletalHandle();
	}

	public static UiModelBase? GetSummonModel()
	{
		return UiSceneManager.Instance.GetSpecialItemSummonSkeletalHandle()?.Model;
	}

	public static void ShowSummon(bool isShow)
	{
		UiModelBase summonModel = GetSummonModel();
		if (summonModel != null)
		{
			UiModelUtil.Instance.SetVisible(summonModel, isShow);
		}
	}

	public static void SetTransform(string caseTag)
	{
		GetSummonModel()?.CheckGetComponent<UiModelActorComponent>()?.SetTransformByTag(caseTag);
	}

	public static void PlayDisplayMontage(string montagePath, string sectionName)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		UiModelBase summonModel = GetSummonModel();
		if (summonModel == null)
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)96, "[SpecialItemSummon] PlayDisplayMontage model为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UiModelAnimationComponent uiModelAnimationComponent = summonModel.CheckGetComponent<UiModelAnimationComponent>();
		if (uiModelAnimationComponent == null)
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)96, "[SpecialItemSummon] PlayDisplayMontage 动画组件为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UAnimMontage loadedMontage = GetLoadedMontage(montagePath);
		if (loadedMontage == null)
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)96, "[SpecialItemSummon] 展示蒙太奇未预加载", new ReadOnlySpan<(string, object)>(("montagePath", (object)montagePath)));
			return;
		}
		uiModelAnimationComponent.PlayMontage(loadedMontage);
		uiModelAnimationComponent.JumpToSection(FNameUtil.GetDynamicFName(sectionName).Value, loadedMontage);
	}

	public static void JumpToDisplaySection(string montagePath, string sectionName)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UiModelAnimationComponent uiModelAnimationComponent = GetSummonModel()?.CheckGetComponent<UiModelAnimationComponent>();
		UAnimMontage loadedMontage = GetLoadedMontage(montagePath);
		if (uiModelAnimationComponent != null && loadedMontage != null)
		{
			uiModelAnimationComponent.JumpToSection(FNameUtil.GetDynamicFName(sectionName).Value, loadedMontage);
		}
	}

	public static Nullable GetCurrentDisplaySection()
	{
		return (GetSummonModel()?.CheckGetComponent<UiModelAnimationComponent>())?.GetCurrentSection();
	}

	public static UAnimMontage? GetLoadedMontage(string montagePath)
	{
		UObject? obj = (GetSummonModel()?.CheckGetComponent<UiModelLoadComponent>())?.GetLoadedResource(montagePath);
		return (UAnimMontage?)(object)((obj is UAnimMontage) ? obj : null);
	}

	public static void StopDisplayMontage()
	{
		(GetSummonModel()?.CheckGetComponent<UiModelAnimationComponent>())?.StopMontage();
	}

	public static void LoadSummon(int modelId, string displayMontagePath = "", Action? onLoadFinished = null)
	{
		UiModelBase summonModel = GetSummonModel();
		if (summonModel == null)
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)96, "[SpecialItemSummon] LoadSummon model为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UiModelLoadComponent? uiModelLoadComponent = summonModel.CheckGetComponent<UiModelLoadComponent>();
		List<string> list = new List<string>();
		if (displayMontagePath != "")
		{
			list.Add(displayMontagePath);
		}
		uiModelLoadComponent.LoadModelByModelId(modelId, waitMeshStreaming: true, FinishCallBack, list);
		void FinishCallBack()
		{
			UiModelBase summonModel2 = GetSummonModel();
			if (summonModel2 != null)
			{
				UiModelUtil.Instance.SetVisible(summonModel2, visible: true);
				onLoadFinished?.Invoke();
			}
		}
	}
}
