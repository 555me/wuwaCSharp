using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.World.Define;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class SequenceCamera(int id, int index) : Entity(id, index)
{
	private CameraModelInstance? CameraModelInstanceInternal;

	private ALevelSequenceActor? LevelSequenceActorInternal;

	private readonly Dictionary<string, SequenceSeparateCameraBinding> SeparateCameraBindings = new Dictionary<string, SequenceSeparateCameraBinding>();

	private bool IsMainCameraLayoutOverridden;

	public SequenceCameraDisplayComponent? DisplayComponent { get; private set; }

	public SequenceCameraPlayerComponent? PlayerComponent { get; private set; }

	protected override TsGameBudgetGroupConfig StaticGameBudgetConfig()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		return new TsGameBudgetGroupConfig(GameBudgetAllocatorConfigCreator.Instance.TsAlwaysTick2Config);
	}

	public void SetPlayCameraSequenceEnabled(bool enabled)
	{
		PlayerComponent?.SetPlayCameraSequenceEnabled(enabled);
	}

	public void SetSeparateSequencePlayerLogicEnabled(bool enabled)
	{
		PlayerComponent?.SetSeparateSequencePlayerLogicEnabled(enabled);
	}

	public void RegisterLevelSequenceActor(ALevelSequenceActor levelSequenceActor)
	{
		if (levelSequenceActor == null || !((UnrealObject)levelSequenceActor).IsValid())
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)104, "拒绝注册无效的主屏LevelSequenceActor", default(ReadOnlySpan<(string, object)>));
		}
		else if (LevelSequenceActorInternal != levelSequenceActor)
		{
			AKuroSplitScreenPreviewController.RequestRuntimeTakeover("主屏LevelSequenceActor注册接管");
			if (LevelSequenceActorInternal != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("oldActor", GetActorName(LevelSequenceActorInternal));
				buffer[1] = ("newActor", GetActorName(levelSequenceActor));
				instance.Warn((ELogModule)28, (ELogAuthor)104, "主屏SequenceCamera注册被新的LevelSequenceActor覆盖", (ReadOnlySpan<(string, object)>)buffer);
				ReleaseSeparateCameraSession(LevelSequenceActorInternal);
			}
			LevelSequenceActorInternal = levelSequenceActor;
		}
	}

	public void UnregisterLevelSequenceActor(ALevelSequenceActor levelSequenceActor)
	{
		if (LevelSequenceActorInternal == levelSequenceActor)
		{
			ReleaseSeparateCameraSession(levelSequenceActor);
			LevelSequenceActorInternal = null;
		}
	}

	public ALevelSequenceActor? GetLevelSequenceActor()
	{
		ALevelSequenceActor? levelSequenceActorInternal = LevelSequenceActorInternal;
		if (levelSequenceActorInternal == null || !((UnrealObject)levelSequenceActorInternal).IsValid())
		{
			return null;
		}
		return LevelSequenceActorInternal;
	}

	public bool HasSeparateCameraTagBinding(FName sequenceCameraTag)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (SequenceSeparateCameraBinding value in SeparateCameraBindings.Values)
		{
			if (value.SequenceCameraTag == sequenceCameraTag)
			{
				return true;
			}
		}
		return false;
	}

	public void RegisterSeparateCameraBinding(string cameraName, FName sequenceCameraTag, BP_CineCamera_C cineCamera, CameraModelInstance cameraModel)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SeparateCameraBindings[cameraName] = new SequenceSeparateCameraBinding(sequenceCameraTag, cineCamera, cameraModel);
	}

	public void RemoveSeparateCameraBinding(string cameraName)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		SeparateCameraBindings.TryGetValue(cameraName, out SequenceSeparateCameraBinding value);
		ALevelSequenceActor levelSequenceActorInternal = LevelSequenceActorInternal;
		SeparateCameraBindings.Remove(cameraName);
		if (value != null && levelSequenceActorInternal != null && ((UnrealObject)levelSequenceActorInternal).IsValid())
		{
			BP_CineCamera_C cineCamera = value.CineCamera;
			if (cineCamera != null && ((UnrealObject)cineCamera).IsValid())
			{
				levelSequenceActorInternal.RemoveBindingByTag(value.SequenceCameraTag, (AActor)(object)value.CineCamera, true);
			}
		}
	}

	public void MarkMainCameraLayoutOverridden()
	{
		IsMainCameraLayoutOverridden = true;
	}

	public void ClearMainCameraLayoutOverride()
	{
		IsMainCameraLayoutOverridden = false;
	}

	private static string GetActorName(ALevelSequenceActor levelSequenceActor)
	{
		if (!((UnrealObject)levelSequenceActor).IsValid())
		{
			return "InvalidActor";
		}
		return ((UnrealUObject)levelSequenceActor).GetName();
	}

	private void ReleaseSeparateCameraSession(ALevelSequenceActor? levelSequenceActor)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, SequenceSeparateCameraBinding> dictionary = new Dictionary<string, SequenceSeparateCameraBinding>(SeparateCameraBindings);
		bool isMainCameraLayoutOverridden = IsMainCameraLayoutOverridden;
		SeparateCameraBindings.Clear();
		IsMainCameraLayoutOverridden = false;
		foreach (var (cameraName, sequenceSeparateCameraBinding2) in dictionary)
		{
			if (levelSequenceActor != null && ((UnrealObject)levelSequenceActor).IsValid() && ((UnrealObject)sequenceSeparateCameraBinding2.CineCamera).IsValid())
			{
				levelSequenceActor.RemoveBindingByTag(sequenceSeparateCameraBinding2.SequenceCameraTag, (AActor)(object)sequenceSeparateCameraBinding2.CineCamera, true);
			}
			sequenceSeparateCameraBinding2.CameraModel.ReleaseOwnedSequenceSeparateCamera(cameraName);
		}
		if (isMainCameraLayoutOverridden)
		{
			CameraModelInstanceInternal?.ResetMainCameraLayout();
		}
	}

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		CameraModelInstance cameraModelInstance = ((args != null) ? args.GetP1<CameraModelInstance>() : null);
		if (cameraModelInstance == null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "Invalid CameraModelInstance on Create SequenceCamera", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CameraModelInstanceInternal = cameraModelInstance;
		IEntityArgs val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<SequenceCameraDisplayComponent>((int?)null, val))
		{
			return false;
		}
		val = args;
		if (!(EntityComponent)(object)((Entity)this).AddComponent<SequenceCameraPlayerComponent>((int?)null, val))
		{
			return false;
		}
		((Entity)this).RegisterToGameBudgetController((AActor)null);
		return true;
	}

	protected override bool OnStart()
	{
		DisplayComponent = ((Entity)this).GetComponent<SequenceCameraDisplayComponent>();
		PlayerComponent = ((Entity)this).GetComponent<SequenceCameraPlayerComponent>();
		return true;
	}

	protected override bool OnClear()
	{
		ReleaseSeparateCameraSession(LevelSequenceActorInternal);
		LevelSequenceActorInternal = null;
		CameraModelInstanceInternal = null;
		DisplayComponent = null;
		PlayerComponent = null;
		return true;
	}
}
