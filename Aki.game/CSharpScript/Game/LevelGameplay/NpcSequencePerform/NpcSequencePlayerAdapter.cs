using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.NPC.Common;
using CSharpScript.Game.LevelGamePlay.SequencePlayback;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

public sealed class NpcSequencePlayerAdapter
{
	private readonly NpcSequencePerformInstance Owner;

	public readonly ULevelSequence Sequence;

	private readonly LevelSequencePlaybackCore Core;

	private readonly Action PauseHandler;

	private readonly Action StopHandler;

	private readonly Action FinishedHandler;

	private bool DelegatesBound;

	private readonly FName MainSkeletalMeshTag = new FName("MainSkeletalMesh");

	private int BoundSlotCount;

	public int PlayerIndex => Core.PlayerIndex;

	public NpcSequencePlayerAdapter(NpcSequencePerformInstance owner, ULevelSequence sequence)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		Sequence = sequence;
		Core = new LevelSequencePlaybackCore(sequence);
		PauseHandler = OnPlayerPause;
		StopHandler = OnPlayerStop;
		FinishedHandler = OnPlayerFinished;
	}

	public bool Create(out string error)
	{
		error = "";
		if (!Core.Create(out error))
		{
			return false;
		}
		ULevelSequencePlayer player = Core.Player;
		if (player == null || !((UnrealObject)player).IsValid())
		{
			error = "LevelSequencePlayer 无效";
			return false;
		}
		((UMovieSceneSequencePlayer)player).OnPause.Add(PauseHandler);
		((UMovieSceneSequencePlayer)player).OnStop.Add(StopHandler);
		((UMovieSceneSequencePlayer)player).OnFinished.Add(FinishedHandler);
		DelegatesBound = true;
		return true;
	}

	public void Release()
	{
		BoundSlotCount = 0;
		ULevelSequencePlayer player = Core.Player;
		if (player != null && ((UnrealObject)player).IsValid() && DelegatesBound)
		{
			((UMovieSceneSequencePlayer)player).OnPause.Remove(PauseHandler);
			((UMovieSceneSequencePlayer)player).OnStop.Remove(StopHandler);
			((UMovieSceneSequencePlayer)player).OnFinished.Remove(FinishedHandler);
		}
		DelegatesBound = false;
		Core.Release();
	}

	public void EnableTickOptimize(double centerX, double centerY, double centerZ)
	{
		Core.EnableTickOptimize(centerX, centerY, centerZ);
	}

	public bool ParseSegments(Dictionary<string, LevelSequenceSegment> result, List<string> warnings, out string error)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		if (!Core.ParseSegments(result, warnings, out error))
		{
			return false;
		}
		if (!NpcSequencePerformDefine.ResourceCheckEnabled)
		{
			return true;
		}
		UMovieScene movieScene = Sequence.GetMovieScene();
		if (movieScene != null && ((UnrealObject)movieScene).IsValid())
		{
			CheckSlotSpawnableTypes(movieScene, warnings);
			if ((int)((UMovieSceneSequence)Sequence).DefaultCompletionMode == 1)
			{
				warnings.Add("Sequence 默认完成模式为 RestoreState（资源规范要求 KeepState）");
			}
		}
		return true;
	}

	private void CheckSlotSpawnableTypes(UMovieScene movieScene, List<string> warnings)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		TArray<FMovieSceneSpawnable> spawnables = movieScene.Spawnables;
		for (int i = 0; i < 32; i++)
		{
			string slotTagName = NpcSequencePerformDefine.GetSlotTagName(i);
			FName val = new FName(slotTagName);
			if (!((UMovieSceneSequence)Sequence).HasBindingTag(val, false))
			{
				continue;
			}
			TArray<FMovieSceneObjectBindingID> val2 = ((UMovieSceneSequence)Sequence).FindBindingsByTag(val);
			int num = val2.Num();
			for (int j = 0; j < num; j++)
			{
				FMovieSceneObjectBindingID val3 = val2.Get(j);
				if ((UnrealScriptStructProxy)(object)val3 == (UnrealScriptStructProxy)null)
				{
					continue;
				}
				FMovieSceneSpawnable val4 = FindSpawnable(spawnables, val3.Guid);
				if ((UnrealScriptStructProxy)(object)val4 == (UnrealScriptStructProxy)null)
				{
					continue;
				}
				UObject objectTemplate = val4.ObjectTemplate;
				if (objectTemplate == null)
				{
					warnings.Add($"槽位 {slotTagName} 的 Spawnable {val4.Name} 没有模板对象，无法判定演员类型（资源规范只允许 BP_BaseNPC）");
				}
				else
				{
					UClass val5 = ClassExtension.ToClass(((UnrealUObject)objectTemplate).GetClass());
					if (val5 == null || !val5.IsChildOf(BP_BaseNPC_C.StaticClass()))
					{
						warnings.Add("槽位 " + slotTagName + " 的演员不是实机使用的 BP_BaseNPC（资源规范：需要绑定到槽位的 Spawnable 必须是实机使用的类型）");
					}
				}
			}
		}
	}

	private static FMovieSceneSpawnable? FindSpawnable(TArray<FMovieSceneSpawnable> spawnables, FGuid guid)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int num = spawnables.Num();
		for (int i = 0; i < num; i++)
		{
			FMovieSceneSpawnable val = spawnables.Get(i);
			if ((UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null && IsSameGuid(val.Guid, guid))
			{
				return val;
			}
		}
		return null;
	}

	private static bool IsSameGuid(FGuid a, FGuid b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (a.A == b.A && a.B == b.B && a.C == b.C)
		{
			return a.D == b.D;
		}
		return false;
	}

	public bool BindSlots(List<AActor?> actors, List<string> warnings, out string error)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		error = "";
		ALevelSequenceActor? director = Core.Director;
		if (director == null || !((UnrealObject)director).IsValid())
		{
			error = "LevelSequenceActor 无效";
			return false;
		}
		for (int i = 0; i < actors.Count; i++)
		{
			string slotTagName = NpcSequencePerformDefine.GetSlotTagName(i);
			FName val = new FName(slotTagName);
			if (!((UMovieSceneSequence)Sequence).HasBindingTag(val, false))
			{
				error = "Sequence 中缺少槽位 Tag " + slotTagName;
				return false;
			}
			AActor val2 = actors[i];
			if (val2 == null || !((UnrealObject)val2).IsValid())
			{
				error = "槽位 " + slotTagName + " 的演员 Actor 无效";
				return false;
			}
			Core.SetBindingByTag(val, val2);
		}
		int num = Math.Max(32, BoundSlotCount);
		for (int j = actors.Count; j < num; j++)
		{
			string slotTagName2 = NpcSequencePerformDefine.GetSlotTagName(j);
			FName val3 = new FName(slotTagName2);
			bool flag = ((UMovieSceneSequence)Sequence).HasBindingTag(val3, false);
			if (flag || j < BoundSlotCount)
			{
				if (flag)
				{
					warnings.Add("Sequence 中的槽位 Tag " + slotTagName2 + " 多于演员数，已解除绑定");
				}
				Core.UnbindByTag(val3);
			}
		}
		BoundSlotCount = actors.Count;
		return true;
	}

	public bool CollectSlotAnimInfo(int slotIndex, AActor actor, List<NpcSequenceAnimSlot> animSlots, List<string> warnings, out string error)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected Obj, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		animSlots.Clear();
		error = "";
		ULevelSequencePlayer player = Core.Player;
		if (player == null || !((UnrealObject)player).IsValid())
		{
			error = "LevelSequencePlayer 无效";
			return false;
		}
		string slotTagName = NpcSequencePerformDefine.GetSlotTagName(slotIndex);
		TArray<FMovieSceneObjectBindingID> val = ((UMovieSceneSequence)Sequence).FindBindingsByTag(new FName(slotTagName));
		int num = val.Num();
		if (num == 0)
		{
			error = "Sequence 中缺少槽位 Tag " + slotTagName;
			return false;
		}
		UMovieScene movieScene = Sequence.GetMovieScene();
		if (movieScene == null || !((UnrealObject)movieScene).IsValid())
		{
			error = "MovieScene 无效";
			return false;
		}
		TArray<FMovieSceneBinding> objectBindings = movieScene.ObjectBindings;
		TArray<FMovieScenePossessable> possessables = movieScene.Possessables;
		int num2 = possessables.Num();
		USkeletalMeshComponent targetMesh = FindMainSkeletalMesh(actor);
		for (int i = 0; i < num; i++)
		{
			FMovieSceneObjectBindingID val2 = val.Get(i);
			if ((UnrealScriptStructProxy)(object)val2 == (UnrealScriptStructProxy)null)
			{
				continue;
			}
			if (!ContainsObject(((UMovieSceneSequencePlayer)player).GetBoundObjects(val2), (UObject)(object)actor))
			{
				error = "槽位 " + slotTagName + " 未能绑定到演员";
				return false;
			}
			FGuid guid = val2.Guid;
			if (!CollectTrackAnimSlots(objectBindings, guid, targetMesh, animSlots, warnings, out error))
			{
				return false;
			}
			for (int j = 0; j < num2; j++)
			{
				FMovieScenePossessable val3 = possessables.Get(j);
				if (!((UnrealScriptStructProxy)(object)val3 == (UnrealScriptStructProxy)null) && !(val3.ParentGuid != guid))
				{
					FMovieSceneObjectBindingID val4 = new FMovieSceneObjectBindingID
					{
						Guid = val3.Guid,
						SequenceID = val2.SequenceID
					};
					TArray<UObject> boundObjects = ((UMovieSceneSequencePlayer)player).GetBoundObjects(val4);
					if (boundObjects.Num() == 0)
					{
						error = $"槽位 {slotTagName} 绑定的组件 {val3.Name} 在演员上不存在";
						return false;
					}
					UObject val5 = boundObjects.Get(0);
					USkeletalMeshComponent targetMesh2 = (USkeletalMeshComponent)(object)((val5 is USkeletalMeshComponent) ? val5 : null);
					if (!CollectTrackAnimSlots(objectBindings, val3.Guid, targetMesh2, animSlots, warnings, out error))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private bool CollectTrackAnimSlots(TArray<FMovieSceneBinding> objectBindings, FGuid bindingGuid, USkeletalMeshComponent? targetMesh, List<NpcSequenceAnimSlot> animSlots, List<string> warnings, out string error)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Invalid comparison between Unknown and I4
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		error = "";
		int num = objectBindings.Num();
		for (int i = 0; i < num; i++)
		{
			FMovieSceneBinding val = objectBindings.Get(i);
			if ((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null || val.ObjectGuid != bindingGuid)
			{
				continue;
			}
			TArray<UMovieSceneTrack> tracks = val.Tracks;
			int num2 = tracks.Num();
			for (int j = 0; j < num2; j++)
			{
				UMovieSceneTrack val2 = tracks.Get(j);
				UMovieSceneSkeletalAnimationTrack val3 = (UMovieSceneSkeletalAnimationTrack)(object)((val2 is UMovieSceneSkeletalAnimationTrack) ? val2 : null);
				if (val3 == null || ((UMovieSceneTrack)val3).bIsEvalDisabled)
				{
					continue;
				}
				TArray<UMovieSceneSection> animationSections = val3.AnimationSections;
				int num3 = animationSections.Num();
				for (int k = 0; k < num3; k++)
				{
					UMovieSceneSection val4 = animationSections.Get(k);
					UMovieSceneSkeletalAnimationSection val5 = (UMovieSceneSkeletalAnimationSection)(object)((val4 is UMovieSceneSkeletalAnimationSection) ? val4 : null);
					if (val5 == null || !((UMovieSceneSection)val5).IsActive())
					{
						continue;
					}
					FMovieSceneSkeletalAnimationParams val6 = val5.Params;
					UAnimSequenceBase animation = val6.Animation;
					if (animation != null && ((UnrealObject)animation).IsValid())
					{
						object obj;
						if (targetMesh == null || !((UnrealObject)targetMesh).IsValid())
						{
							obj = null;
						}
						else
						{
							USkeletalMesh skeletalMesh = ((USkinnedMeshComponent)targetMesh).SkeletalMesh;
							obj = ((skeletalMesh != null) ? skeletalMesh.Skeleton : null);
						}
						USkeleton val7 = (USkeleton)obj;
						if (targetMesh == null || val7 == null || !((UnrealObject)val7).IsValid())
						{
							error = "动画 " + ((UnrealUObject)animation).GetName() + " 的目标 Mesh 不存在或没有骨架";
							return false;
						}
						USkeleton skeleton = ((UAnimationAsset)animation).Skeleton;
						if (skeleton != null && ((UnrealObject)skeleton).IsValid() && ((UnrealUObject)skeleton).ObjectIndex != ((UnrealUObject)val7).ObjectIndex)
						{
							warnings.Add($"动画 {((UnrealUObject)animation).GetName()} 的骨架 {((UnrealUObject)skeleton).GetName()} 与 Mesh 骨架 {((UnrealUObject)val7).GetName()} 不是同一资产，请确认兼容");
						}
						if ((int)((UMovieSceneSection)val5).GetCompletionMode() == 1)
						{
							warnings.Add("动画段 " + ((UnrealUObject)animation).GetName() + " 的完成模式为 RestoreState（资源规范要求 KeepState）");
						}
						FName kuroAnimLinkTag = val6.KuroAnimLinkTag;
						if (!kuroAnimLinkTag.IsNone() && targetMesh.GetLinkedAnimGraphInstanceByTag(kuroAnimLinkTag) == null)
						{
							warnings.Add($"Mesh {((UnrealUObject)targetMesh).GetName()} 上没有链接层 {kuroAnimLinkTag}，动画会落到主动画实例");
						}
						AddAnimSlot(animSlots, targetMesh, kuroAnimLinkTag, val6.SlotName);
					}
				}
			}
		}
		return true;
	}

	private static void AddAnimSlot(List<NpcSequenceAnimSlot> animSlots, USkeletalMeshComponent mesh, FName linkTag, FName slotName)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (slotName.IsNone())
		{
			return;
		}
		foreach (NpcSequenceAnimSlot animSlot in animSlots)
		{
			if (((UnrealUObject)animSlot.Mesh).ObjectIndex == ((UnrealUObject)mesh).ObjectIndex && animSlot.LinkTag == linkTag && animSlot.SlotName == slotName)
			{
				return;
			}
		}
		animSlots.Add(new NpcSequenceAnimSlot(mesh, linkTag, slotName));
	}

	public USkeletalMeshComponent? FindMainSkeletalMesh(AActor actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> componentsByTag = actor.GetComponentsByTag(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), MainSkeletalMeshTag);
		if (componentsByTag.Num() > 0)
		{
			UActorComponent val = componentsByTag.Get(0);
			USkeletalMeshComponent val2 = (USkeletalMeshComponent)(object)((val is USkeletalMeshComponent) ? val : null);
			if (val2 != null)
			{
				return val2;
			}
		}
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		return (USkeletalMeshComponent?)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
	}

	private static bool ContainsObject(TArray<UObject> objects, UObject target)
	{
		int num = objects.Num();
		for (int i = 0; i < num; i++)
		{
			UObject val = objects.Get(i);
			if (val != null && ((UnrealUObject)val).ObjectIndex == ((UnrealUObject)target).ObjectIndex)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsValid()
	{
		return Core.IsValid();
	}

	public bool IsSamePlayer(ULevelSequencePlayer? player)
	{
		return Core.IsSamePlayer(player);
	}

	public bool IsPlaying()
	{
		return Core.IsPlaying();
	}

	public double GetCurrentFrame()
	{
		return Core.GetCurrentFrame();
	}

	public bool PlaySegment(LevelSequenceSegment segment, bool isLoop)
	{
		return Core.PlaySegment(segment, isLoop);
	}

	public bool StopLoopAtSegmentEnd(LevelSequenceSegment segment)
	{
		return Core.StopLoopAtSegmentEnd(segment);
	}

	public void ResumeLoop(LevelSequenceSegment segment)
	{
		Core.ResumeLoop(segment);
	}

	public void StopEvaluation()
	{
		Core.StopEvaluation();
	}

	private void OnPlayerPause()
	{
		Owner.OnPlayerPause(this);
	}

	private void OnPlayerStop()
	{
		Owner.OnPlayerStop(this);
	}

	private void OnPlayerFinished()
	{
		Owner.OnPlayerFinished(this);
	}
}
