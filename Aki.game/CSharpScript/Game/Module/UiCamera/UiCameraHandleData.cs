using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public abstract class UiCameraHandleData
{
	private int HandleId;

	private int? ViewId;

	private string HandleName = string.Empty;

	private string ViewName = string.Empty;

	private AActor? TargetActor;

	private USkeletalMeshComponent? TargetSkeletalMesh;

	private string? TargetBodyKey;

	protected EUiCameraAnimationTargetType TargetType { get; set; }

	protected SUiCameraAnimationSettings? CameraSettings { get; set; }

	protected bool SkipApply { get; set; }

	protected FVectorDouble Location
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	protected FRotator Rotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	protected float ArmLength { get; set; }

	protected FVectorDouble ArmOffsetLocation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	protected FRotator ArmOffsetRotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	protected bool ArmCollisionTest { get; set; }

	protected float FieldOfView { get; set; }

	protected float FocalDistance { get; set; }

	protected float Aperture { get; set; }

	protected float FocalRegion { get; set; }

	protected float PostProcessBlendWeight { get; set; }

	protected UiCameraHandleData()
	{
	}

	protected UiCameraHandleData(string handleName)
	{
		HandleName = handleName;
	}

	internal void Initialize(string handleName, string? viewName)
	{
		HandleName = handleName;
		ViewName = viewName ?? string.Empty;
	}

	internal void AssignHandleId(int handleId)
	{
		if (HandleId == 0)
		{
			HandleId = handleId;
		}
	}

	internal void SetViewId(int? viewId)
	{
		ViewId = viewId;
	}

	internal void SetHandleName(string handleName)
	{
		HandleName = handleName;
	}

	public abstract bool Refresh(UiCameraModel model);

	protected internal bool RefreshConfigData(UiCameraModel model)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ResetCameraData();
		CameraSettings = UiCameraConfig.Instance.GetUiCameraAnimationConfig(GetHandleName());
		if ((UnrealScriptStructProxy)(object)CameraSettings == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		TargetType = TEnumAsByte<EUiCameraAnimationTargetType>.op_Implicit(CameraSettings.TargetType);
		return RefreshTargetData(model);
	}

	protected bool RefreshTargetData(UiCameraModel model)
	{
		if (TargetType != EUiCameraAnimationTargetType.None)
		{
			UiCameraTargetType targetType = model.GetTargetType(TargetType, CameraSettings);
			if (targetType == null)
			{
				return false;
			}
			TargetActor = targetType.Actor;
			TargetSkeletalMesh = targetType.SkeletalMesh;
			TargetBodyKey = targetType.BodyKey;
		}
		return true;
	}

	public int GetHandleId()
	{
		return HandleId;
	}

	public int? GetViewId()
	{
		return ViewId;
	}

	public string GetHandleName()
	{
		return HandleName;
	}

	public string GetViewName()
	{
		return ViewName;
	}

	public EUiCameraAnimationTargetType GetTargetType()
	{
		return TargetType;
	}

	public SUiCameraAnimationSettings? GetUiCameraAnimationConfig()
	{
		return CameraSettings;
	}

	public AActor? GetTargetActor()
	{
		return TargetActor;
	}

	public USkeletalMeshComponent? GetTargetSkeletalMesh()
	{
		return TargetSkeletalMesh;
	}

	public string? GetTargetBodyKey()
	{
		return TargetBodyKey;
	}

	public bool ShouldSkipApply()
	{
		return SkipApply;
	}

	public FVectorDouble GetTargetLocation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Location;
	}

	public FRotator GetTargetRotation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Rotation;
	}

	public float GetTargetArmLength()
	{
		return ArmLength;
	}

	public FVectorDouble GetTargetArmOffsetLocation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ArmOffsetLocation;
	}

	public FRotator GetTargetArmOffsetRotation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ArmOffsetRotation;
	}

	public bool GetTargetArmCollisionTest()
	{
		return ArmCollisionTest;
	}

	public float GetTargetFieldOfView()
	{
		return FieldOfView;
	}

	public float GetTargetFocalDistance()
	{
		return FocalDistance;
	}

	public float GetTargetAperture()
	{
		return Aperture;
	}

	public float GetTargetFocalRegion()
	{
		return FocalRegion;
	}

	public float GetTargetPostProcessBlendWeight()
	{
		return PostProcessBlendWeight;
	}

	public bool IsSameState(UiCameraHandleData other)
	{
		if (GetType() == other.GetType() && HandleId != 0 && HandleId == other.HandleId && HandleName == other.HandleName && ViewName == other.ViewName)
		{
			return ViewId == other.ViewId;
		}
		return false;
	}

	public override string ToString()
	{
		return $"HandleId:{HandleId},ViewId:{ViewId},HandleName:{HandleName},ViewName:{ViewName}";
	}

	protected void ResetCameraData()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		TargetActor = null;
		TargetSkeletalMesh = null;
		TargetBodyKey = null;
		Location = FVectorDouble.ZeroVector;
		Rotation = FRotator.ZeroRotator;
		ArmLength = 0f;
		ArmOffsetLocation = FVectorDouble.ZeroVector;
		ArmOffsetRotation = FRotator.ZeroRotator;
		ArmCollisionTest = false;
		FieldOfView = 0f;
		FocalDistance = 0f;
		Aperture = 0f;
		FocalRegion = 0f;
		PostProcessBlendWeight = 0f;
	}
}
