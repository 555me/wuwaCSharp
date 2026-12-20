using System;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.ComboTimeline.Entry;

public class ComboTimelineReplayInputBlocker
{
	private class LayerBinding
	{
		public readonly InputLayer Layer;

		public readonly int UnitId;

		public LayerBinding(InputLayer layer, int unitId)
		{
			Layer = layer;
			UnitId = unitId;
		}
	}

	private const string VIEW_SHORTCUT_LOCK_REASON = "ComboTimelineReplay.ViewShortcut";

	private LayerBinding? Binding;

	private bool IsEnabled;

	private bool ViewShortcutsLocked;

	public void LockViewShortcuts()
	{
		if (!ViewShortcutsLocked)
		{
			ViewShortcutsLocked = true;
			InputManager.Instance.RegisterLockShortcutKeyReason("ComboTimelineReplay.ViewShortcut");
		}
	}

	public void Enable(int unitId)
	{
		if (!IsEnabled)
		{
			IsEnabled = true;
			BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.ComboTimelineReplay, EBattleUiChild.Chat, bVisible: false);
			BattleUiControl.Instance.SetFormationActionInputEnabled(enabled: false);
			AttachLayer(unitId);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			InputController.Instance.SetMoveControlEnabled(bFront: false, bBack: false, bLeft: false, bRight: false);
			CameraController.Instance.SetInputEnable(this, bVisible: false);
		}
	}

	public void Disable()
	{
		if (ViewShortcutsLocked)
		{
			ViewShortcutsLocked = false;
			InputManager.Instance.RemoveLockShortcutKeyReason("ComboTimelineReplay.ViewShortcut");
		}
		if (IsEnabled)
		{
			IsEnabled = false;
			BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.ComboTimelineReplay, EBattleUiChild.Chat, bVisible: true);
			BattleUiControl.Instance.SetFormationActionInputEnabled(enabled: true);
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			DetachLayer();
			InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: true, bLeft: true, bRight: true);
			CameraController.Instance.SetInputEnable(this, bVisible: true);
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (IsEnabled)
		{
			int valueOrDefault = (((ObjectBase)(newEntity?.Entity?)).Id).GetValueOrDefault();
			if (valueOrDefault == 0)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("原实体Id", Binding?.UnitId ?? 0);
				instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 换人后未取到新主控实体,输入吞噬层仍留在原实体", new ReadOnlySpan<(string, object)>(in reference));
			}
			else if (valueOrDefault != Binding?.UnitId)
			{
				_ = Binding?.UnitId;
				DetachLayer();
				AttachLayer(valueOrDefault);
			}
		}
	}

	private void AttachLayer(int unitId)
	{
		if (unitId != 0)
		{
			InputLayer inputLayer = InputController.Instance.CreateInputLayer(EInputLayer.Swallow);
			if (inputLayer != null)
			{
				InputController.Instance.AddInputLayer(unitId, inputLayer);
				Binding = new LayerBinding(inputLayer, unitId);
			}
		}
	}

	private void DetachLayer()
	{
		LayerBinding binding = Binding;
		if (binding != null)
		{
			Binding = null;
			InputController.Instance.RemoveInputLayer(binding.Layer);
			binding.Layer.Clear();
		}
	}
}
