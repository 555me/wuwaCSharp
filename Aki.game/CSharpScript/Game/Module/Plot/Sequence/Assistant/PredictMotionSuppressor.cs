using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class PredictMotionSuppressor
{
	private enum EStage
	{
		None,
		Disable,
		NoCompensate
	}

	private const byte ENABLE_BIT = 1;

	private const int DISABLE_MIN_FRAME = 3;

	private const int DISABLE_MAX_FRAME = 15;

	private const int NO_COMPENSATE_FRAME = 2;

	private const int MAX_TICK = 300;

	private UCharacterMovementComponent? MoveComp;

	private CharacterMoveComponent? EntityMoveComp;

	private AActor? Actor;

	private bool EnableBitCleared;

	private bool NeverCompensateAdded;

	private TimerHandle? Timer;

	private EStage Stage;

	private long StageFrame;

	private int TickCount;

	public void Begin(TsBaseCharacter? character)
	{
		UCharacterMovementComponent val = ((character != null) ? ((ACharacter)character).CharacterMovement : null);
		object obj;
		if (character == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = character.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterMoveComponent>() : null);
			}
		}
		CharacterMoveComponent characterMoveComponent = (CharacterMoveComponent)obj;
		if (val != null && ((UnrealObject)val).IsValid() && characterMoveComponent != null)
		{
			if (MoveComp != null && MoveComp != val)
			{
				Release();
			}
			MoveComp = val;
			EntityMoveComp = characterMoveComponent;
			Actor = (AActor?)(object)character;
			byte kuroPredictMotionMask = val.KuroPredictMotionMask;
			if ((kuroPredictMotionMask & 1) != 0)
			{
				val.KuroPredictMotionMask = (byte)(kuroPredictMotionMask & -2);
				EnableBitCleared = true;
			}
			EnterStage(EStage.Disable);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("Actor", Actor);
			buffer[1] = ("OriginMask", kuroPredictMotionMask);
			buffer[2] = ("Mask", val.KuroPredictMotionMask);
			buffer[3] = ("EnableBitCleared", EnableBitCleared);
			buffer[4] = ("EngineFrame", StageFrame);
			instance.Info((ELogModule)112, (ELogAuthor)75, "[PredictMotion] 混出关闭预判移动", (ReadOnlySpan<(string, object)>)buffer);
			ScheduleTick();
		}
	}

	public void Release()
	{
		if (Timer != null)
		{
			Timer.Remove();
			Timer = null;
		}
		Stage = EStage.None;
		if (MoveComp != null)
		{
			RestoreEnableBit();
			if (NeverCompensateAdded)
			{
				EntityMoveComp?.RemovePredictMotionNeverCompensate();
				NeverCompensateAdded = false;
			}
			if (((UnrealObject)MoveComp).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Actor", Actor);
				buffer[1] = ("Mask", MoveComp.KuroPredictMotionMask);
				buffer[2] = ("EngineFrame", UKismetSystemLibrary.GetFrameCount());
				instance.Info((ELogModule)112, (ELogAuthor)75, "[PredictMotion] 恢复预判补差", (ReadOnlySpan<(string, object)>)buffer);
			}
			MoveComp = null;
			EntityMoveComp = null;
			Actor = null;
		}
	}

	private void RestoreEnableBit()
	{
		if (EnableBitCleared)
		{
			EnableBitCleared = false;
			if (MoveComp != null && ((UnrealObject)MoveComp).IsValid())
			{
				MoveComp.KuroPredictMotionMask |= 1;
			}
		}
	}

	private void EnterStage(EStage stage)
	{
		Stage = stage;
		StageFrame = UKismetSystemLibrary.GetFrameCount();
		TickCount = 0;
	}

	private void ScheduleTick()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		TimerHandle? timer = Timer;
		if (timer != null)
		{
			timer.Remove();
		}
		Timer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			OnTick();
		}), (Stat)null, (string)null);
		if (Timer == null)
		{
			Release();
		}
	}

	private void OnTick()
	{
		Timer = null;
		if (MoveComp == null || !((UnrealObject)MoveComp).IsValid())
		{
			Release();
			return;
		}
		long num = UKismetSystemLibrary.GetFrameCount() - StageFrame;
		TickCount++;
		bool flag = TickCount >= 300;
		switch (Stage)
		{
		case EStage.Disable:
		{
			bool flag2 = Actor == null || !((UnrealObject)Actor).IsValid() || !Actor.bHidden;
			if (flag || num >= 15 || ((num >= 3) & flag2))
			{
				EnterNoCompensateStage();
			}
			ScheduleTick();
			break;
		}
		case EStage.NoCompensate:
			if (flag || num >= 2)
			{
				Release();
			}
			else
			{
				ScheduleTick();
			}
			break;
		default:
			Release();
			break;
		}
	}

	private void EnterNoCompensateStage()
	{
		if (!NeverCompensateAdded && EntityMoveComp != null)
		{
			EntityMoveComp.AddPredictMotionNeverCompensate();
			NeverCompensateAdded = true;
		}
		RestoreEnableBit();
		EnterStage(EStage.NoCompensate);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Actor", Actor);
		buffer[1] = ("Mask", MoveComp.KuroPredictMotionMask);
		buffer[2] = ("EngineFrame", StageFrame);
		instance.Info((ELogModule)112, (ELogAuthor)75, "[PredictMotion] 混出开启预判移动、屏蔽补差", (ReadOnlySpan<(string, object)>)buffer);
	}
}
