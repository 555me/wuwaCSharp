using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionRestorePlayerCameraAdjustment : GuaranteeActionBase, IGuaranteeActionComparer
{
	public bool IsSameAction(ActionParams? left, ActionParams? right)
	{
		RestorePlayerCameraAdjustment val = (RestorePlayerCameraAdjustment)(object)((left is RestorePlayerCameraAdjustment) ? left : null);
		if (val != null)
		{
			RestorePlayerCameraAdjustment val2 = (RestorePlayerCameraAdjustment)(object)((right is RestorePlayerCameraAdjustment) ? right : null);
			if (val2 != null)
			{
				string text = (StringUtils.IsNothing(val.SubScreenKey ?? string.Empty) ? "MainCamera" : val.SubScreenKey);
				string text2 = (StringUtils.IsNothing(val2.SubScreenKey ?? string.Empty) ? "MainCamera" : val2.SubScreenKey);
				return text == text2;
			}
		}
		return false;
	}

	protected override void OnExecute(ActionParams? inParams = null)
	{
		RestorePlayerCameraAdjustment val = (RestorePlayerCameraAdjustment)(object)((inParams is RestorePlayerCameraAdjustment) ? inParams : null);
		if (val == null)
		{
			return;
		}
		string text = val.SubScreenKey ?? "MainCamera";
		string text2 = (StringUtils.IsNothing(text) ? "MainCamera" : text);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("subScreenKey", text);
		buffer[1] = ("targetCamera", text2);
		instance.Info((ELogModule)122, (ELogAuthor)58, "保底相机调整", (ReadOnlySpan<(string, object)>)buffer);
		CameraModelInstance separateCameraModel = CameraModel.Instance.GetSeparateCameraModel(text2);
		if (separateCameraModel == null)
		{
			Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "进入保底相机调整失败,因为model不存在", new ReadOnlySpan<(string, object)>(("targetCamera", (object)text2)));
			return;
		}
		separateCameraModel.FightCamera.LogicComponent.RestoreCameraFromAdjust();
		PanoramicModel instance2 = PanoramicModel.Instance;
		if (instance2 != null && instance2.IsPanoramic)
		{
			PanoramicController.Instance.EnterPanoramic(value: false, null);
		}
	}

	protected override void OnUnregister(ActionParams? @params = null, GeneralContext? instigatorContext = null)
	{
		GeneralLogicTreeModel.Instance.AddGuaranteeActionsWhenLogicTreeRemove(EGuaranteeAction.RestorePlayerCameraAdjustment, @params, instigatorContext);
	}
}
