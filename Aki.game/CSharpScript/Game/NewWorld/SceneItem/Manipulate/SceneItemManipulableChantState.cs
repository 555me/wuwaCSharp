using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableChantState : SceneItemManipulableBaseState
{
	private readonly Nullable CameraShake;

	private readonly Nullable SubCameraTag;

	public SceneItemManipulableChantState(SceneItemManipulatableComponent sceneItem, TSubclassOf<UCameraShakeBase> cameraShake, FGameplayTag subCameraTag)
		: base(sceneItem)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CameraShake = cameraShake;
		SubCameraTag = subCameraTag;
	}

	protected override void OnEnter()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		StartCameraShake(CameraShake);
		EventSystem.Instance.Emit<FGameplayTag>(EEventName.AddSubCameraTag, SubCameraTag.Value);
		SceneItem.NeedRemoveControllerId = true;
	}

	protected override void OnExit()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		StopCameraShake();
		EventSystem.Instance.Emit<FGameplayTag>(EEventName.RemoveSubCameraTag, SubCameraTag.Value);
	}
}
