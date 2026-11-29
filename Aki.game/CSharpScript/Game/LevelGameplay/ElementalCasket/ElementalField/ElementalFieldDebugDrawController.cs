using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

[Controller(0)]
[TickController(0)]
public class ElementalFieldDebugDrawController : ControllerBase
{
	private readonly Dictionary<int, Dictionary<UObject, IElementalDebugDrawShapeInfo>> ShapeInfos = new Dictionary<int, Dictionary<UObject, IElementalDebugDrawShapeInfo>>();

	private static ElementalFieldDebugDrawController? _Instance;

	public bool Enabled
	{
		get
		{
			if (GlobalData.IsPlayInEditor)
			{
				return (SundryModel.Instance?.GetModuleDebugLevel("ElementalCasket") ?? 0) >= 4;
			}
			return false;
		}
	}

	public static ElementalFieldDebugDrawController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<string, int>(EEventName.OnChangeModuleDebugLevel, OnChangeModuleDebugLevel);
		return true;
	}

	protected override bool OnClear()
	{
		ClearShapes();
		EventSystem.Instance.Remove<string, int>(EEventName.OnChangeModuleDebugLevel, OnChangeModuleDebugLevel);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (!GlobalData.IsPlayInEditor)
		{
			return;
		}
		if ((SundryModel.Instance?.GetModuleDebugLevel("ElementalFieldVolume") ?? 0) >= 4)
		{
			foreach (IActiveVolumeEntry activeVolume in ElementalFieldVolumeController.Instance.ActiveVolumes)
			{
				activeVolume.Volume.DebugDraw();
			}
		}
		if (ShapeInfos.Count == 0 || !Enabled)
		{
			return;
		}
		foreach (var (ownerId, dictionary2) in ShapeInfos)
		{
			foreach (IElementalDebugDrawShapeInfo value in dictionary2.Values)
			{
				DrawShapeInfo(ownerId, value);
			}
		}
	}

	public void RegisterShape(int ownerId, IElementalDebugDrawShapeInfo shapeInfo)
	{
		if (GlobalData.IsPlayInEditor)
		{
			PrintScreen($"[ElementalField] Register Entity={ownerId}", shapeInfo.Role);
			if (!ShapeInfos.TryGetValue(ownerId, out Dictionary<UObject, IElementalDebugDrawShapeInfo> value))
			{
				value = new Dictionary<UObject, IElementalDebugDrawShapeInfo>();
				ShapeInfos[ownerId] = value;
			}
			value[shapeInfo.Shape] = shapeInfo;
			ApplyShape(shapeInfo, Enabled);
		}
	}

	public void UnregisterShape(int ownerId, UObject? shape = null)
	{
		if (!GlobalData.IsPlayInEditor || !ShapeInfos.TryGetValue(ownerId, out Dictionary<UObject, IElementalDebugDrawShapeInfo> value))
		{
			return;
		}
		if (shape != null)
		{
			if (value.TryGetValue(shape, out var value2))
			{
				PrintScreen($"[ElementalField] Unregister Entity={ownerId}", value2.Role);
				value.Remove(shape);
				if (value.Count == 0)
				{
					ShapeInfos.Remove(ownerId);
				}
				DisableShapeDebugDraw(value2);
			}
			return;
		}
		foreach (IElementalDebugDrawShapeInfo value3 in value.Values)
		{
			PrintScreen($"[ElementalField] Unregister Entity={ownerId}", value3.Role);
			DisableShapeDebugDraw(value3);
		}
		ShapeInfos.Remove(ownerId);
	}

	public void ClearShapes()
	{
		if (!GlobalData.IsPlayInEditor)
		{
			return;
		}
		foreach (Dictionary<UObject, IElementalDebugDrawShapeInfo> value in ShapeInfos.Values)
		{
			foreach (IElementalDebugDrawShapeInfo value2 in value.Values)
			{
				DisableShapeDebugDraw(value2);
			}
		}
		ShapeInfos.Clear();
	}

	private void PrintScreen(string message, EElementalFieldDebugShapeRole role)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (Enabled)
		{
			FLinearColor value = ((role == EElementalFieldDebugShapeRole.Detector) ? ElementalCasketDefine.elementalFieldDetectorDebugTextColor : ElementalCasketDefine.elementalFieldDetectableDebugTextColor);
			UKismetSystemLibrary.PrintString((UObject)(object)GlobalData.World, message, true, true, (Nullable)value, 5f);
		}
	}

	private void DrawShapeInfo(int ownerId, IElementalDebugDrawShapeInfo shapeInfo)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (((UnrealObject)shapeInfo.Shape).IsValid() && ((UnrealUObject)shapeInfo.Shape).IsA(UKuroFastCollisionShapeComponent.StaticClass()))
		{
			UObject shape = shapeInfo.Shape;
			UKuroFastCollisionShapeComponent shape2 = (UKuroFastCollisionShapeComponent)(object)((shape is UKuroFastCollisionShapeComponent) ? shape : null);
			FVectorDouble val = ElementalCasketHelper.ComputeShapeCenterLocation(shape2);
			string text = ((shapeInfo.Role == EElementalFieldDebugShapeRole.Detector) ? "Detector" : "Detectable");
			FLinearColor value = ((shapeInfo.Role == EElementalFieldDebugShapeRole.Detector) ? ElementalCasketDefine.elementalFieldDetectorDebugTextColor : ElementalCasketDefine.elementalFieldDetectableDebugTextColor);
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, val, "[" + text + "] " + DescribeShape(ownerId, shape2), (AActor)null, (Nullable)value, 0f);
		}
	}

	private string DescribeShape(int ownerId, UKuroFastCollisionShapeComponent shape)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		ECollisionShapeKind kind = shape.Kind;
		switch ((int)kind)
		{
		case 0:
			return $"[Sphere] Entity={ownerId}\n Radius={shape.Radius.ToString($"F{1}")}";
		case 1:
		{
			FVector halfExtent = shape.HalfExtent;
			string value5 = halfExtent.X.ToString($"F{1}");
			string value6 = halfExtent.Y.ToString($"F{1}");
			string value7 = halfExtent.Z.ToString($"F{1}");
			return $"[Box] Entity={ownerId}\n HalfExtent=({value5}, {value6}, {value7})";
		}
		case 2:
		{
			string value3 = shape.Radius.ToString($"F{1}");
			string value4 = shape.HalfLength.ToString($"F{1}");
			return $"[Capsule] Entity={ownerId}\n Radius={value3} HalfLength={value4}";
		}
		case 3:
		{
			string value = (shape.ConeHalfAngle * 57.29578f).ToString($"F{1}");
			string value2 = shape.ConeHeight.ToString($"F{1}");
			return $"[Cone] Entity={ownerId}\n HalfAngleDeg={value} Height={value2}";
		}
		default:
			return $"UnknownKind={shape.Kind}";
		}
	}

	private void DisableShapeDebugDraw(IElementalDebugDrawShapeInfo shapeInfo)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (((UnrealObject)shapeInfo.Shape).IsValid())
		{
			((UnrealUObject)shapeInfo.Shape).IsA(UKuroFastCollisionShapeComponent.StaticClass());
		}
	}

	private void ApplyShape(IElementalDebugDrawShapeInfo shapeInfo, bool enabled)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (((UnrealObject)shapeInfo.Shape).IsValid() && ((UnrealUObject)shapeInfo.Shape).IsA(UKuroFastCollisionShapeComponent.StaticClass()))
		{
			_ = shapeInfo.Shape;
		}
	}

	private void OnChangeModuleDebugLevel(string key, int level)
	{
		if (key != "ElementalCasket")
		{
			return;
		}
		bool enabled = level >= 4;
		foreach (Dictionary<UObject, IElementalDebugDrawShapeInfo> value in ShapeInfos.Values)
		{
			foreach (IElementalDebugDrawShapeInfo value2 in value.Values)
			{
				ApplyShape(value2, enabled);
			}
		}
	}

	public bool IsSnapshotDebugDrawEnabled<T>(ISceneItemElementalFieldSnapshot<T> snapshot)
	{
		if ((SundryModel.Instance?.GetModuleDebugLevel("ElementalCasket") ?? 0) >= 4)
		{
			return snapshot.Enabled;
		}
		return false;
	}

	public void DebugDrawConeSnapshot(ISceneItemElementalFieldConeSnapshot snapshot)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (IsSnapshotDebugDrawEnabled(snapshot))
		{
			UKismetSystemLibrary.D_DrawDebugCone((UObject)(object)GlobalData.World, snapshot.Center, new FVectorDouble((double)snapshot.ConeAxis.X, (double)snapshot.ConeAxis.Y, (double)snapshot.ConeAxis.Z), (float)snapshot.ConeHeight, (float)snapshot.ConeHalfAngle, (float)snapshot.ConeHalfAngle, 16, ElementalCasketDefine.snapshotDebugDrawColor, 0.2f, 1f);
		}
	}

	public void DebugDrawSphereSnapshot(ISceneItemElementalFieldSphereSnapshot snapshot)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (IsSnapshotDebugDrawEnabled(snapshot))
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, snapshot.Center, (float)snapshot.SphereRadius, 16, (Nullable)ElementalCasketDefine.snapshotDebugDrawColor, 0.2f, 1f);
		}
	}

	public void DebugDrawBoxSnapshot(ISceneItemElementalFieldBoxSnapshot snapshot)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (IsSnapshotDebugDrawEnabled(snapshot))
		{
			UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.World, snapshot.Center, snapshot.BoxSize, ElementalCasketDefine.snapshotDebugDrawColor, snapshot.BoxRotation ?? new FRotator(), 0.2f, 1f);
		}
	}

	public static ElementalFieldDebugDrawController GetOrCreateInstance()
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
		_Instance = new ElementalFieldDebugDrawController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ElementalFieldDebugDrawController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
