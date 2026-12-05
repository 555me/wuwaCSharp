using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class ManipulaterModel : ModelBase
{
	public enum EManipulaterMode
	{
		BigWorld,
		Boss
	}

	private EManipulaterMode ManipulateMode;

	private Vector TargetPartLocation = Vector.ZeroVectorProxy;

	public Vector? ExitHoldingStateCameraLocation;

	private int ShowLandTipsCount;

	private readonly HashSet<Entity> InRangeShowLandTipsEntity = new HashSet<Entity>();

	private TArray<FVectorDouble>? ProjectilePath;

	private TArray<FVectorDouble>? AfterPortalProjectilePath;

	private Nullable AfterPortalStartPosition;

	private static ManipulaterModel? _Instance;

	public static ManipulaterModel Instance => _Instance;

	public void SetManipulateMode(EManipulaterMode mode)
	{
		ManipulateMode = mode;
	}

	public EManipulaterMode GetManipulateMode()
	{
		return ManipulateMode;
	}

	public void SetTargetPartLocation(Vector offset)
	{
		TargetPartLocation = offset;
	}

	public Vector GetTargetPartLocation()
	{
		return TargetPartLocation;
	}

	public bool NeedShowLandTips()
	{
		return ShowLandTipsCount > 0;
	}

	public void AddShowLandTipsCount(Entity entity)
	{
		if (!InRangeShowLandTipsEntity.Contains(entity))
		{
			if (ShowLandTipsCount == 0)
			{
				EventSystem.Instance.Emit(EEventName.OnManipulateShowLandTips, p1: true);
			}
			ShowLandTipsCount++;
			InRangeShowLandTipsEntity.Add(entity);
		}
	}

	public void RemoveShowLandTipsCount(Entity entity)
	{
		if (InRangeShowLandTipsEntity.Contains(entity) && ShowLandTipsCount != 0)
		{
			InRangeShowLandTipsEntity.Remove(entity);
			ShowLandTipsCount--;
			if (ShowLandTipsCount == 0)
			{
				EventSystem.Instance.Emit(EEventName.OnManipulateShowLandTips, p1: false);
			}
		}
	}

	public TArray<FVectorDouble> GetProjectilePath()
	{
		if (ProjectilePath == null)
		{
			ProjectilePath = new TArray<FVectorDouble>();
		}
		return ProjectilePath;
	}

	public void SetProjectilePath(TArray<FVectorDouble> path)
	{
		ProjectilePath = path;
	}

	public TArray<FVectorDouble> GetAfterPortalProjectilePath()
	{
		if (AfterPortalProjectilePath == null)
		{
			AfterPortalProjectilePath = new TArray<FVectorDouble>();
		}
		return AfterPortalProjectilePath;
	}

	public void SetAfterPortalProjectilePath(TArray<FVectorDouble>? path)
	{
		AfterPortalProjectilePath = path;
	}

	public Nullable GetAfterPortalStartPosition()
	{
		return AfterPortalStartPosition;
	}

	public void SetAfterPortalStartPosition(Nullable position)
	{
		AfterPortalStartPosition = position;
	}

	public static ManipulaterModel GetOrCreateInstance()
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
		_Instance = new ManipulaterModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ManipulaterModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
