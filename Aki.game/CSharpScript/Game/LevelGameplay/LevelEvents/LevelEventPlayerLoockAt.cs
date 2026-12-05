using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventPlayerLoockAt : LevelEventBase
{
	[StaticVariableRuleIgnore]
	private static readonly Vector tmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat tmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly Rotator tmpRotator = Rotator.Create();

	public LevelEventPlayerLoockAt(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		PlayerLookAt val = (PlayerLookAt)(object)((inParams is PlayerLookAt) ? inParams : null);
		if (val == null)
		{
			return;
		}
		float? x = val.Pos.X;
		float? y = val.Pos.Y;
		float? z = val.Pos.Z;
		bool? cameraMove = val.CameraMove;
		Vector val2 = Vector.Create((double)x.GetValueOrDefault(), (double)y.GetValueOrDefault(), (double)z.GetValueOrDefault());
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return;
		}
		CharacterActorComponent characterActorComponent = baseCharacter.CharacterActorComponent;
		val2.Subtraction(characterActorComponent.ActorLocationProxy, tmpVector);
		MathUtils.Instance.LookRotationUpFirst(tmpVector, characterActorComponent.ActorUpProxy, (object)tmpQuat);
		if (!tmpQuat.IsNearZero(1E-06f))
		{
			tmpQuat.Rotator(tmpRotator);
			if (val.PlayAnimation != true)
			{
				characterActorComponent.SetActorRotation(tmpRotator.ToUeRotator(), "LevelEventPlayerLoockAt", sweep: false);
			}
			characterActorComponent.SetInputRotator((IRotator)(object)tmpRotator);
			if (cameraMove == true)
			{
				CameraBlueprintFunctionLibrary.SetCameraRotation(tmpRotator.ToUeRotator());
			}
		}
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}
}
