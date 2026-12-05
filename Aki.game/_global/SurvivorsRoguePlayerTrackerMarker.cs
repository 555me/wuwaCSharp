using System;
using CSharpScript.Game;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsRoguePlayerTrackerMarker : UiPanelBase
{
	private static readonly FName MARKER_TRACE_SOCKET = new FName("Root");

	protected LevelSequencePlayer SequencePlayer;

	protected FVector2D ScreenPositionRef;

	protected readonly Vector2D ScreenPosition = Vector2D.Create();

	protected readonly Vector2D LastScreenPosition = Vector2D.Create();

	protected Vector2D PointTransport = new Vector2D(1.0, -1.0);

	protected Vector? Offset;

	protected CharacterActorComponent? CharacterActorComponent;

	protected bool TickEnabled;

	private Nullable TrackingPosition
	{
		get
		{
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			CharacterActorComponent? characterActorComponent = CharacterActorComponent;
			if (characterActorComponent != null)
			{
				TsBaseCharacter actor = characterActorComponent.Actor;
				if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
				{
					goto IL_00bb;
				}
			}
			CharacterActorComponent = ((getCurrentEntity != null) ? ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>() : null);
			Offset = ((CharacterActorComponent != null) ? Vector.Create(0.0, 0.0, (double)(CharacterActorComponent.HalfHeight * 2f + 60f)) : Vector.Create(0.0, 0.0, 0.0));
			goto IL_00bb;
			IL_00bb:
			CharacterActorComponent? characterActorComponent2 = CharacterActorComponent;
			if (characterActorComponent2 != null)
			{
				TsBaseCharacter actor2 = characterActorComponent2.Actor;
				if (((actor2 != null) ? new bool?(((UnrealObject)actor2).IsValid()) : ((bool?)null)) == true)
				{
					Vector val = Vector.Create();
					Vector val2 = Vector.Create();
					TsBaseCharacter actor3 = CharacterActorComponent.Actor;
					FVectorDouble val3;
					if (actor3 != null)
					{
						bool flag = false;
						TArray<FName> allSocketNames = ((USceneComponent)((ACharacter)actor3).Mesh).GetAllSocketNames();
						int num = allSocketNames.Num();
						for (int i = 0; i < num; i++)
						{
							if (allSocketNames.Get(i) == MARKER_TRACE_SOCKET)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							val3 = ((USceneComponent)((ACharacter)CharacterActorComponent.Actor).Mesh).D_GetSocketLocation(MARKER_TRACE_SOCKET);
							val2.FromUeVector(ref val3);
							val2.Addition(Offset, val);
						}
						else
						{
							val3 = ((USceneComponent)((ACharacter)CharacterActorComponent.Actor).Mesh).D_K2_GetComponentLocation();
							val2.FromUeVector(ref val3);
						}
					}
					else
					{
						FVector val4 = ((AActor)CharacterActorComponent.Actor).K2_GetActorLocation();
						val2.FromUeVector(ref val4);
					}
					val3 = val.ToUeVector(false);
					return FVectorDouble.op_Implicit(ref val3);
				}
			}
			return null;
		}
	}

	public SurvivorsRoguePlayerTrackerMarker()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeShow()
	{
		TickEnabled = true;
	}

	protected override void OnBeforeHide()
	{
		TickEnabled = false;
	}

	public void ShowTips()
	{
		Show();
		if (SequencePlayer.IsPlayingSequence("Close"))
		{
			SequencePlayer.StopSequenceByKey("Close");
		}
		SequencePlayer.PlayOrReplaySequenceByName("Start");
	}

	public void HideTips()
	{
		if (IsShowOrShowing)
		{
			if (SequencePlayer.IsPlayingSequence("Start"))
			{
				SequencePlayer.StopSequenceByKey("Start");
			}
			else if (SequencePlayer.IsPlayingSequence("Close"))
			{
				return;
			}
			SequencePlayer.PlayOrReplaySequenceByName("Close");
		}
	}

	public void OnTick(float delta)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (!TickEnabled || Global.CharacterController == null)
		{
			return;
		}
		Nullable trackingPosition = TrackingPosition;
		if (trackingPosition.HasValue)
		{
			TsCharacterController? characterController = Global.CharacterController;
			FVector value = trackingPosition.Value;
			FVectorDouble val = FVectorDouble.op_Implicit(ref value);
			UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false);
			ScreenPosition.Set((double)ScreenPositionRef.X, (double)ScreenPositionRef.Y);
			if (!LastScreenPosition.Equals(ScreenPosition, 1.0))
			{
				LastScreenPosition.DeepCopy(ScreenPosition);
				BattleUiModel instance = BattleUiModel.Instance;
				ScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset).MultiplyEqual(PointTransport);
				RootItem.SetAnchorOffset(ScreenPosition.ToUeVector2D(false));
			}
		}
	}

	static SurvivorsRoguePlayerTrackerMarker()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
