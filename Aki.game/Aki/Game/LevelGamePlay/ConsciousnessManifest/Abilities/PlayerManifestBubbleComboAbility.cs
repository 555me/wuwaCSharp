using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

internal sealed class PlayerManifestBubbleComboAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : PlayerManifestAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly Dictionary<long, int> _cueHandles = new Dictionary<long, int>();

	private BaseGameplayCueComponent? _cueComponent;

	private int? _currentStage;

	public override void OnActivated(Entity entity)
	{
		_cueComponent = entity.GetComponent<BaseGameplayCueComponent>();
		EventSystem.Instance.AddWithTarget<BPE_BubbleColor, int>(entity, EEventName.ConsciousnessManifestBubbleShotSettled, OnShotSettled);
		EventSystem.Instance.AddWithTarget(entity, EEventName.ConsciousnessManifestBubbleColorSelect, RefreshStageCues);
		RefreshStageCues();
	}

	private void OnShotSettled(BPE_BubbleColor color, int eliminatedCount)
	{
		ConsciousnessManifestContext context = Component.Context;
		if (context.IsActive && context.ActiveProfile is PDA_ConsciousnessManifestBubbleEnergyProfile_C pDA_ConsciousnessManifestBubbleEnergyProfile_C && !(context.UniversalBubbleRemainingMilliseconds > 0f) && color != context.UniversalBubbleColor)
		{
			if (eliminatedCount < pDA_ConsciousnessManifestBubbleEnergyProfile_C.UniversalBubbleMinEliminateCount)
			{
				context.BubbleConsecutiveSuccessCount = 0;
				RefreshStageCues();
			}
			else if (++context.BubbleConsecutiveSuccessCount < pDA_ConsciousnessManifestBubbleEnergyProfile_C.RequiredConsecutiveSuccesses)
			{
				RefreshStageCues();
			}
			else
			{
				context.BubbleConsecutiveSuccessCount = 0;
				context.UniversalBubbleRemainingMilliseconds = pDA_ConsciousnessManifestBubbleEnergyProfile_C.UniversalBubbleDurationSeconds * 1000f;
				ConsciousnessManifestBubbleColorUtils.Instance.Refresh(((EntityComponent)Component).Entity, context);
			}
		}
	}

	private void RefreshStageCues()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		ConsciousnessManifestContext context = Component.Context;
		if (!context.IsActive || !(context.ActiveProfile is PDA_ConsciousnessManifestBubbleEnergyProfile_C pDA_ConsciousnessManifestBubbleEnergyProfile_C))
		{
			return;
		}
		int num = ((context.UniversalBubbleRemainingMilliseconds > 0f) ? (-1) : context.BubbleConsecutiveSuccessCount);
		if (_currentStage == num)
		{
			return;
		}
		_currentStage = num;
		if (_cueComponent == null)
		{
			return;
		}
		HashSet<long> hashSet = new HashSet<long>();
		if (num == -1)
		{
			Enumerator<long> enumerator = pDA_ConsciousnessManifestBubbleEnergyProfile_C.UniversalBubbleGameplayCueIds.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					long current = enumerator.Current;
					if (current > 0)
					{
						hashSet.Add(current);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		else if (num < pDA_ConsciousnessManifestBubbleEnergyProfile_C.ComboStageGameplayCues.Num())
		{
			Enumerator<long> enumerator = pDA_ConsciousnessManifestBubbleEnergyProfile_C.ComboStageGameplayCues[num].GameplayCueIds.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					long current2 = enumerator.Current;
					if (current2 > 0)
					{
						hashSet.Add(current2);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		KeyValuePair<long, int>[] array = NoLinq.ToArray<KeyValuePair<long, int>>((IEnumerable<KeyValuePair<long, int>>)_cueHandles);
		for (int i = 0; i < array.Length; i++)
		{
			var (num4, num5) = array[i];
			if (!hashSet.Contains(num4) || _cueComponent.GetCueByHandle(num5) == null)
			{
				_cueComponent.RemoveCueByHandle(num5);
				_cueHandles.Remove(num4);
			}
		}
		foreach (long item in hashSet)
		{
			if (!_cueHandles.ContainsKey(item))
			{
				int num6 = _cueComponent.AddCue(item);
				if (num6 != 0)
				{
					_cueHandles.Add(item, num6);
				}
			}
		}
	}

	private void ClearStageCues()
	{
		foreach (int value in _cueHandles.Values)
		{
			_cueComponent?.RemoveCueByHandle(value);
		}
		_cueHandles.Clear();
		_cueComponent = null;
		_currentStage = null;
	}

	public override void OnDeactivated(Entity entity)
	{
		EventSystem.Instance.RemoveWithTarget<BPE_BubbleColor, int>(entity, EEventName.ConsciousnessManifestBubbleShotSettled, OnShotSettled);
		EventSystem.Instance.RemoveWithTarget(entity, EEventName.ConsciousnessManifestBubbleColorSelect, RefreshStageCues);
		ClearStageCues();
		Component.Context.BubbleConsecutiveSuccessCount = 0;
	}

	public override void OnDestroy(Entity entity)
	{
		ClearStageCues();
		base.OnDestroy(entity);
	}
}
