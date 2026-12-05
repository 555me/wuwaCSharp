using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ProjectPuzzle;

public class ProjectorModel : ModelBase
{
	public int EntityId;

	public bool IsActive;

	public bool IsCompleted;

	public float RotationSpeed;

	public float DragRotationCoefficient;

	public float MatchTolerance;

	public Rotator[] TargetRotators = Array.Empty<Rotator>();

	public Action<bool>? FinishCallback;

	public AActor? AttachActor;

	public readonly Rotator InitialAttachRelativeRotator = Rotator.Create();

	public AActor? BackgroundActor;

	public int BackgroundDecalEffectId;

	public AStaticMeshActor? ShadowCompensationActor;

	public int RotationAudioHandle;

	public float FrameDragAngle;

	public float FrameStickAngle;

	public bool HasLastArcballVector;

	public float DragCenterX;

	public float DragCenterY;

	public readonly Vector LastArcballVector = Vector.Create();

	public readonly Vector TempArcballVector = Vector.Create();

	public readonly Vector TempAxis = Vector.Create();

	public readonly Vector TempWorldAxis = Vector.Create();

	public readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public readonly Quat TempQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public readonly Rotator TempRotator = Rotator.Create();

	private static ProjectorModel? _Instance;

	public static ProjectorModel Instance => _Instance;

	public void InitFromComponent(int entityId, float rotationSpeed, float dragRotationCoefficient, float matchTolerance, Rotator[] targetRotators, Action<bool> finishCallback)
	{
		IsActive = true;
		EntityId = entityId;
		RotationSpeed = rotationSpeed;
		DragRotationCoefficient = dragRotationCoefficient;
		MatchTolerance = matchTolerance;
		IsCompleted = false;
		FinishCallback = finishCallback;
		if (targetRotators.Length == 0)
		{
			TargetRotators = Array.Empty<Rotator>();
		}
		else
		{
			Rotator[] array = new Rotator[targetRotators.Length];
			Array.Copy(targetRotators, array, targetRotators.Length);
			TargetRotators = array;
		}
		ResetInputState();
	}

	protected override bool OnClear()
	{
		Reset();
		return true;
	}

	public void ResetInputState()
	{
		HasLastArcballVector = false;
		DragCenterX = 0f;
		DragCenterY = 0f;
		FrameDragAngle = 0f;
		FrameStickAngle = 0f;
		LastArcballVector.Reset();
		TempArcballVector.Reset();
		TempAxis.Reset();
		TempWorldAxis.Reset();
	}

	public void Reset()
	{
		EntityId = 0;
		IsActive = false;
		IsCompleted = false;
		RotationSpeed = 0f;
		DragRotationCoefficient = 0f;
		MatchTolerance = 0f;
		TargetRotators = Array.Empty<Rotator>();
		FinishCallback = null;
		AttachActor = null;
		InitialAttachRelativeRotator.Set(0f, 0f, 0f);
		BackgroundActor = null;
		BackgroundDecalEffectId = 0;
		ShadowCompensationActor = null;
		RotationAudioHandle = 0;
		ResetInputState();
	}

	public static ProjectorModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ProjectorModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ProjectorModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
