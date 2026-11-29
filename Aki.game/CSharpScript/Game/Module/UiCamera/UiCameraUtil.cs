using System;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public static class UiCameraUtil
{
	public static UiCameraHandleData? CreateHandleDataByView(EUiTabViewName viewName)
	{
		string viewName2 = viewName.ToString();
		string handleNameByView = UiCameraModel.Instance.GetHandleNameByView(viewName2);
		if (!string.IsNullOrEmpty(handleNameByView))
		{
			return CreateHandleData(handleNameByView, viewName2);
		}
		return null;
	}

	public static UiCameraHandleData? CreateHandleData(string handleName, string? viewName = null)
	{
		SUiCameraAnimationSettings sUiCameraAnimationSettings = UiCameraConfig.Instance?.GetUiCameraAnimationConfig(handleName);
		if ((UnrealScriptStructProxy)(object)sUiCameraAnimationSettings == (UnrealScriptStructProxy)null)
		{
			UiCameraConfigHandleData uiCameraConfigHandleData = new UiCameraConfigHandleData();
			InitializeHandleData(uiCameraConfigHandleData, handleName, viewName);
			return uiCameraConfigHandleData;
		}
		UiCameraHandleData uiCameraHandleData;
		if (sUiCameraAnimationSettings.IsEmptyState)
		{
			uiCameraHandleData = new UiCameraEmptyHandleData();
		}
		else
		{
			SeqCameraThings savedSeqCameraThings = CameraModel.Instance.MainModel.GetSavedSeqCameraThings();
			if (savedSeqCameraThings != null)
			{
				UiCameraSequenceHandleData uiCameraSequenceHandleData = new UiCameraSequenceHandleData();
				InitializeHandleData(uiCameraSequenceHandleData, handleName, viewName);
				uiCameraSequenceHandleData.SetSequenceCameraData(savedSeqCameraThings);
				return uiCameraSequenceHandleData;
			}
			TSoftObjectPtr<UObject> val = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)sUiCameraAnimationSettings.BlendInCameraSequence);
			if (UKismetSystemLibrary.IsValidSoftObjectReference(ref val))
			{
				uiCameraHandleData = new UiCameraSequenceHandleData();
			}
			else
			{
				uiCameraHandleData = (string.IsNullOrEmpty(sUiCameraAnimationSettings.ReplaceCameraTag) ? new UiCameraConfigHandleData() : new UiCameraActorTagHandleData());
			}
		}
		InitializeHandleData(uiCameraHandleData, handleName, viewName);
		return uiCameraHandleData;
	}

	public static UiCameraTransformHandleData? CreateTransformHandleData(string handleName, Nullable transform, string? viewName = null)
	{
		if ((UnrealScriptStructProxy)(object)UiCameraConfig.Instance?.GetUiCameraAnimationConfig(handleName) == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		UiCameraTransformHandleData uiCameraTransformHandleData = new UiCameraTransformHandleData();
		uiCameraTransformHandleData.SetTransform(transform);
		InitializeHandleData(uiCameraTransformHandleData, handleName, viewName);
		return uiCameraTransformHandleData;
	}

	public static UiCameraReplaceActorHandleData? CreateReplaceActorHandleData(string handleName, ACineCameraActor replaceCameraActor, string? viewName = null)
	{
		if ((UnrealScriptStructProxy)(object)UiCameraConfig.Instance?.GetUiCameraAnimationConfig(handleName) == (UnrealScriptStructProxy)null || !((UnrealObject)replaceCameraActor).IsValid())
		{
			return null;
		}
		UiCameraReplaceActorHandleData uiCameraReplaceActorHandleData = new UiCameraReplaceActorHandleData();
		uiCameraReplaceActorHandleData.SetReplaceCameraActor(replaceCameraActor);
		InitializeHandleData(uiCameraReplaceActorHandleData, handleName, viewName);
		return uiCameraReplaceActorHandleData;
	}

	private static void InitializeHandleData(UiCameraHandleData handleData, string handleName, string? viewName)
	{
		handleData.Initialize(handleName, viewName);
	}
}
