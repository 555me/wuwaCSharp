using Aki.Game.LevelGamePlay.SceneInteract.View;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractEntityPart.View;

public sealed class EntityPartSceneInteractPointView : SceneInteractPointViewBase
{
	private enum EChildType
	{
		Normal,
		Active
	}

	private UUIItem? NormalItem;

	private UUIItem? ActiveItem;

	private bool IsActive;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos.Add((0, typeof(UUIItem)));
		ComponentRegisterInfos.Add((1, typeof(UUIItem)));
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		NormalItem = GetItem(0);
		ActiveItem = GetItem(1);
		RefreshPosition();
		RefreshState();
		return UniTask.CompletedTask;
	}

	public void SetActiveState(bool active)
	{
		if (IsActive != active)
		{
			IsActive = active;
			RefreshState();
		}
	}

	public override void RefreshKeyAction(string? actionName)
	{
	}

	private void RefreshState()
	{
		UUIItem? normalItem = NormalItem;
		if (normalItem != null)
		{
			normalItem.SetUIActive(!IsActive);
		}
		UUIItem? activeItem = ActiveItem;
		if (activeItem != null)
		{
			activeItem.SetUIActive(IsActive);
		}
	}
}
