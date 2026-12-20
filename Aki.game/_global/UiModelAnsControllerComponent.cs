using System;
using System.Collections.Generic;

public class UiModelAnsControllerComponent : UiModelComponentBase
{
	private readonly Dictionary<Type, AnsContextSet<UiAnsContextBase>> AnsContextMap = new Dictionary<Type, AnsContextSet<UiAnsContextBase>>();

	private readonly Dictionary<Type, AnsContextTrigger> AnsContextTriggerMap = new Dictionary<Type, AnsContextTrigger>();

	private readonly AnsContextSet<UiAnsContextBase> CurAnsSet = new AnsContextSet<UiAnsContextBase>();

	protected override void OnInit()
	{
		NeedTick = true;
	}

	public void RegisterAnsTrigger(Type ansContextType, Action<UiAnsContextBase> ansBeginCallBack, Action<UiAnsContextBase> ansEndCallBack, Action<UiAnsContextBase>? ansEffectPreHideCallBack = null, Action<UiAnsContextBase>? ansEffectPreHideRevertCallBack = null)
	{
		AnsContextTriggerMap[ansContextType] = new AnsContextTrigger(ansBeginCallBack, ansEndCallBack, ansEffectPreHideCallBack, ansEffectPreHideRevertCallBack);
	}

	public void AddAns(UiAnsContextBase value)
	{
		if (!AnsContextMap.TryGetValue(value.GetType(), out AnsContextSet<UiAnsContextBase> value2))
		{
			value2 = new AnsContextSet<UiAnsContextBase>();
			AnsContextMap[value.GetType()] = value2;
		}
		UiAnsContextBase uiAnsContextBase = value2.Has(value);
		bool flag = uiAnsContextBase != null;
		if (uiAnsContextBase == null)
		{
			value2.Add(value);
			uiAnsContextBase = value;
		}
		TryPushAnsContext(uiAnsContextBase);
		uiAnsContextBase.ExistCount++;
		if (flag && uiAnsContextBase.ExistCount == 1 && UiModelUtil.NeedPreHideAnsEffectOnEnd(uiAnsContextBase) && AnsContextTriggerMap.TryGetValue(uiAnsContextBase.GetType(), out AnsContextTrigger value3))
		{
			value3.OnEffectPreHideRevert?.Invoke(uiAnsContextBase);
		}
		if (uiAnsContextBase is UiEffectAnsContext uiEffectAnsContext)
		{
			uiEffectAnsContext.SetEndReason(interrupted: false);
		}
	}

	public void ReduceAns(UiAnsContextBase value, bool interrupted = false, bool beforeDelayedEndStart = false)
	{
		if (!AnsContextMap.TryGetValue(value.GetType(), out AnsContextSet<UiAnsContextBase> value2))
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "Ans不成对,Set不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UiAnsContextBase uiAnsContextBase = value2.Has(value);
		if (uiAnsContextBase == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "Ans不成对,查找不到对应的AnsContext", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int existCount = uiAnsContextBase.ExistCount;
		if (existCount <= 0)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "Ans不成对,Ans数量为0,无法减少", new ReadOnlySpan<(string, object)>(("AnsCount", (object)existCount)));
			return;
		}
		TryPushAnsContext(uiAnsContextBase);
		uiAnsContextBase.ExistCount--;
		if (uiAnsContextBase is UiEffectAnsContext uiEffectAnsContext)
		{
			uiEffectAnsContext.SetEndReason(interrupted, beforeDelayedEndStart);
		}
		if (uiAnsContextBase.ExistCount == 0 && UiModelUtil.NeedPreHideAnsEffectOnEnd(uiAnsContextBase) && AnsContextTriggerMap.TryGetValue(uiAnsContextBase.GetType(), out AnsContextTrigger value3))
		{
			value3.OnEffectPreHide?.Invoke(uiAnsContextBase);
		}
	}

	private void TryPushAnsContext(UiAnsContextBase ansContext)
	{
		if (CurAnsSet.Has(ansContext) == null)
		{
			CurAnsSet.Add(ansContext);
			ansContext.CacheCount = ansContext.ExistCount;
		}
	}

	public override void Tick(float deltaTime)
	{
		HashSet<UiAnsContextBase> contextSet = CurAnsSet.ContextSet;
		if (contextSet.Count <= 0)
		{
			return;
		}
		foreach (UiAnsContextBase item in contextSet)
		{
			int cacheCount = item.CacheCount;
			int existCount = item.ExistCount;
			if (cacheCount == 0 && existCount > 0)
			{
				if (AnsContextTriggerMap.TryGetValue(item.GetType(), out AnsContextTrigger value))
				{
					value.OnBegin(item);
				}
			}
			else if (cacheCount > 0 && existCount == 0)
			{
				Type type = item.GetType();
				if (AnsContextTriggerMap.TryGetValue(type, out AnsContextTrigger value2))
				{
					value2.OnEnd(item);
				}
				if (AnsContextMap.TryGetValue(type, out AnsContextSet<UiAnsContextBase> value3))
				{
					value3.Delete(item);
				}
			}
		}
		CurAnsSet.Clear();
	}

	public void ClearAnsContexts(Type type)
	{
		if (!AnsContextMap.Remove(type, out AnsContextSet<UiAnsContextBase> value))
		{
			return;
		}
		foreach (UiAnsContextBase item in value.ContextSet)
		{
			CurAnsSet.Delete(item);
		}
	}

	public AnsContextSet<UiAnsContextBase> GetAnsContextSet(Type type)
	{
		if (!AnsContextMap.TryGetValue(type, out AnsContextSet<UiAnsContextBase> value))
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "获取AnsContextSet失败, Set不存在", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
			return new AnsContextSet<UiAnsContextBase>();
		}
		return value;
	}
}
