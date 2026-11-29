using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Effect;

public class KuroEffectHandle
{
	private HashSet<Action<int>>? OnFinishCallbackSet;

	private Action<int>? BeforeInitCallback;

	private Action<ELoadEffectResult, int>? EffectInitCallback;

	private Action<int>? BeforePlayCallback;

	private Action<ELoadEffectResult, int>? DynamicEffectInitCallback;

	private EffectContext? Context;

	public Func<int, bool>? OnCustomCheckOwner;

	private FKuroEffectBeforeInitCallback? _beforeInitDelegate;

	private FKuroEffectInitCallback? _initDelegate;

	private FKuroEffectBeforePlayCallback? _beforePlayDelegate;

	private FKuroEffectOnClearCallback? _clearDelegate;

	private FKuroEffectFinishCallback? _finishDelegate;

	private FKuroEffectOnClearCallback? _finishClearDelegate;

	private FKuroEffectInitCallback? _dynamicInitDelegate;

	private FKuroEffectOnClearCallback? _dynamicClearDelegate;

	private bool IsDoneInternal;

	private bool NotRecordInternal;

	private bool HasRegisterFinishCallback;

	public int Id { get; set; }

	public bool IsLoop { get; set; }

	public int OwnerEntityId => (Context?.EntityId).GetValueOrDefault();

	public void Init(EffectContext? context, Action<int>? beforeInitCallback = null, Action<ELoadEffectResult, int>? callback = null, Action<int>? beforePlayCallback = null)
	{
		Context = context;
		BeforeInitCallback = beforeInitCallback;
		EffectInitCallback = callback;
		BeforePlayCallback = beforePlayCallback;
	}

	public void OnAfterSpawn(int effectId)
	{
		Id = effectId;
		IsLoop = UKuroEffectSystemFunctionLibrary.EffectIsLoop(effectId);
		RegisterFinishCallback();
	}

	public void Clear(bool unbind = false)
	{
		UnregisterFinishCallback();
		if (unbind)
		{
			UnbindDelegates();
		}
		BeforeInitCallback = null;
		EffectInitCallback = null;
		BeforePlayCallback = null;
		DynamicEffectInitCallback = null;
		Context = null;
		OnCustomCheckOwner = null;
	}

	internal void OnSpawnDelegatesRegistered(FKuroEffectBeforeInitCallback? beforeInitDelegate, FKuroEffectInitCallback? initDelegate, FKuroEffectBeforePlayCallback? beforePlayDelegate, FKuroEffectOnClearCallback? clearDelegate)
	{
		_beforeInitDelegate = beforeInitDelegate;
		_initDelegate = initDelegate;
		_beforePlayDelegate = beforePlayDelegate;
		_clearDelegate = clearDelegate;
	}

	private void UnbindDelegates()
	{
		if (_beforeInitDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(OnBeforeInitCallback));
			_beforeInitDelegate = null;
		}
		if (_initDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<byte, int>(OnEffectInitCallback));
			_initDelegate = null;
		}
		if (_beforePlayDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(OnBeforePlayCallback));
			_beforePlayDelegate = null;
		}
		if (_clearDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnInitCallbackClear));
			_clearDelegate = null;
		}
		if (_finishDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(OnEffectFinish));
			_finishDelegate = null;
		}
		if (_finishClearDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnEffectFinishClear));
			_finishClearDelegate = null;
		}
		if (_dynamicInitDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<byte, int>(OnDynamicEffectInitCallback));
			_dynamicInitDelegate = null;
		}
		if (_dynamicClearDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnDynamicEffectInitCallbackClear));
			_dynamicClearDelegate = null;
		}
	}

	public bool CheckOwner()
	{
		if (OnCustomCheckOwner != null)
		{
			return OnCustomCheckOwner(Id);
		}
		if (Context == null)
		{
			return true;
		}
		if (Context.EntityId.HasValue && Context.EntityId != 0)
		{
			Entity val = EntitySystem.Instance.Get(Context.EntityId.Value);
			if (val == null || !((ObjectBase)val).Valid)
			{
				return false;
			}
		}
		if (Context.SourceObject != null && !((UnrealObject)Context.SourceObject).IsValid())
		{
			return false;
		}
		return true;
	}

	public bool IsDone()
	{
		return IsDoneInternal;
	}

	public void SetNotRecord(bool value)
	{
		NotRecordInternal = value;
	}

	public bool GetNotRecord()
	{
		return NotRecordInternal;
	}

	public void RegisterFinishCallback()
	{
		if (!HasRegisterFinishCallback)
		{
			HasRegisterFinishCallback = true;
			_finishDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectFinishCallback>((Delegate)new Action<int>(OnEffectFinish));
			_finishClearDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectOnClearCallback>((Delegate)new Action(OnEffectFinishClear));
			UKuroEffectSystemFunctionLibrary.AddFinishCallback(Id, ref _finishDelegate, ref _finishClearDelegate);
		}
	}

	private void UnregisterFinishCallback()
	{
		if (HasRegisterFinishCallback)
		{
			HasRegisterFinishCallback = false;
			UKuroEffectSystemFunctionLibrary.RemoveFinishCallback(Id);
			OnFinishCallbackSet?.Clear();
		}
	}

	private void OnEffectFinishClear()
	{
		if (_finishDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(OnEffectFinish));
			_finishDelegate = null;
		}
		if (_finishClearDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnEffectFinishClear));
			_finishClearDelegate = null;
		}
		if (HasRegisterFinishCallback)
		{
			UnregisterFinishCallback();
		}
	}

	private void OnEffectFinish(int handle)
	{
		if (handle != Id && Id != 0)
		{
			return;
		}
		if (OnFinishCallbackSet != null)
		{
			Action<int>[] array = new Action<int>[OnFinishCallbackSet.Count];
			OnFinishCallbackSet.CopyTo(array);
			Action<int>[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i](handle);
			}
		}
		EventSystem.Instance.Emit(EEventName.FinishEffect, Id, "KuroEffectHandle.OnAfterFinish", p3: true);
		EffectSystem.Instance.RemoveKuroEffectHandle(Id);
	}

	public void AddFinishCallback(Action<int> callback)
	{
		if (callback != null)
		{
			if (OnFinishCallbackSet == null)
			{
				OnFinishCallbackSet = new HashSet<Action<int>>();
			}
			if (!OnFinishCallbackSet.Contains(callback))
			{
				OnFinishCallbackSet.Add(callback);
			}
		}
	}

	public bool RemoveFinishCallback(Action<int> callback)
	{
		if (OnFinishCallbackSet == null)
		{
			return false;
		}
		return OnFinishCallbackSet.Remove(callback);
	}

	public void OnBeforeInitCallback(int handle)
	{
		if (handle == Id || Id == 0)
		{
			BeforeInitCallback?.Invoke(handle);
		}
	}

	public void OnEffectInitCallback(byte result, int handle)
	{
		if (handle == Id || Id == 0)
		{
			EffectInitCallback?.Invoke((ELoadEffectResult)result, handle);
		}
	}

	public void OnBeforePlayCallback(int handle)
	{
		if (handle == Id || Id == 0)
		{
			IsDoneInternal = true;
			BeforePlayCallback?.Invoke(handle);
			EventSystem.Instance.Emit(EEventName.BeforePlayEffect, Id, "KuroEffectHandle.OnBeforePlay");
		}
	}

	public void OnInitCallbackClear()
	{
		if (_beforeInitDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(OnBeforeInitCallback));
			_beforeInitDelegate = null;
		}
		if (_initDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<byte, int>(OnEffectInitCallback));
			_initDelegate = null;
		}
		if (_beforePlayDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(OnBeforePlayCallback));
			_beforePlayDelegate = null;
		}
		if (_clearDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnInitCallbackClear));
			_clearDelegate = null;
		}
		BeforeInitCallback = null;
		EffectInitCallback = null;
		BeforePlayCallback = null;
	}

	public void RegisterDynamicEffectInitCallback(Action<ELoadEffectResult, int> callback)
	{
		if (_dynamicInitDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<byte, int>(OnDynamicEffectInitCallback));
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnDynamicEffectInitCallbackClear));
			_dynamicInitDelegate = null;
			_dynamicClearDelegate = null;
		}
		DynamicEffectInitCallback = callback;
		_dynamicInitDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectInitCallback>((Delegate)new Action<byte, int>(OnDynamicEffectInitCallback));
		_dynamicClearDelegate = DelegateUtils.ToManualReleaseDelegate<FKuroEffectOnClearCallback>((Delegate)new Action(OnDynamicEffectInitCallbackClear));
		UKuroEffectSystemFunctionLibrary.DynamicRegisterSpawnCallback(Id, ref _dynamicInitDelegate, ref _dynamicClearDelegate);
	}

	private void OnDynamicEffectInitCallback(byte result, int handle)
	{
		if (handle == Id || Id == 0)
		{
			DynamicEffectInitCallback?.Invoke((ELoadEffectResult)result, handle);
		}
	}

	private void OnDynamicEffectInitCallbackClear()
	{
		if (_dynamicInitDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<byte, int>(OnDynamicEffectInitCallback));
			_dynamicInitDelegate = null;
		}
		if (_dynamicClearDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnDynamicEffectInitCallbackClear));
			_dynamicClearDelegate = null;
		}
		DynamicEffectInitCallback = null;
	}
}
