using System;
using AkiClient.Game.Aki.Character.BaseSeqCharacter;
using AkiClient.Game.Aki.Character.Vehicle.Seq;
using AkiClient.Game.Aki.Sequence.Interface;
using AkiClient.Game.Aki.Sequence.Manager;
using AkiClient.Game.Aki.Sequence.Seq_BP;
using AkiClient.Game.Aki.Sequence.Seq_BP.BpSeqCustom;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence;

public class SequenceUtils : IStaticVariableResetter
{
	private const float MINI_SUB_FRAME_TIME = 0.1f;

	private static FFrameTime? _frameTime;

	static SequenceUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static ULevelSequence? GetSelectedSequenceInEditor()
	{
		return null;
	}

	public static bool CheckIfUseAudioSeq(AActor actor)
	{
		SeqAudio_Seq_V2_C seqAudio_Seq_V2_C;
		if (actor is IBPI_SeqAudio_C iBPI_SeqAudio_C)
		{
			SeqAudio_Seq_V2_C SeqAudio = null;
			iBPI_SeqAudio_C.GetSeqAudio(ref SeqAudio);
			seqAudio_Seq_V2_C = SeqAudio;
		}
		else if (actor is BP_BaseRole_Seq_V2_C bP_BaseRole_Seq_V2_C)
		{
			seqAudio_Seq_V2_C = bP_BaseRole_Seq_V2_C.SeqAudio_Seq_V2;
		}
		else if (actor is BP_SeqNPC_C bP_SeqNPC_C)
		{
			seqAudio_Seq_V2_C = bP_SeqNPC_C.SeqAudio_Seq_V2;
		}
		else
		{
			if (!(actor is BP_SeqSkeletal_C bP_SeqSkeletal_C))
			{
				return false;
			}
			seqAudio_Seq_V2_C = bP_SeqSkeletal_C.SeqAudio_Seq_V2;
		}
		if (seqAudio_Seq_V2_C == null || !seqAudio_Seq_V2_C.UseAudioSeq)
		{
			return false;
		}
		return true;
	}

	public static bool TryGetSequenceVelocityCmPerSecond(AActor? actor, out float velocityCmPerSecond)
	{
		velocityCmPerSecond = 0f;
		if (actor == null || !((UnrealObject)actor).IsValid() || !(actor is IBPI_SequenceVelocity_C iBPI_SequenceVelocity_C))
		{
			return false;
		}
		float Velocity = 0f;
		iBPI_SequenceVelocity_C.GetSequenceVelocity(ref Velocity);
		float num = Velocity * 100f;
		if (Velocity <= 0f || float.IsNaN(Velocity) || float.IsInfinity(Velocity) || num <= 0f || float.IsNaN(num) || float.IsInfinity(num))
		{
			return false;
		}
		velocityCmPerSecond = num;
		return true;
	}

	public static Nullable GetSeqBindingTag(AActor? actor)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		if (actor is IBPI_SeqBindingActor_C iBPI_SeqBindingActor_C)
		{
			FName Tag = default;
			iBPI_SeqBindingActor_C.GetSeqBindingTag(ref Tag);
			if (!FNameUtil.IsNothing(Tag))
			{
				return Tag;
			}
		}
		if (actor is BP_BaseRole_Seq_V2_C bP_BaseRole_Seq_V2_C)
		{
			return bP_BaseRole_Seq_V2_C.BindingTag;
		}
		if (actor is BP_BaseVehicle_Seq_V2_C bP_BaseVehicle_Seq_V2_C)
		{
			return bP_BaseVehicle_Seq_V2_C.BindingTag;
		}
		return null;
	}

	public static USkeletalMeshComponent? GetSeqBlendMesh(AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		if (actor is IBPI_SeqBlendActor_C iBPI_SeqBlendActor_C)
		{
			USkeletalMeshComponent Mesh = null;
			iBPI_SeqBlendActor_C.GetSeqBlendMesh(ref Mesh);
			if (Mesh != null)
			{
				return Mesh;
			}
		}
		if (actor is BP_BaseRole_Seq_V2_C bP_BaseRole_Seq_V2_C)
		{
			return bP_BaseRole_Seq_V2_C.SkeletalMeshComponent0;
		}
		return null;
	}

	public static bool BeginSeqSwitchPose(AActor? actor, AActor? from, AActor? to, float switchTime)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		if (actor is IBPI_SeqBlendActor_C iBPI_SeqBlendActor_C)
		{
			iBPI_SeqBlendActor_C.BeginSeqSwitchPose(from, to, switchTime);
			return true;
		}
		if (actor is BP_BaseRole_Seq_V2_C bP_BaseRole_Seq_V2_C)
		{
			bP_BaseRole_Seq_V2_C.BeginSwitchPose(from, to, switchTime, ErrorLog: true);
			return true;
		}
		return false;
	}

	public static bool EndSeqSwitchPose(AActor? actor, AActor? to)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		if (actor is IBPI_SeqBlendActor_C iBPI_SeqBlendActor_C)
		{
			iBPI_SeqBlendActor_C.EndSeqSwitchPose(to);
			return true;
		}
		if (actor is BP_BaseRole_Seq_V2_C bP_BaseRole_Seq_V2_C)
		{
			bP_BaseRole_Seq_V2_C.EndSwitchPose(to, Log: true);
			return true;
		}
		return false;
	}

	public static (int TalkID, int TalkID_SP)? GetSeqTalkId(AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		if (actor is IBPI_SeqTalkActor_C iBPI_SeqTalkActor_C)
		{
			int TalkID = 0;
			int TalkID_SP = 0;
			iBPI_SeqTalkActor_C.GetSeqTalkId(ref TalkID, ref TalkID_SP);
			if (TalkID > 0 || TalkID_SP > 0)
			{
				return (TalkID, TalkID_SP);
			}
		}
		if (actor is BP_BaseRole_Seq_V2_C bP_BaseRole_Seq_V2_C)
		{
			return (bP_BaseRole_Seq_V2_C.TalkID, bP_BaseRole_Seq_V2_C.TalkID_SP);
		}
		if (actor is BP_SeqNPC_C bP_SeqNPC_C)
		{
			return (bP_SeqNPC_C.TalkID, bP_SeqNPC_C.TalkID_SP);
		}
		if (actor is BP_SeqSkeletal_C bP_SeqSkeletal_C)
		{
			return (bP_SeqSkeletal_C.TalkID, bP_SeqSkeletal_C.TalkID_SP);
		}
		if (actor is BP_SeqCustom_C bP_SeqCustom_C)
		{
			return (bP_SeqCustom_C.TalkID, bP_SeqCustom_C.TalkID_SP);
		}
		if (actor is BP_Mascot_C bP_Mascot_C)
		{
			return (bP_Mascot_C.TalkID, bP_Mascot_C.TalkID_SP);
		}
		return null;
	}

	public static UAnimInstance? GetSeqMouthAnimInstance(AActor? actor)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		if (actor is IBPI_SeqTalkActor_C iBPI_SeqTalkActor_C)
		{
			UAnimInstance AnimInstance = null;
			iBPI_SeqTalkActor_C.GetSeqMouthAnimInstance(ref AnimInstance);
			if (AnimInstance != null)
			{
				return AnimInstance;
			}
		}
		if (actor is BP_BaseRole_Seq_V2_C { SkeletalMeshComponent0: var skeletalMeshComponent })
		{
			if (skeletalMeshComponent == null)
			{
				return null;
			}
			return skeletalMeshComponent.GetLinkedAnimGraphInstanceByTag(SequenceDefine.ABP_Base_Name);
		}
		if (actor is BP_SeqNPC_C { Skel_Main: var skel_Main })
		{
			if (skel_Main == null)
			{
				return null;
			}
			return skel_Main.GetAnimInstance();
		}
		if (actor is BP_SeqSkeletal_C { SkeletalMesh: var skeletalMesh })
		{
			if (skeletalMesh == null)
			{
				return null;
			}
			return skeletalMesh.GetAnimInstance();
		}
		if (actor is BP_SeqCustom_C { SkeletalMesh: var skeletalMesh2 })
		{
			if (skeletalMesh2 == null)
			{
				return null;
			}
			return skeletalMesh2.GetAnimInstance();
		}
		if (actor is BP_Mascot_C { SkeletalMesh: var skeletalMesh3 })
		{
			if (skeletalMesh3 == null)
			{
				return null;
			}
			return skeletalMesh3.GetAnimInstance();
		}
		return null;
	}

	public static bool ApplySeqCostumeState(AActor? actor, int state)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		if (actor is IBPI_SeqCostumeState_C iBPI_SeqCostumeState_C)
		{
			iBPI_SeqCostumeState_C.ApplySeqCostumeState(state);
			return true;
		}
		if (actor is BP_BaseRole_Seq_V2_C bP_BaseRole_Seq_V2_C)
		{
			bP_BaseRole_Seq_V2_C.ChangeHuluState(state);
			return true;
		}
		return false;
	}

	public static bool ClearSeqCostumeState(AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		if (actor is IBPI_SeqCostumeState_C iBPI_SeqCostumeState_C)
		{
			iBPI_SeqCostumeState_C.ClearSeqCostumeState();
			return true;
		}
		if (actor is BP_BaseRole_Seq_V2_C bP_BaseRole_Seq_V2_C)
		{
			bP_BaseRole_Seq_V2_C.CleanHuluState();
			return true;
		}
		return false;
	}

	public static TSoftObjectPtr<USkeletalMesh>? GetSeqMeshRef(AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		if (actor is IBPI_SeqRoleMesh_C iBPI_SeqRoleMesh_C)
		{
			TSoftObjectPtr<USkeletalMesh> MeshRef = new TSoftObjectPtr<USkeletalMesh>();
			iBPI_SeqRoleMesh_C.GetSeqMeshRef(ref MeshRef);
			if (!StringUtils.IsEmpty(((FSoftObjectPtr)MeshRef).ToAssetPathName()))
			{
				return MeshRef;
			}
		}
		if (actor is BP_BaseRole_Seq_V2_C bP_BaseRole_Seq_V2_C)
		{
			return bP_BaseRole_Seq_V2_C.MeshRef;
		}
		return null;
	}

	public static void AsFrameTime(FFrameRate frameRate, float timeInSeconds, ref FFrameTime outFrameTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		float num = timeInSeconds * (float)frameRate.Numerator / (float)frameRate.Denominator;
		int num2 = (int)Math.Floor(num);
		float num3 = num - (float)num2;
		if (num3 > 0f)
		{
			num3 = Math.Min(num3, 0.1f);
		}
		outFrameTime.FrameNumber.Value = num2;
		outFrameTime.SubFrame = num3;
	}

	public static UMovieSceneTrack? GetLevelSequenceTransformTrack(ULevelSequence sequence, FName tag)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)sequence).IsValid())
		{
			return null;
		}
		TArray<FMovieSceneObjectBindingID> val = ((UMovieSceneSequence)sequence).FindBindingsByTag(tag);
		FSequencerBindingRuntimeProxy val2 = null;
		for (int i = 0; i < val.Num(); i++)
		{
			FMovieSceneObjectBindingID val3 = val.Get(i);
			val2 = UKuroSequenceRuntimeFunctionLibrary.FindBindingById((UMovieSceneSequence)(object)sequence, val3.Guid);
			FGuid bindingID = val2.BindingID;
			if (bindingID.IsValid())
			{
				break;
			}
			val2 = null;
		}
		if ((UnrealScriptStructProxy)(object)val2 == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		TArray<UMovieSceneTrack> val4 = UKuroSequenceRuntimeFunctionLibrary.FindTracksByType(ref val2, TSubclassOf<UMovieSceneTrack>.op_Implicit(UMovieScene3DTransformTrack.StaticClass()));
		if (val4.Num() <= 0)
		{
			return null;
		}
		return val4.Get(0);
	}

	public static FTransformDouble GetLevelSequenceTransform(ULevelSequence sequence, UMovieSceneTrack track, float time)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		if ((UnrealScriptStructProxy)(object)_frameTime == (UnrealScriptStructProxy)null)
		{
			_frameTime = new FFrameTime();
		}
		AsFrameTime(sequence.MovieScene.TickResolution, time, ref _frameTime);
		return UKismetMathLibrary.Conv_TransformToTransformDouble(UKuroSequenceRuntimeFunctionLibrary.GetFrameTransform(track, _frameTime));
	}

	public static void CreateStaticDefaultValue()
	{
		_frameTime = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_frameTime = null;
	}
}
