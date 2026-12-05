using CSharpScript.Game.Camera;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Interaction;

public static class LongPressInteractRestrictCoreFix
{
	public class CoreFixLongPressRestriction : ILongPressInteractRestriction
	{
		private bool IsPressing;

		public void Enter(EInputAction? triggerAction)
		{
		}

		public void Press(EInputAction? triggerAction)
		{
			if (!IsPressing)
			{
				IsPressing = true;
				SetCameraInputEnabled(enabled: false);
				SetCombineButtonActionEnabled(enabled: false);
			}
		}

		public void Release(EInputAction? triggerAction)
		{
			if (IsPressing)
			{
				IsPressing = false;
				SetCameraInputEnabled(enabled: true);
				SetCombineButtonActionEnabled(enabled: true);
			}
		}

		public void Exit(EInputAction? triggerAction)
		{
			Release(triggerAction);
		}

		private void SetCameraInputEnabled(bool enabled)
		{
			(CameraController.Instance.MainModel.FightCamera?.LogicComponent)?.SetInputEnable(this, enabled);
		}

		private static void SetCombineButtonActionEnabled(bool enabled)
		{
			if (!enabled)
			{
				InputDistributeModel instance = InputDistributeModel.Instance;
				if (instance != null && instance.IsActionInPress("组合主键"))
				{
					InputDistributeController.Instance.InputAction("组合主键", bPress: false);
				}
			}
			Global.CharacterController?.SetActionEnable("组合主键", enabled);
		}
	}
}
