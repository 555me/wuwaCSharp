using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulablePrecastState(SceneItemManipulatableComponent sceneItem) : SceneItemManipulableBaseState(sceneItem)
{
	private int Direction;

	private string CurrentPrecastSpline = "";

	private Vector? CharacterDir;

	private readonly Vector CharacterVerticalDir = Vector.Create();

	private Vector? StartActorLoc;

	public void SetDirection(int newValue)
	{
		Direction = newValue;
	}

	protected override void OnEnter()
	{
		Timer = 0f;
		CurrentPrecastSpline = ManipulateConfig.Instance.ManipulatePrecastLines[Direction];
		StartActorLoc = Vector.Create((IVector)(object)SceneItem.ActorComp.ActorLocationProxy);
	}

	protected override void OnTick(float delta)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Timer += delta * 1000f;
		Nullable precastLineValue = ManipulateConfig.Instance.GetPrecastLineValue(CurrentPrecastSpline, Timer / ManipulateConfig.Instance.PrecastTime);
		Vector val = Vector.Create();
		Vector val2 = Vector.Create();
		Vector targetLocation = GetTargetLocation();
		CalcCharacterDirs();
		CharacterDir.Multiply((double)precastLineValue.Value.X, val);
		CharacterVerticalDir.Multiply((double)precastLineValue.Value.Z, val2);
		val2.AdditionEqual(val);
		val2.AdditionEqual(targetLocation);
		SceneItem.ActorComp.SetActorLocation(val2.ToUeVector(false));
	}

	private Vector GetTargetLocation()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble actorTransform = Global.BaseCharacter.CharacterActorComponent.ActorTransform;
		Nullable val = (SceneItem.UsingAssistantHoldOffset ? SceneItem.ConfigAssistantHoldOffset : SceneItem.ConfigHoldOffset);
		FVectorDouble value = val.Value;
		Vector val2 = Vector.Create((IVector)(object)actorTransform.TransformPositionNoScale(ref value));
		if (StartActorLoc != null)
		{
			float num = MathUtils.Instance.Clamp(Timer / ManipulateConfig.Instance.PrecastTime, 0f, 1f);
			if (num < 1f)
			{
				Vector val3 = Vector.Create();
				val2.Subtraction(StartActorLoc, val3);
				Vector val4 = Vector.Create();
				val3.Multiply((double)num, val4);
				Vector val5 = Vector.Create((IVector)(object)StartActorLoc);
				val5.AdditionEqual(val4);
				return val5;
			}
		}
		return val2;
	}

	private void CalcCharacterDirs()
	{
		Vector val = Vector.Create();
		CharacterDir = Global.BaseCharacter?.CharacterActorComponent?.ActorForwardProxy;
		Vector val2 = Global.BaseCharacter?.CharacterActorComponent?.ActorUpProxy;
		CharacterDir.CrossProduct(val2, val);
		val.CrossProduct(CharacterDir, CharacterVerticalDir);
		CharacterVerticalDir.Normalize(9.99999993922529E-09);
	}
}
