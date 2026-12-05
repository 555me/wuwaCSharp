using System.Collections.Generic;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoTemplatePart : IPhotoSnapshotPart
{
	public int TemplateId;

	public string TemplateDaPath = "";

	public PhotoCameraLensState? DefaultLens;

	public readonly Dictionary<EPhotoSetupValueType, float> DefaultDofMap = new Dictionary<EPhotoSetupValueType, float>();

	public bool HasDefaultState => DefaultLens != null;

	public void CaptureDefaultState()
	{
		PhotoCameraLogicComponent photoCameraComponent = PhotographController.Instance.GetPhotoCameraComponent<PhotoCameraLogicComponent>(EPhotoCameraComponent.Logic);
		if (photoCameraComponent != null)
		{
			DefaultLens = photoCameraComponent.GetLensState();
			PhotographController.Instance.CaptureDepthOfField(DefaultDofMap);
		}
	}

	public void ClearDefaultState()
	{
		DefaultLens = null;
		DefaultDofMap.Clear();
	}

	public void Capture()
	{
	}

	public void Apply()
	{
	}
}
