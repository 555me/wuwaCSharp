using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;
using UnrealEngine.Utils;

public sealed class Formation3DEffectMipPreparation
{
	public sealed class InitialBatch
	{
		internal readonly List<InitialSpawn> Spawns = new List<InitialSpawn>();

		internal readonly long StartedAt = Environment.TickCount64;

		internal bool Collecting = true;

		internal bool Cancelled;

		public bool Ready
		{
			get
			{
				if (Collecting || Cancelled)
				{
					return false;
				}
				foreach (InitialSpawn spawn in Spawns)
				{
					if (!spawn.Complete)
					{
						return false;
					}
				}
				return true;
			}
		}
	}

	public sealed class InitialSpawn
	{
		internal readonly InitialBatch Batch;

		internal bool Aborted;

		internal int Handle;

		internal bool Complete;

		internal string Path = string.Empty;

		public bool Cancelled
		{
			get
			{
				if (!Batch.Cancelled)
				{
					return Aborted;
				}
				return true;
			}
		}

		internal InitialSpawn(InitialBatch batch)
		{
			Batch = batch;
		}
	}

	private sealed class Entry
	{
		public required Func<bool> IsCurrent;

		public required string Path;

		public required string Context;

		public required Func<bool> IsHidden;

		public Func<bool>? IsOwnerVisible;

		public Func<bool>? CanStartFade;

		public long StartedAt = Environment.TickCount64;

		public int TaskId;

		public bool Ready;

		public bool Revealed;

		public Formation3DEffectFade? Fade;

		public InitialSpawn? InitialSpawn;
	}

	private readonly Dictionary<int, Entry> Entries = new Dictionary<int, Entry>();

	private readonly Func<int, Formation3DEffectFade>? CreateFade;

	private readonly Action<int>? DetachOwnerMaterial;

	private readonly List<int> PendingRemoval = new List<int>();

	private InitialBatch? CollectingBatch;

	private InitialBatch? PendingInitialBatch;

	internal bool IsCollectingInitialBatch => CollectingBatch != null;

	public Formation3DEffectMipPreparation(Func<int, Formation3DEffectFade>? createFade = null, Action<int>? detachOwnerMaterial = null)
	{
		CreateFade = createFade;
		DetachOwnerMaterial = detachOwnerMaterial;
	}

	public bool ShouldHide(int handle, bool ownerHidden, bool ditherHidden, bool ansHidden)
	{
		if (!(ownerHidden | ansHidden))
		{
			if (ditherHidden)
			{
				if (Entries.TryGetValue(handle, out Entry value))
				{
					return !(value.Fade?.IsFading ?? false);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	public InitialBatch BeginInitialBatch()
	{
		return PendingInitialBatch = (CollectingBatch = new InitialBatch());
	}

	public void EndInitialBatch(InitialBatch batch)
	{
		batch.Collecting = false;
		if (CollectingBatch == batch)
		{
			CollectingBatch = null;
		}
	}

	public InitialSpawn? RegisterInitialSpawn(string path = "")
	{
		if (CollectingBatch == null)
		{
			return null;
		}
		InitialSpawn initialSpawn = new InitialSpawn(CollectingBatch)
		{
			Path = path
		};
		CollectingBatch.Spawns.Add(initialSpawn);
		return initialSpawn;
	}

	public void OnSpawnReturned(InitialSpawn? spawn, int handle)
	{
		if (spawn != null)
		{
			spawn.Handle = handle;
			if (spawn.Cancelled && EffectSystem.Instance.IsValid(handle))
			{
				EffectSystem.Instance.StopEffectById(handle, "[FormationMipEffect] InitialLoadCancelled", immediately: true);
			}
			if (!EffectSystem.Instance.IsValid(handle))
			{
				spawn.Complete = true;
			}
		}
	}

	public void CancelInitialBatch(InitialBatch batch)
	{
		batch.Cancelled = true;
		if (PendingInitialBatch == batch)
		{
			PendingInitialBatch = null;
		}
		EndInitialBatch(batch);
		foreach (InitialSpawn spawn in batch.Spawns)
		{
			Cancel(spawn.Handle);
			if (EffectSystem.Instance.IsValid(spawn.Handle))
			{
				EffectSystem.Instance.StopEffectById(spawn.Handle, "[FormationMipEffect] InitialLoadCancelled", immediately: true);
			}
		}
	}

	private void UpdateInitialBatch()
	{
		InitialBatch pendingInitialBatch = PendingInitialBatch;
		if (pendingInitialBatch == null)
		{
			return;
		}
		if (!pendingInitialBatch.Cancelled && Environment.TickCount64 - pendingInitialBatch.StartedAt > 30000)
		{
			foreach (InitialSpawn spawn in pendingInitialBatch.Spawns)
			{
				if (!spawn.Complete)
				{
					spawn.Aborted = true;
					Cancel(spawn.Handle);
					if (EffectSystem.Instance.IsValid(spawn.Handle))
					{
						EffectSystem.Instance.StopEffectById(spawn.Handle, "[FormationMipEffect] InitialSpawnTimeout", immediately: true);
					}
					spawn.Complete = true;
					UnrealLogger.Warn($"[FormationMipEffect] InitialSpawnTimeout Effect={spawn.Handle}");
				}
			}
		}
		if (pendingInitialBatch.Cancelled || pendingInitialBatch.Ready)
		{
			PendingInitialBatch = null;
		}
	}

	public bool Begin(int handle, string path, string context, Func<bool> isCurrent, Func<bool> isHidden, InitialSpawn? initialSpawn = null, Func<bool>? isOwnerVisible = null, Func<bool>? canStartFade = null)
	{
		if (!isCurrent() || !EffectSystem.Instance.IsValid(handle) || GetComponents(handle).Count == 0)
		{
			return false;
		}
		Cancel(handle);
		Entries.Add(handle, new Entry
		{
			IsCurrent = isCurrent,
			Path = path,
			Context = context,
			IsHidden = isHidden,
			InitialSpawn = initialSpawn,
			IsOwnerVisible = isOwnerVisible,
			CanStartFade = canStartFade
		});
		EffectSystem.Instance.SetEffectHidden(handle, bHidden: true, "FormationMip.Prepare", isLogic: true);
		if (initialSpawn != null)
		{
			EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.UiModel, handle, 0f);
		}
		return true;
	}

	public void OnSpawnComplete(ELoadEffectResult result, int handle, InitialSpawn? initialSpawn = null)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (!Entries.TryGetValue(handle, out Entry entry))
		{
			if (initialSpawn != null)
			{
				initialSpawn.Complete = true;
			}
		}
		else if (!entry.IsCurrent() && EffectSystem.Instance.IsValid(handle))
		{
			StopUnready(handle, entry, "StaleSpawn");
		}
		else if (result != ELoadEffectResult.Success)
		{
			Cancel(handle);
		}
		else
		{
			if (entry.TaskId != 0)
			{
				return;
			}
			Entry entry2 = entry;
			if (entry2.Fade == null)
			{
				entry2.Fade = CreateFade?.Invoke(handle);
			}
			TArray<USkeletalMeshComponent> components = GetComponents(handle);
			TArray<USkeletalMesh> val = new TArray<USkeletalMesh>();
			Enumerator<USkeletalMeshComponent> enumerator = components.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					USkeletalMeshComponent current = enumerator.Current;
					USkeletalMesh skeletalMesh = ((USkinnedMeshComponent)current).SkeletalMesh;
					if (skeletalMesh != null && ((UnrealObject)skeletalMesh).IsValid() && !val.Contains(((USkinnedMeshComponent)current).SkeletalMesh))
					{
						val.Add(((USkinnedMeshComponent)current).SkeletalMesh);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			if (components.Count == 0 || val.Count == 0)
			{
				StopUnready(handle, entry, "NoSkeletalMesh");
				return;
			}
			if (entry.Fade != null)
			{
				DetachOwnerMaterial?.Invoke(handle);
			}
			EffectSystem.Instance.SetEffectHidden(handle, bHidden: true, "FormationMip.PrepareAfterPlay", isLogic: true);
			Formation3DMipRequest request = new Formation3DMipRequest(components, val, $"Effect={handle};Path={entry.Path};{entry.Context}");
			entry.TaskId = MeshStreamController.Instance.AddMeshStreamTask(new MeshStreamTaskContext
			{
				IsFormation3DRequest = true,
				SkeletalMeshes = val,
				PollMipRequest = () =>
				{
					if (!entry.IsCurrent() || !EffectSystem.Instance.IsValid(handle))
					{
						if (EffectSystem.Instance.IsValid(handle))
						{
							StopUnready(handle, entry, "StaleRequest");
						}
						else
						{
							Cancel(handle);
						}
						return 0;
					}
					return request.Poll();
				},
				ReleaseMipRequest = request.Release,
				OnTaskFinish = () =>
				{
					if (Entries.TryGetValue(handle, out Entry value) && value == entry && !entry.Ready)
					{
						if (!entry.IsCurrent() || !EffectSystem.Instance.IsValid(handle))
						{
							if (EffectSystem.Instance.IsValid(handle))
							{
								StopUnready(handle, entry, "StaleCompletion");
							}
							else
							{
								Cancel(handle);
							}
						}
						else
						{
							entry.Ready = true;
							if (entry.InitialSpawn != null)
							{
								entry.InitialSpawn.Complete = true;
							}
							TryReveal(handle, entry);
							UpdateInitialEffectTime(handle, entry);
						}
					}
				}
			});
		}
	}

	public void Tick(float deltaTime = 0f)
	{
		UpdateInitialBatch();
		PendingRemoval.Clear();
		foreach (KeyValuePair<int, Entry> entry in Entries)
		{
			if (!EffectSystem.Instance.IsValid(entry.Key) || !entry.Value.IsCurrent() || (IsPreparationPending(entry.Value) && Environment.TickCount64 - entry.Value.StartedAt > 30000))
			{
				PendingRemoval.Add(entry.Key);
			}
		}
		foreach (int item in PendingRemoval)
		{
			if (Entries.TryGetValue(item, out Entry value))
			{
				if ((!value.Ready || (value.Fade != null && !value.Revealed)) && EffectSystem.Instance.IsValid(item))
				{
					StopUnready(item, value, "CancelledOrPreparationTimeout");
				}
				else
				{
					Cancel(item);
				}
			}
		}
		PendingRemoval.Clear();
		foreach (KeyValuePair<int, Entry> entry2 in Entries)
		{
			TryReveal(entry2.Key, entry2.Value);
			if (entry2.Value.Revealed)
			{
				Func<bool>? isOwnerVisible = entry2.Value.IsOwnerVisible;
				if ((isOwnerVisible == null || isOwnerVisible()) && !entry2.Value.IsHidden())
				{
					bool num = entry2.Value.Fade?.IsFading ?? false;
					entry2.Value.Fade?.Tick(deltaTime);
					if (num)
					{
						Formation3DEffectFade? fade = entry2.Value.Fade;
						if (fade == null || !fade.IsFading)
						{
							EffectSystem.Instance.SetEffectHidden(entry2.Key, entry2.Value.IsHidden(), "FormationMip.FadeComplete");
						}
					}
				}
			}
			UpdateInitialEffectTime(entry2.Key, entry2.Value);
		}
	}

	private static bool IsPreparationPending(Entry entry)
	{
		if (entry.Ready)
		{
			if (entry.Fade != null)
			{
				return !entry.Fade.IsPrepared;
			}
			return false;
		}
		return true;
	}

	private static void TryReveal(int handle, Entry entry)
	{
		if (!entry.Ready || entry.Revealed || !entry.IsCurrent() || !EffectSystem.Instance.IsValid(handle))
		{
			return;
		}
		if (entry.Fade != null)
		{
			if (!(entry.CanStartFade?.Invoke() ?? (!entry.IsHidden())))
			{
				return;
			}
			Func<bool>? isOwnerVisible = entry.IsOwnerVisible;
			if ((isOwnerVisible != null && !isOwnerVisible()) || !entry.Fade.TryStart())
			{
				return;
			}
		}
		bool flag = entry.IsHidden();
		if (!((entry.Fade != null) & flag))
		{
			entry.Revealed = true;
			EffectSystem.Instance.SetEffectHidden(handle, bHidden: false, "FormationMip.Resident", isLogic: true);
			if (flag)
			{
				EffectSystem.Instance.SetEffectHidden(handle, bHidden: true, "FormationMip.AnsHidden");
			}
		}
	}

	public void UpdateInitialEffectTime()
	{
		foreach (KeyValuePair<int, Entry> entry in Entries)
		{
			UpdateInitialEffectTime(entry.Key, entry.Value);
		}
	}

	private static void UpdateInitialEffectTime(int handle, Entry entry)
	{
		if (entry.InitialSpawn != null && entry.IsOwnerVisible != null && EffectSystem.Instance.IsValid(handle))
		{
			EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.UiModel, handle, (entry.Ready && (entry.Fade == null || entry.Revealed) && entry.IsOwnerVisible()) ? 1 : 0);
		}
	}

	private void StopUnready(int handle, Entry entry, string reason)
	{
		Cancel(handle);
		EffectSystem.Instance.StopEffectById(handle, "[FormationMipEffect] " + reason, immediately: true);
		UnrealLogger.Warn($"[FormationMipEffect] StoppedBeforeReady Effect={handle} Path={entry.Path} Reason={reason}");
	}

	public void Cancel(int handle)
	{
		if (Entries.Remove(handle, out Entry value))
		{
			if (value.InitialSpawn != null)
			{
				value.InitialSpawn.Complete = true;
			}
			if (value.TaskId != 0)
			{
				MeshStreamController.Instance.RemoveMeshStreamTask(value.TaskId);
			}
			value.Fade?.Dispose();
		}
	}

	public void Clear()
	{
		if (PendingInitialBatch != null)
		{
			CancelInitialBatch(PendingInitialBatch);
		}
		foreach (Entry value in Entries.Values)
		{
			if (value.TaskId != 0)
			{
				MeshStreamController.Instance.RemoveMeshStreamTask(value.TaskId);
			}
			value.Fade?.Dispose();
		}
		Entries.Clear();
		if (CollectingBatch != null)
		{
			CollectingBatch.Cancelled = true;
		}
		CollectingBatch = null;
	}

	private static TArray<USkeletalMeshComponent> GetComponents(int handle)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		TArray<USkeletalMeshComponent> val = new TArray<USkeletalMeshComponent>();
		AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(handle);
		if (sureEffectActor == null || !((UnrealObject)sureEffectActor).IsValid())
		{
			return val;
		}
		TArray<UActorComponent> val2 = sureEffectActor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		for (int i = 0; i < val2.Num(); i++)
		{
			UActorComponent val3 = val2.Get(i);
			USkeletalMeshComponent val4 = (USkeletalMeshComponent)(object)((val3 is USkeletalMeshComponent) ? val3 : null);
			if (val4 != null && ((UnrealObject)val4).IsValid())
			{
				val.Add(val4);
			}
		}
		return val;
	}
}
