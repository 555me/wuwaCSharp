using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Camera;
using CSharpScript.Game.LevelGamePlay.ElementalCasket;
using CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ElementalCasket.ElementalField;

[Controller(0)]
[TickController(0)]
public class ElementalFieldCameraBlockController : ControllerBase
{
	private readonly HashSet<IElementalFieldCameraBlockTarget> _targets = new HashSet<IElementalFieldCameraBlockTarget>();

	private readonly HashSet<IElementalFieldCameraBlockTarget> _appliedTargets = new HashSet<IElementalFieldCameraBlockTarget>();

	private readonly List<IElementalFieldCameraBlockTarget> _pendingTargets = new List<IElementalFieldCameraBlockTarget>();

	private static ElementalFieldCameraBlockController? _Instance;

	public bool IsCameraInField { get; private set; }

	public static ElementalFieldCameraBlockController Instance => _Instance;

	protected override bool OnInit()
	{
		((ControllerBase)this).InitTickOptimize(4, 8);
		((ControllerBase)this).PauseTick();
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
		_targets.Clear();
		_appliedTargets.Clear();
		_pendingTargets.Clear();
		IsCameraInField = false;
		((ControllerBase)this).PauseTick();
	}

	public void RegisterTarget(IElementalFieldCameraBlockTarget target)
	{
		if (_targets.Add(target) && _targets.Count == 1)
		{
			((ControllerBase)this).ResumeTick();
		}
		if (IsCameraInField)
		{
			_appliedTargets.Remove(target);
			_pendingTargets.Add(target);
		}
		else
		{
			_appliedTargets.Add(target);
		}
	}

	public void UnregisterTarget(IElementalFieldCameraBlockTarget target)
	{
		if (_targets.Remove(target))
		{
			_appliedTargets.Remove(target);
			if (_targets.Count == 0)
			{
				ClearAll();
			}
		}
	}

	protected override void OnTick(float delta)
	{
		RefreshCameraState();
		ApplyPending();
	}

	private void RefreshCameraState()
	{
		Vector cameraLocation = GetCameraLocation();
		if (cameraLocation == null)
		{
			return;
		}
		bool flag = IsLocationInFireField(cameraLocation);
		if (flag == IsCameraInField)
		{
			return;
		}
		IsCameraInField = flag;
		_appliedTargets.Clear();
		_pendingTargets.Clear();
		foreach (IElementalFieldCameraBlockTarget target in _targets)
		{
			_pendingTargets.Add(target);
		}
		if (flag)
		{
			ApplyPending(_pendingTargets.Count);
		}
	}

	private static bool IsLocationInFireField(Vector location)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		ISceneItemElementalFieldSphereSnapshot playerFieldSphere = ElementalCasketModel.Instance.PlayerFieldSphere;
		if (playerFieldSphere != null && playerFieldSphere.Enabled)
		{
			FVectorDouble center = playerFieldSphere.Center;
			double num = location.X - center.X;
			double num2 = location.Y - center.Y;
			double num3 = location.Z - center.Z;
			double sphereRadius = playerFieldSphere.SphereRadius;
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
		bool isCameraInField = IsCameraInField;
		while (num > 0 && _pendingTargets.Count > 0)
		{
			List<IElementalFieldCameraBlockTarget> pendingTargets = _pendingTargets;
			IElementalFieldCameraBlockTarget elementalFieldCameraBlockTarget = pendingTargets[pendingTargets.Count - 1];
			_pendingTargets.RemoveAt(_pendingTargets.Count - 1);
			if (_targets.Contains(elementalFieldCameraBlockTarget) && !_appliedTargets.Contains(elementalFieldCameraBlockTarget))
			{
				num--;
				if (elementalFieldCameraBlockTarget.ApplyCameraBlock(isCameraInField))
				{
					_appliedTargets.Add(elementalFieldCameraBlockTarget);
				}
			}
		}
	}

	private static Vector? GetCameraLocation()
	{
		CameraModelInstance mainModel = CameraModel.Instance.MainModel;
		AActor? currentCameraActor = mainModel.CurrentCameraActor;
		if (currentCameraActor != null && ((UnrealObject)currentCameraActor).IsValid())
		{
			return mainModel.CameraLocation;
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
