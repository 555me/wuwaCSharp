using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class OrbitalCameraPlayerComponent : EntityComponent
{
	private CameraModelInstance? CameraModelInstanceInternal;

	private static readonly FName SequenceCamera = new FName("SequenceCamera");

	private SequenceCameraDisplayComponent? DisplayComponent;

	private ULevelSequence? CameraSequence;

	private ALevelSequenceActor? CameraSequenceActor;

	private ULevelSequencePlayer? CameraSequencePlayer;

	private string? ResourcePath;

	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector EndLocation = Vector.Create();

	private readonly Vector Direct = Vector.Create();

	private float Distance;

	private float BlendInTime;

	private float BlendOutTime;

	private float FrameLength;

	private readonly TArray<AActor> BindingActors = new TArray<AActor>();

	private readonly FFrameTime CurrentFrame = new FFrameTime();

	private readonly Vector TmpVector = Vector.Create();

	private int? DisableKey;

	public override bool NeedCreateInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		CameraModelInstanceInternal = ((args != null) ? args.GetP1<CameraModelInstance>() : null);
		return ((EntityComponent)this).OnCreate(args);
	}

	protected override bool OnStart()
	{
		DisplayComponent = ((EntityComponent)this).Entity.GetComponent<SequenceCameraDisplayComponent>();
		DisableKey = ((EntityComponent)this).Disable("[OrbitalCameraPlayerComponent.OnStart]");
		EventSystem.Instance.Add<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnModeChanged);
		return true;
	}

	protected override bool OnEnd()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		CameraSequence = null;
		if (CameraSequenceActor != null)
		{
			ALevelSequenceActor tmp = CameraSequenceActor;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("OrbitalCameraPlayerComponent.OnEnd", (AActor)(object)tmp, (TClearFunction)null);
			}), (Stat)null, (string)null);
			CameraSequenceActor = null;
			CameraSequencePlayer = null;
		}
		EventSystem.Instance.Remove<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnModeChanged);
		return true;
	}

	protected void OnModeChanged(ECustomCameraMode newMode, ECustomCameraMode? oldMode, string cameraName)
	{
		if (cameraName != CameraModelInstanceInternal?.CameraName)
		{
			return;
		}
		if (newMode == ECustomCameraMode.Orbital)
		{
			if (DisableKey.HasValue)
			{
				((EntityComponent)this).Enable((int?)DisableKey.Value, "[OrbitalCameraPlayerComponent.OnModeChanged] newMode == Orbital");
				DisableKey = null;
			}
		}
		else if (oldMode == ECustomCameraMode.Orbital)
		{
			int valueOrDefault = DisableKey.GetValueOrDefault();
			if (!DisableKey.HasValue)
			{
				valueOrDefault = ((EntityComponent)this).Disable("[OrbitalCameraPlayerComponent.OnModeChanged] oldMode == Orbital");
				DisableKey = valueOrDefault;
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (CameraSequenceActor == null)
		{
			if (DisableKey.HasValue)
			{
				Log.Instance.Error((ELogModule)28, (ELogAuthor)6, "OrbitalCamera Impossible Tick!", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				DisableKey = ((EntityComponent)this).Disable("[OrbitalCameraPlayerComponent.OnTick] CameraSequenceActor无效");
			}
		}
		else
		{
			float process = GetProcess();
			GetCurrentFrame(process);
			((UMovieSceneSequencePlayer)CameraSequencePlayer).PlayToFrame(CurrentFrame);
		}
	}

	public void PlayCameraOrbitalPath(string levelSequencePath, Vector startLocation, Vector endLocation, float blendInTime, float blendOutTime)
	{
		Log.Instance.Info((ELogModule)86, (ELogAuthor)6, "Orbital Play", default(ReadOnlySpan<(string, object)>));
		ResourcePath = levelSequencePath;
		StartLocation.FromUeVector(startLocation);
		EndLocation.FromUeVector(endLocation);
		BlendInTime = blendInTime;
		BlendOutTime = blendOutTime;
		EndLocation.Subtraction(StartLocation, Direct);
		Distance = (float)Direct.Size();
		Direct.DivisionEqual((double)Distance);
		SetupCameraSpline();
	}

	public void PlayCameraOrbital(ULevelSequence levelSequence, FVector startLocation, FVector endLocation, float blendInTime, float blendOutTime)
	{
		Log.Instance.Info((ELogModule)86, (ELogAuthor)6, "Orbital Play", default(ReadOnlySpan<(string, object)>));
		CameraSequence = levelSequence;
		StartLocation.FromUeVector(ref startLocation);
		EndLocation.FromUeVector(ref endLocation);
		BlendInTime = blendInTime;
		BlendOutTime = blendOutTime;
		EndLocation.Subtraction(StartLocation, Direct);
		Distance = (float)Direct.Size();
		Direct.DivisionEqual((double)Distance);
		PlayInternal();
	}

	public void StopCameraOrbital()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		Log.Instance.Info((ELogModule)28, (ELogAuthor)6, "Orbital Stop", default(ReadOnlySpan<(string, object)>));
		if (string.IsNullOrEmpty(ResourcePath) && CameraSequence == null)
		{
			return;
		}
		CameraModelInstanceInternal.FightCamera.LogicComponent.SetRotation(CameraUtility.GetCameraDefaultFocusUeRotator());
		CameraController.Instance.ExitCameraMode(ECustomCameraMode.Orbital, BlendOutTime, (EViewTargetBlendFunction)0, 0f, null, CameraModelInstanceInternal.CameraName);
		CameraSequence = null;
		if (CameraSequenceActor != null)
		{
			((UMovieSceneSequencePlayer)CameraSequencePlayer).Stop();
			ALevelSequenceActor tmp = CameraSequenceActor;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ActorSystem.Instance.Put("OrbitalCameraPlayerComponent.StopCameraOrbital", (AActor)(object)tmp, (TClearFunction)null);
			}), (Stat)null, (string)null);
			CameraSequenceActor = null;
			CameraSequencePlayer = null;
		}
		else
		{
			Log.Instance.Warn((ELogModule)28, (ELogAuthor)6, "Orbital: No CameraSequenceActor", default(ReadOnlySpan<(string, object)>));
		}
		ResourcePath = null;
	}

	private void SetupCameraSpline()
	{
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(ResourcePath, (Action<ULevelSequence, string>)LoadComplete, 100, "js_undefined");
	}

	private void LoadComplete(ULevelSequence? levelSequence, string path)
	{
		Log.Instance.Info((ELogModule)28, (ELogAuthor)6, "Orbital LoadComplete", default(ReadOnlySpan<(string, object)>));
		if (!(path != ResourcePath))
		{
			CameraSequence = levelSequence;
			PlayInternal();
		}
	}

	private void PlayInternal()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
		val.bDisableMovementInput = false;
		val.bDisableLookAtInput = false;
		AActor val2 = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, false);
		CameraSequenceActor = (ALevelSequenceActor?)(object)((val2 is ALevelSequenceActor) ? val2 : null);
		CameraSequenceActor.PlaybackSettings = val;
		CameraSequenceActor.SetSequence(CameraSequence);
		CameraSequenceActor.bOverrideInstanceData = true;
		CameraSequencePlayer = CameraSequenceActor.SequencePlayer;
		((UMovieSceneSequencePlayer)CameraSequencePlayer).Play();
		((UMovieSceneSequencePlayer)CameraSequencePlayer).SetPlayRate(0f);
		((UMovieSceneSequencePlayer)CameraSequencePlayer).Pause();
		BindingActors.Add((AActor)(object)DisplayComponent.CineCamera);
		CameraSequenceActor.SetBindingByTag(SequenceCamera, ref BindingActors, false, false);
		BindingActors.Empty(true);
		FrameLength = ((UMovieSceneSequencePlayer)CameraSequencePlayer).GetEndTime().Time.FrameNumber.Value;
		CameraController.Instance.EnterCameraMode(ECustomCameraMode.Orbital, BlendInTime, (EViewTargetBlendFunction)0, 0f, null, bMustCallback: false, CameraModelInstanceInternal.CameraName);
	}

	private float GetProcess()
	{
		if (Global.BaseCharacter == null || (double)Distance < 1E-08)
		{
			return 0f;
		}
		Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy.Subtraction(StartLocation, TmpVector);
		double num = TmpVector.DotProduct(Direct) / (double)Distance;
		return (float)MathUtils.Instance.Clamp(num, 0.0, 1.0);
	}

	private void GetCurrentFrame(float process)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		float num = process * FrameLength;
		float num2 = (float)Math.Floor(num);
		float subFrame = num - num2;
		CurrentFrame.FrameNumber = new FFrameNumber
		{
			Value = (int)num2
		};
		CurrentFrame.SubFrame = subFrame;
	}

	protected override bool OnClear()
	{
		CameraModelInstanceInternal = null;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		OrbitalCameraPlayerComponent orbitalCameraPlayerComponent = (OrbitalCameraPlayerComponent)(object)componentTemplate;
		if (orbitalCameraPlayerComponent.CameraModelInstanceInternal == null)
		{
			CameraModelInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraModelInstanceInternal), "CameraModelInstanceInternal"))
		{
			return false;
		}
		if (orbitalCameraPlayerComponent.DisplayComponent == null)
		{
			DisplayComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisplayComponent), "DisplayComponent"))
		{
			return false;
		}
		if (orbitalCameraPlayerComponent.CameraSequence == null)
		{
			CameraSequence = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraSequence), "CameraSequence"))
		{
			return false;
		}
		if (orbitalCameraPlayerComponent.CameraSequenceActor == null)
		{
			CameraSequenceActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraSequenceActor), "CameraSequenceActor"))
		{
			return false;
		}
		if (orbitalCameraPlayerComponent.CameraSequencePlayer == null)
		{
			CameraSequencePlayer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraSequencePlayer), "CameraSequencePlayer"))
		{
			return false;
		}
		ResourcePath = orbitalCameraPlayerComponent.ResourcePath;
		if (orbitalCameraPlayerComponent.StartLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StartLocation), "StartLocation"))
		{
			return false;
		}
		if (orbitalCameraPlayerComponent.EndLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndLocation), "EndLocation"))
		{
			return false;
		}
		if (orbitalCameraPlayerComponent.Direct != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Direct), "Direct"))
		{
			return false;
		}
		Distance = orbitalCameraPlayerComponent.Distance;
		BlendInTime = orbitalCameraPlayerComponent.BlendInTime;
		BlendOutTime = orbitalCameraPlayerComponent.BlendOutTime;
		FrameLength = orbitalCameraPlayerComponent.FrameLength;
		if (orbitalCameraPlayerComponent.BindingActors != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BindingActors), "BindingActors"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)orbitalCameraPlayerComponent.CurrentFrame != (UnrealScriptStructProxy)null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentFrame), "CurrentFrame"))
		{
			return false;
		}
		if (orbitalCameraPlayerComponent.TmpVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		DisableKey = orbitalCameraPlayerComponent.DisableKey;
		return true;
	}

	public OrbitalCameraPlayerComponent()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
	}

	static OrbitalCameraPlayerComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
