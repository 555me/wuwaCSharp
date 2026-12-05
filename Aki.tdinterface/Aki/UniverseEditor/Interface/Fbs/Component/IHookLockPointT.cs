using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookLockPointT
{
	public bool Disabled { get; set; }

	public ISphereTriggerShapeT Range { get; set; }

	public float NonInteractiveInnerRadius { get; set; }

	public List<TMatchRoleOptionUnion> MatchRoleOption { get; set; }

	public bool IgnorePlayCollision { get; set; }

	public bool UseRangeComponent { get; set; }

	public ICameraGazeT CameraGaze { get; set; }

	public IGazeNextPointAfterInteractT GazeNextPointAfterInteract { get; set; }

	public bool InheritSpeed { get; set; }

	public string NormalEffect { get; set; }

	public bool IsClimb { get; set; }

	public int PlayerStateRestritionId { get; set; }

	public IConditionGroupT HookEnableCondition { get; set; }

	public float HookLockCd { get; set; }

	public bool IsDestroyedSelf { get; set; }

	public bool IsHideSelf { get; set; }

	public THookLockScreenDetectTypeUnion ScreenDetectType { get; set; }

	public THookInteractConfigUnion HookInteractConfig { get; set; }

	public IMechHookInteractConfigT MechHookInteractConfig { get; set; }

	public IMotorHookConfigT MotorHookConfig { get; set; }

	public IHookGravityConfigT GravityConfig { get; set; }

	public bool DisableAtCreateStage { get; set; }

	public IHookPerformanceConfigT HookPerformanceConfig { get; set; }

	public ushort NullMask { get; set; }

	public IHookLockPointT()
	{
		Disabled = false;
		Range = null;
		NonInteractiveInnerRadius = 0f;
		MatchRoleOption = null;
		IgnorePlayCollision = false;
		UseRangeComponent = false;
		CameraGaze = null;
		GazeNextPointAfterInteract = null;
		InheritSpeed = false;
		NormalEffect = null;
		IsClimb = false;
		PlayerStateRestritionId = 0;
		HookEnableCondition = null;
		HookLockCd = 0f;
		IsDestroyedSelf = false;
		IsHideSelf = false;
		ScreenDetectType = null;
		HookInteractConfig = null;
		MechHookInteractConfig = null;
		MotorHookConfig = null;
		GravityConfig = null;
		DisableAtCreateStage = false;
		HookPerformanceConfig = null;
		NullMask = 0;
	}
}
