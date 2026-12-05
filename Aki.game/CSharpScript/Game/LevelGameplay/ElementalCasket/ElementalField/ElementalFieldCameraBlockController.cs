using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

[Controller(0)]
[TickController(0)]
public class ElementalFieldCameraBlockController : ControllerBase
{
	private readonly HashSet<IElementalFieldCameraBlockTarget> Targets = new HashSet<IElementalFieldCameraBlockTarget>();

	private bool CameraInField;

	private readonly HashSet<IElementalFieldCameraBlockTarget> AppliedTargets = new HashSet<IElementalFieldCameraBlockTarget>();

	private readonly List<IElementalFieldCameraBlockTarget> PendingTargets = new List<IElementalFieldCameraBlockTarget>();

	private static ElementalFieldCameraBlockController? _Instance;

	public bool IsCameraInField => CameraInField;

	public static ElementalFieldCameraBlockController Instance => _Instance;

	protected override bool OnInit()
	{
		((ControllerBase)this).InitTickOptimize(4, 8);
		return true;
	}

	protected override bool OnClear()
	{
		ClearAll();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearAll();
		return true;
	}

	private void ClearAll()
	{
		Targets.Clear();
		AppliedTargets.Clear();
		PendingTargets.Clear();
		CameraInField = false;
	}

	public void RegisterTarget(IElementalFieldCameraBlockTarget target)
	{
		Targets.Add(target);
		if (CameraInField)
		{
			AppliedTargets.Remove(target);
			PendingTargets.Add(target);
		}
		else
		{
			AppliedTargets.Add(target);
		}
	}

	public void UnregisterTarget(IElementalFieldCameraBlockTarget target)
	{
		if (Targets.Remove(target))
		{
			AppliedTargets.Remove(target);
		}
	}

	protected override void OnTick(float delta)
	{
		RefreshCameraState();
		if (Targets.Count == 0)
		{
			if (PendingTargets.Count > 0)
			{
				PendingTargets.Clear();
			}
		}
		else
		{
			ApplyPending();
		}
	}

	private void RefreshCameraState()
	{
		Vector cameraLocation = GetCameraLocation();
		if (cameraLocation == null)
		{
			return;
		}
		bool flag = IsLocationInFireField(cameraLocation);
		if (flag == CameraInField)
		{
			return;
		}
		CameraInField = flag;
		AppliedTargets.Clear();
		PendingTargets.Clear();
		foreach (IElementalFieldCameraBlockTarget target in Targets)
		{
			PendingTargets.Add(target);
		}
		if (flag)
		{
			ApplyPending(PendingTargets.Count);
		}
	}

	private bool IsLocationInFireField(Vector location)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		ISceneItemElementalFieldSphereSnapshot sceneItemElementalFieldSphereSnapshot = ElementalCasketModel.Instance?.PlayerFieldSphere;
		if (sceneItemElementalFieldSphereSnapshot != null && sceneItemElementalFieldSphereSnapshot.Enabled)
		{
			FVectorDouble center = sceneItemElementalFieldSphereSnapshot.Center;
			double num = location.X - center.X;
			double num2 = location.Y - center.Y;
			double num3 = location.Z - center.Z;
			double sphereRadius = sceneItemElementalFieldSphereSnapshot.SphereRadius;
			if (num * num + num2 * num2 + num3 * num3 <= sphereRadius * sphereRadius)
			{
				return true;
			}
		}
		return ElementalFieldVolumeController.Instance.IsLocationInAnyField(location, ElementalCasketDefine.elementalFieldCameraBlockElementalType);
	}

	private void ApplyPending(int batch = 4)
	{
		int num = batch;
		bool cameraInField = CameraInField;
		while (num > 0 && PendingTargets.Count > 0)
		{
			List<IElementalFieldCameraBlockTarget> pendingTargets = PendingTargets;
			IElementalFieldCameraBlockTarget elementalFieldCameraBlockTarget = pendingTargets[pendingTargets.Count - 1];
			PendingTargets.RemoveAt(PendingTargets.Count - 1);
			if (Targets.Contains(elementalFieldCameraBlockTarget) && !AppliedTargets.Contains(elementalFieldCameraBlockTarget))
			{
				num--;
				if (elementalFieldCameraBlockTarget.ApplyCameraBlock(cameraInField))
				{
					AppliedTargets.Add(elementalFieldCameraBlockTarget);
				}
			}
		}
	}

	private Vector? GetCameraLocation()
	{
		CameraModelInstance cameraModelInstance = CameraModel.Instance?.MainModel;
		if (cameraModelInstance != null)
		{
			AActor? currentCameraActor = cameraModelInstance.CurrentCameraActor;
			if (((currentCameraActor != null) ? new bool?(((UnrealObject)currentCameraActor).IsValid()) : ((bool?)null)) == true)
			{
				return cameraModelInstance.CameraLocation;
			}
		}
		return null;
	}

	public static ElementalFieldCameraBlockController GetOrCreateInstance()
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
		_Instance = new ElementalFieldCameraBlockController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ElementalFieldCameraBlockController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
