using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraSpecialGameplayController : CameraControllerBase
{
	public ACameraActor? CameraActor;

	private ISpecialGameplayCamera? CurrentGameplay;

	private int? CurrentGameplayId;

	public CameraSpecialGameplayController(FightCameraLogicComponent camera)
		: base(camera)
	{
	}

	public override string Name()
	{
		return "SpecialGameplayController";
	}

	protected override void OnInit()
	{
		Lock(this);
	}

	protected override void UpdateInternal(float deltaTime)
	{
		CurrentGameplay?.Update(deltaTime);
	}

	public void EnterSpecialGameplayController(int gameplayId, float blendInTime = 0f, EViewTargetBlendFunction blendFunction = (EViewTargetBlendFunction)0, TsBaseCharacter? character = null, PhotoCameraType? defaultPhotoMode = null, PhotoCameraLensState? pendingPhotoLens = null)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		CurrentGameplay?.OnDestroy();
		CurrentGameplay = null;
		CurrentGameplayId = null;
		if (CameraActor == null)
		{
			CameraActor = CameraController.Instance.SpawnCameraActor();
		}
		if (gameplayId == 5)
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)CameraActor, "EnterSpecialGameplayController", blendInTime, blendFunction, 0f, true, false, Camera.CameraModel.CameraName);
		}
		else
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)CameraActor, "EnterSpecialGameplayController", blendInTime, blendFunction, 0f, false, false, Camera.CameraModel.CameraName);
		}
		if (SpecialGameplayCamera.GameplayMap.ContainsKey(gameplayId))
		{
			CurrentGameplay = SpecialGameplayCamera.GameplayMap[gameplayId]();
			CurrentGameplayId = gameplayId;
			if (gameplayId == 4)
			{
				PhotoCamera photoCamera = (PhotoCamera)CurrentGameplay;
				if (character != null)
				{
					photoCamera.SetCharacter(character);
				}
				if (defaultPhotoMode.HasValue)
				{
					photoCamera.SetDefaultMode(defaultPhotoMode.Value);
				}
				photoCamera.SetPendingLens(pendingPhotoLens);
			}
			CurrentGameplay.OnInit(CameraActor, CameraModel);
		}
		Unlock(this);
	}

	public void ExitSpecialGameplayController(float blendOutTime = 0f, bool useLastCameraCache = false)
	{
		CameraModelInstance cameraModel = CameraModel;
		ACameraActor val = cameraModel?.FightCamera?.DisplayComponent?.CameraActor;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)val, "ExitSpecialGameplayController", blendOutTime, (EViewTargetBlendFunction)0, 0f, useLastCameraCache, useLastCameraCache, cameraModel.CameraName);
		}
		if (CameraActor != null)
		{
			ActorSystem.Instance.Put("CameraSpecialGameplayController.ExitSpecialGameplayController", (AActor)(object)CameraActor, (TClearFunction)null);
			CameraActor = null;
		}
		CurrentGameplay?.OnDestroy();
		CurrentGameplay = null;
		CurrentGameplayId = null;
		Lock(this);
	}

	public bool CheckIsInSpecialGameplay(int gameplayId)
	{
		return CurrentGameplayId == gameplayId;
	}

	public T? GetCurrentGameplay<T>() where T : class, ISpecialGameplayCamera
	{
		return CurrentGameplay as T;
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "CameraActor":
			value = CameraActor;
			return true;
		case "CurrentGameplay":
			value = CurrentGameplay;
			return true;
		case "CurrentGameplayId":
			value = CurrentGameplayId;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		switch (key)
		{
		case "CameraActor":
			CameraActor = (ACameraActor)value;
			break;
		case "CurrentGameplay":
			CurrentGameplay = (ISpecialGameplayCamera)value;
			break;
		case "CurrentGameplayId":
			CurrentGameplayId = (int?)value;
			break;
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("CameraActor", CameraActor);
		yield return ("CurrentGameplay", CurrentGameplay);
		yield return ("CurrentGameplayId", CurrentGameplayId);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
