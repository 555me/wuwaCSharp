using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;

public class DangoBrawlBattleBuffEffectManager
{
	private class BuffEffectHandle
	{
		public int ConfigId;

		public HashSet<int> Handles = new HashSet<int>();
	}

	private const string EFFECT_REASON = "DangoBrawlBuff";

	private readonly Dictionary<int, BuffEffectHandle> EffectMap = new Dictionary<int, BuffEffectHandle>();

	public void Init()
	{
	}

	public void PlayEffectByDelta(BuffVisualDelta delta)
	{
		switch (delta.Op)
		{
		case EDangoBrawlBuffVisualOp.Add:
			SpawnBuffEffect(delta);
			break;
		case EDangoBrawlBuffVisualOp.Remove:
			RemoveBuffEffect(delta.BuffUId);
			break;
		}
	}

	public void ClearAllEffects()
	{
		BuffEffectHandle[] array = NoLinq.ToArray<BuffEffectHandle>((IEnumerable<BuffEffectHandle>)EffectMap.Values);
		foreach (BuffEffectHandle buffEffectHandle in array)
		{
			RemoveBuffEffect(buffEffectHandle.ConfigId);
		}
	}

	public void Destroy()
	{
		ClearAllEffects();
	}

	private void SpawnBuffEffect(BuffVisualDelta delta)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(delta.BuffConfigId);
		if (!buffConfigById.HasValue)
		{
			return;
		}
		DangoBrawlBuff value = buffConfigById.Value;
		string effectDA = value.EffectDA;
		if (string.IsNullOrEmpty(effectDA))
		{
			return;
		}
		RemoveBuffEffect(delta.BuffUId);
		AActor val = ResolveTargetActor(delta.TargetFighterUId);
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("TargetFighterUId", delta.TargetFighterUId);
			buffer[1] = ("BuffUId", delta.BuffUId);
			buffer[2] = ("BuffConfigId", delta.BuffConfigId);
			instance.Warn((ELogModule)348, (ELogAuthor)78, "[BuffEffectManager] SpawnBuffEffect 目标 Actor 未就绪, 跳过挂接", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, (Nullable)null, effectDA, "DangoBrawlBuff", new EffectContext());
		if (num > 0)
		{
			EffectSystem.Instance.AttachToEffectSkeletalMesh(num, val, (Nullable)null, (EAttachmentRule)0);
			BuffEffectHandle buffEffectHandle = new BuffEffectHandle
			{
				ConfigId = delta.BuffConfigId
			};
			buffEffectHandle.Handles.Add(num);
			EffectMap[delta.BuffUId] = buffEffectHandle;
		}
	}

	private void RemoveBuffEffect(int buffUId)
	{
		if (EffectMap.Remove(buffUId, out BuffEffectHandle value))
		{
			StopEffect(value);
		}
	}

	private void StopEffect(BuffEffectHandle effectHandle)
	{
		foreach (int handle in effectHandle.Handles)
		{
			if (EffectSystem.Instance.IsValid(handle))
			{
				EffectSystem.Instance.StopEffectById(handle, "DangoBrawlBuff", immediately: false);
			}
		}
		effectHandle.Handles.Clear();
	}

	private AActor? ResolveTargetActor(int targetFighterUId)
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager == null)
		{
			return null;
		}
		bool isSelfByFighterUid = battleManager.GetIsSelfByFighterUid(targetFighterUId);
		return (AActor?)(object)battleManager.GetEntity(isSelfByFighterUid)?.GetComponent<DangoBrawlActorComponent>()?.SpawnedActor;
	}
}
