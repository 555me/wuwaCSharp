using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.Effect;

public class ItemInspectEffectCenter
{
	private readonly Dictionary<EInteractEffectType, ItemInspectEffectDefine> EffectMap = new Dictionary<EInteractEffectType, ItemInspectEffectDefine>();

	private readonly HashSet<ItemInspectEffectBase> ExecutingEffectSet = new HashSet<ItemInspectEffectBase>();

	private Action? OnExecuteEffectsFinish;

	private TimerHandle? ProtectHandle;

	public void Init()
	{
		RegisterEffect((EInteractEffectType)0, () => new ItemInspectEffectModifyTipText(), repeatable: true);
		RegisterEffect((EInteractEffectType)1, () => new ItemInspectEffectPlayPerform());
		RegisterEffect((EInteractEffectType)2, () => new ItemInspectEffectTriggerDialogues(), repeatable: true);
		RegisterEffect((EInteractEffectType)3, () => new ItemInspectEffectTriggerVoiceDialogues(), repeatable: true);
	}

	private void RegisterEffect(EInteractEffectType type, Func<ItemInspectEffectBase> effectClass, bool repeatable = false)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		ItemInspectEffectDefine itemInspectEffectDefine = new ItemInspectEffectDefine();
		itemInspectEffectDefine.Init(effectClass, repeatable);
		EffectMap[type] = itemInspectEffectDefine;
	}

	public void ExecuteEffects(List<IInteractEffect> effectConfigs, bool isChecked, float protectTime, Action? onFinish = null)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		ClearEffects();
		foreach (IInteractEffect effectConfig in effectConfigs)
		{
			if (EffectMap.TryGetValue(effectConfig.Type, out ItemInspectEffectDefine value) && (!isChecked || value.IsRepeatable()))
			{
				ItemInspectEffectBase effect = value.GetEffect();
				ExecutingEffectSet.Add(effect);
				effect.ExecuteEffect(effectConfig, OnExecuteEffectFinish);
			}
		}
		if (protectTime > 0f)
		{
			ProtectHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ProtectHandle = null;
				CheckFinish();
			}), protectTime * 1000f, (Stat)null, (string)null, true, 1f);
		}
		OnExecuteEffectsFinish = onFinish;
		CheckFinish();
	}

	public void ClearEffects()
	{
		ExecutingEffectSet.Clear();
		TimerHandle? protectHandle = ProtectHandle;
		if (protectHandle != null)
		{
			protectHandle.Remove();
		}
		ProtectHandle = null;
		OnExecuteEffectsFinish = null;
	}

	private void OnExecuteEffectFinish(bool result, ItemInspectEffectBase effect)
	{
		ExecutingEffectSet.Remove(effect);
		CheckFinish();
	}

	private void CheckFinish()
	{
		if (ExecutingEffectSet.Count == 0 && ProtectHandle == null)
		{
			OnExecuteEffectsFinish?.Invoke();
			OnExecuteEffectsFinish = null;
		}
	}
}
