using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using UnrealEngine;

public sealed class Formation3DEffectPrecreation
{
	private sealed class PendingSpawn
	{
		public required string Path;

		public int Handle;

		public bool Completed;

		public bool Cancelled;

		public ELoadEffectResult Result;

		public long StartedAt = Environment.TickCount64;
	}

	private sealed class Candidate
	{
		public required string Path;

		public required CandidateBudget Budget;
	}

	private sealed class CandidateBudget
	{
		public int Remaining;
	}

	private const int MaxPrecreatedActors = 9;

	private int PrecreatedActors;

	private readonly HashSet<string> Seen = new HashSet<string>();

	private readonly Queue<Candidate> Paths = new Queue<Candidate>();

	private PendingSpawn? Pending;

	public bool IsComplete
	{
		get
		{
			if (Paths.Count == 0)
			{
				return Pending == null;
			}
			return false;
		}
	}

	public bool IsPending => Pending != null;

	public void Add(IEnumerable<string> paths, int limit = 9)
	{
		if (limit <= 0)
		{
			return;
		}
		CandidateBudget budget = new CandidateBudget
		{
			Remaining = limit
		};
		foreach (string path in paths)
		{
			if (!string.IsNullOrEmpty(path) && path != "None" && Seen.Add(path))
			{
				Paths.Enqueue(new Candidate
				{
					Path = path,
					Budget = budget
				});
			}
		}
	}

	public void Tick()
	{
		PendingSpawn pending = Pending;
		if (pending == null)
		{
			return;
		}
		if (pending.Completed)
		{
			Pending = null;
			if (EffectSystem.Instance.IsValid(pending.Handle))
			{
				EffectSystem.Instance.StopEffectById(pending.Handle, "[Formation3D] Preparation complete", immediately: true, pending.Result != ELoadEffectResult.Success);
			}
		}
		else if (Environment.TickCount64 - pending.StartedAt >= 5000)
		{
			CancelPending();
		}
	}

	public bool PrepareNext(UiModelResourcePreload resources)
	{
		if (Pending != null)
		{
			return true;
		}
		if (Paths.Count == 0)
		{
			return false;
		}
		Candidate candidate = Paths.Peek();
		string path = candidate.Path;
		if (!resources.TryGetLoadedAsset(path, out UObject asset))
		{
			return false;
		}
		Paths.Dequeue();
		if (!(asset is UEffectModelSkeletalMesh) || !((UnrealObject)asset).IsValid() || EffectSystem.Instance.GetEffectLruCount(path) > 0)
		{
			return true;
		}
		if (PrecreatedActors >= 9 || candidate.Budget.Remaining <= 0)
		{
			return true;
		}
		PrecreatedActors++;
		candidate.Budget.Remaining--;
		PendingSpawn spawn = new PendingSpawn
		{
			Path = path
		};
		Pending = spawn;
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, (Nullable)null, path, "[Formation3D] Prepare skeletal Effect", null, EEffectType.UiScene3D, (int id) =>
		{
			EffectSystem.Instance.SetEffectHidden(id, bHidden: true);
		}, (ELoadEffectResult result, int id) =>
		{
			if (!spawn.Completed)
			{
				spawn.Completed = true;
				spawn.Result = result;
				spawn.Handle = id;
				if (spawn.Cancelled && EffectSystem.Instance.IsValid(id))
				{
					EffectSystem.Instance.StopEffectById(id, "[Formation3D] Preparation cancelled", immediately: true, true);
				}
			}
		}, null, prepare: true);
		if (!spawn.Completed)
		{
			spawn.Handle = num;
		}
		if (spawn.Cancelled && EffectSystem.Instance.IsValid(num))
		{
			EffectSystem.Instance.StopEffectById(num, "[Formation3D] Preparation cancelled", immediately: true, true);
		}
		else if (!spawn.Completed && !EffectSystem.Instance.IsValid(num))
		{
			spawn.Completed = true;
			if (Pending == spawn)
			{
				Pending = null;
			}
		}
		return true;
	}

	private void CancelPending()
	{
		PendingSpawn pending = Pending;
		Pending = null;
		if (pending != null)
		{
			pending.Cancelled = true;
			if (EffectSystem.Instance.IsValid(pending.Handle))
			{
				EffectSystem.Instance.StopEffectById(pending.Handle, "[Formation3D] Preparation cancelled", immediately: true, true);
			}
		}
	}

	public void Clear()
	{
		Paths.Clear();
		Seen.Clear();
		PrecreatedActors = 0;
		CancelPending();
	}
}
