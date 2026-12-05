using System;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock.States;

public class RbJumpState : RbBaseMoveState
{
	public RbJumpMovement? Info;

	private ALevelSequenceActor? DirectorActor;

	public RbJumpState(RbBlockComponent owner)
		: base(owner)
	{
	}

	public override void Enter(OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement> info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if (!RollBlockDefind.isRbBlockJumpState(info))
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "RbJumpState Enter without JumpState info", default(ReadOnlySpan<(string, object)>));
			return;
		}
		StateName = ERollBlockMoveState.Jump;
		Info = info.AsT2;
		if (DirectorActor == null)
		{
			GenerateStaticDirector();
		}
		if (DirectorActor == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "RbJumpState Enter DirectorActor create failed", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (((UMovieSceneSequencePlayer)DirectorActor.SequencePlayer).IsPlaying())
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "RbJumpState Enter but DirectorActor is playing", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UObject defaultInstanceData = DirectorActor.DefaultInstanceData;
		UObject obj = ((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
		FTransformDouble transform = Owner.Transform;
		Vector? val = Owner.PbDirToVector(Info.Direction);
		Rotator val2 = Rotator.Create();
		val.Rotation((IRotator)(object)val2);
		FRotator val3 = val2.ToUeRotator();
		FQuat val4 = new FQuat(ref val3);
		transform.SetRotation(ref val4);
		((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(transform);
		((UDefaultLevelSequenceInstanceData)obj).ApplyWorldOrigin = true;
		ResourceSystem.Instance.LoadAsync<ULevelSequence>("/Game/Aki/Data/Gameplay/RollBlock/Sequence/RollBlockJump.RollBlockJump", (Action<ULevelSequence, string>)((ULevelSequence? seq, string _) =>
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			AActor actor = Owner.GetActor();
			if (actor == null)
			{
				Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "RbJumpState Enter without Owner Actor", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				((AActor)DirectorActor).SetActorTickEnabled(true);
				DirectorActor.SetSequence(seq);
				((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)DirectorActor.SequencePlayer).OnFinished).Clear();
				DirectorActor.AddBindingByTag(RollBlockDefind.RB_SEQ_BINDING_TAG, actor, false, false);
				if (DirectorActor.SequencePlayer == null || !((UnrealObject)DirectorActor.SequencePlayer).IsValid())
				{
					Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "RbJumpState Enter without SequencePlayer", default(ReadOnlySpan<(string, object)>));
					OnSeqEnd();
				}
				else
				{
					((UMovieSceneSequencePlayer)DirectorActor.SequencePlayer).SetPlayRate(1f);
					((UMovieSceneSequencePlayer)DirectorActor.SequencePlayer).Play();
					((UMovieSceneSequencePlayer)DirectorActor.SequencePlayer).OnFinished.Add((Action)(() =>
					{
						OnSeqEnd(needNotify: true);
					}));
				}
			}
		}), 100, "js_undefined");
		IsFinishedInternal = false;
	}

	private void GenerateStaticDirector()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (DirectorActor == null)
		{
			AActor val = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, false);
			DirectorActor = (ALevelSequenceActor?)(object)((val is ALevelSequenceActor) ? val : null);
			DirectorActor.bOverrideInstanceData = true;
		}
	}

	private void OnSeqEnd(bool needNotify = false)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		((AActor)DirectorActor).SetActorTickEnabled(false);
		DirectorActor.SetSequence((ULevelSequence)null);
		DirectorActor.RemoveBindingByTag(RollBlockDefind.RB_SEQ_BINDING_TAG, Owner.GetActor(), false);
		((FMulticastScriptDelegate)((UMovieSceneSequencePlayer)DirectorActor.SequencePlayer).OnFinished).Clear();
		if (needNotify && RollBlockController.Instance.IsCurrentIncId(Owner.IncId.Value))
		{
			NotifyServerMovementFinish();
		}
		IsFinishedInternal = true;
	}
}
