using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventResetPlayerCameraFocus : LevelEventBase, IStaticVariableResetter
{
	private static Rotator? _desRotator;

	static LevelEventResetPlayerCameraFocus()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public LevelEventResetPlayerCameraFocus(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "进入恢复相机调整", default(ReadOnlySpan<(string, object)>));
		ResetPlayerCameraFocus val = (ResetPlayerCameraFocus)(object)((inParams is ResetPlayerCameraFocus) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			FinishExecute(value: false);
			return;
		}
		float fadeInTime = val.FadeInTime;
		bool canBreakByInput = val.CannotInterrupt != true;
		float valueOrDefault = val.Duration.GetValueOrDefault();
		EResetPlayerFocusType type = val.ResetType.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				IResetPlayerFocusType resetType = val.ResetType;
				IResetPlayerFocusToFixedDirection val2 = (IResetPlayerFocusToFixedDirection)(object)((resetType is IResetPlayerFocusToFixedDirection) ? resetType : null);
				_desRotator.Set(val2.Direction.Y.GetValueOrDefault(), val2.Direction.Z.GetValueOrDefault(), val2.Direction.X.GetValueOrDefault());
				CameraController.Instance.MainModel.FightCamera.LogicComponent.PlayCameraEulerRotatorWithCurve(_desRotator, fadeInTime, null, canBreakByInput, valueOrDefault);
			}
		}
		else
		{
			CameraUtility.ResetFocus(fadeInTime, null, canBreakByInput, valueOrDefault);
		}
		if (Global.BaseCharacter != null)
		{
			EntityHandle? entityById = CreatureModel.Instance.GetEntityById(Global.BaseCharacter.EntityId);
			if (entityById != null)
			{
				WorldEntity? entity = entityById.Entity;
				if (entity != null)
				{
					((Entity)entity).GetComponent<CharacterInputComponent>()?.InterruptAutoMoving("进入相机调整ResetPlayerCameraFocus");
				}
			}
		}
		Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "结束恢复相机调整", default(ReadOnlySpan<(string, object)>));
	}

	public static void CreateStaticDefaultValue()
	{
		_desRotator = Rotator.Create();
	}

	public static void ResetStaticDefaultValue()
	{
		_desRotator = null;
	}
}
