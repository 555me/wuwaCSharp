using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FullScreenPanel : BattleChildViewPanel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddFullScreenNiagaraItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<FullScreenNiagaraItem> _003C_003Et__builder;

		public FullScreenPanel _003C_003E4__this;

		public long uniqueId;

		public string niagaraPath;

		private FullScreenNiagaraItem _003CfullScreenNiagaraItem_003E5__2;

		private Awaiter<FullScreenNiagaraItem> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FullScreenPanel fullScreenPanel = _003C_003E4__this;
			FullScreenNiagaraItem result2;
			try
			{
				Awaiter<bool> val;
				Awaiter<FullScreenNiagaraItem> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0158;
					}
					_003CfullScreenNiagaraItem_003E5__2 = fullScreenPanel.GetFullScreenNiagaraItem(uniqueId);
					if (_003CfullScreenNiagaraItem_003E5__2 != null)
					{
						goto IL_00ae;
					}
					fullScreenPanel.AddPendingDisplay(uniqueId);
					val2 = fullScreenPanel.NewFullScreenNiagaraItem(uniqueId).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<FullScreenNiagaraItem>, _003CAddFullScreenNiagaraItem_003Ed__14>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				FullScreenNiagaraItem result = val2.GetResult();
				_003CfullScreenNiagaraItem_003E5__2 = result;
				goto IL_00ae;
				IL_0158:
				val.GetResult();
				if (_003CfullScreenNiagaraItem_003E5__2.GetRootItem() == null)
				{
					result2 = null;
				}
				else
				{
					_003CfullScreenNiagaraItem_003E5__2.SetVisible(bVisible: true);
					result2 = _003CfullScreenNiagaraItem_003E5__2;
				}
				goto end_IL_000e;
				IL_00ae:
				bool flag = fullScreenPanel.IsPendingDisplay(uniqueId);
				fullScreenPanel.RemovePendingDisplay(uniqueId);
				if (flag)
				{
					fullScreenPanel.FullScreenNiagaraItemMap[uniqueId] = _003CfullScreenNiagaraItem_003E5__2;
					val = _003CfullScreenNiagaraItem_003E5__2.LoadNiagara(niagaraPath).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAddFullScreenNiagaraItem_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0158;
				}
				_003CfullScreenNiagaraItem_003E5__2.Destroy();
				result2 = null;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfullScreenNiagaraItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfullScreenNiagaraItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewFullScreenNiagaraItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<FullScreenNiagaraItem> _003C_003Et__builder;

		public FullScreenPanel _003C_003E4__this;

		private Awaiter<FullScreenNiagaraItem> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FullScreenPanel fullScreenPanel = _003C_003E4__this;
			FullScreenNiagaraItem result;
			try
			{
				Awaiter<FullScreenNiagaraItem> val;
				if (num != 0)
				{
					val = fullScreenPanel.NewDynamicChildViewByResourceId<FullScreenNiagaraItem>(fullScreenPanel.RootItem, "UiItem_FullScreenNiagara", bFromPool: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<FullScreenNiagaraItem>, _003CNewFullScreenNiagaraItem_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly Dictionary<long, FullScreenNiagaraItem> FullScreenNiagaraItemMap = new Dictionary<long, FullScreenNiagaraItem>();

	private readonly HashSet<long> PendingDisplayUniqueIdSet = new HashSet<long>();

	private AUIContainerActor? ScreenEffectFightRoot;

	public override void InitializeTemp()
	{
		AddScreenEffectFightRoot();
	}

	public override void Reset()
	{
		ClearFullScreenNiagaraItem();
		RemoveScreenEffectFightRoot();
		base.Reset();
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnAddFullScreenEffect, (Delegate)new Action<FullScreenEffectHandle>(OnAddFullScreenEffect));
		EventSystem.Instance.Add(EEventName.OnRemoveFullScreenEffect, (Delegate)new Action<FullScreenEffectHandle>(OnRemoveFullScreenEffect));
		EventSystem.Instance.Add(EEventName.OnClearFullScreenEffect, (Action)OnClearFullScreenEffect);
		EventSystem.Instance.Add(EEventName.OnChangeFullScreenNiagaraFloatParameter, (Delegate)new Action<long, string, float>(OnChangeFullScreenNiagaraFloatParameter));
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnAddFullScreenEffect, (Delegate)new Action<FullScreenEffectHandle>(OnAddFullScreenEffect));
		EventSystem.Instance.Remove(EEventName.OnRemoveFullScreenEffect, (Delegate)new Action<FullScreenEffectHandle>(OnRemoveFullScreenEffect));
		EventSystem.Instance.Remove(EEventName.OnClearFullScreenEffect, (Action)OnClearFullScreenEffect);
		EventSystem.Instance.Remove(EEventName.OnChangeFullScreenNiagaraFloatParameter, (Delegate)new Action<long, string, float>(OnChangeFullScreenNiagaraFloatParameter));
	}

	private void OnAddFullScreenEffect(FullScreenEffectHandle fullScreenEffectHandle)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		long uniqueId = fullScreenEffectHandle.UniqueId;
		string niagaraPath = fullScreenEffectHandle.NiagaraPath;
		UniTaskExtensions.ContinueWith<FullScreenNiagaraItem>(AddFullScreenNiagaraItem(uniqueId, niagaraPath), (Action<FullScreenNiagaraItem>)((FullScreenNiagaraItem fullScreenNiagaraItem) =>
		{
			if (fullScreenNiagaraItem == null)
			{
				return;
			}
			foreach (var (key, value) in fullScreenEffectHandle.GetFloatParameterMap())
			{
				fullScreenNiagaraItem.SetNiagaraFloatValue(key, value);
			}
		}));
	}

	private void OnRemoveFullScreenEffect(FullScreenEffectHandle fullScreenEffectHandle)
	{
		long uniqueId = fullScreenEffectHandle.UniqueId;
		RemovePendingDisplay(uniqueId);
		RemoveFullScreenNiagaraItem(uniqueId);
	}

	private void OnClearFullScreenEffect()
	{
		ClearFullScreenNiagaraItem();
	}

	private void OnChangeFullScreenNiagaraFloatParameter(long uniqueId, string key, float value)
	{
		GetFullScreenNiagaraItem(uniqueId)?.SetNiagaraFloatValue(key, value);
	}

	private void AddPendingDisplay(long uniqueId)
	{
		PendingDisplayUniqueIdSet.Add(uniqueId);
	}

	private void RemovePendingDisplay(long uniqueId)
	{
		PendingDisplayUniqueIdSet.Remove(uniqueId);
	}

	private bool IsPendingDisplay(long uniqueId)
	{
		return PendingDisplayUniqueIdSet.Contains(uniqueId);
	}

	[AsyncStateMachine(typeof(_003CAddFullScreenNiagaraItem_003Ed__14))]
	private UniTask<FullScreenNiagaraItem?> AddFullScreenNiagaraItem(long uniqueId, string niagaraPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CAddFullScreenNiagaraItem_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<FullScreenNiagaraItem>.Create();
		obj._003C_003E4__this = this;
		obj.uniqueId = uniqueId;
		obj.niagaraPath = niagaraPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddFullScreenNiagaraItem_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool RemoveFullScreenNiagaraItem(long uniqueId)
	{
		FullScreenNiagaraItem fullScreenNiagaraItem = GetFullScreenNiagaraItem(uniqueId);
		if (fullScreenNiagaraItem == null)
		{
			return false;
		}
		fullScreenNiagaraItem.Destroy();
		FullScreenNiagaraItemMap.Remove(uniqueId);
		return true;
	}

	[AsyncStateMachine(typeof(_003CNewFullScreenNiagaraItem_003Ed__16))]
	private UniTask<FullScreenNiagaraItem> NewFullScreenNiagaraItem(long cueId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFullScreenNiagaraItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<FullScreenNiagaraItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFullScreenNiagaraItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FullScreenNiagaraItem? GetFullScreenNiagaraItem(long cueId)
	{
		return FullScreenNiagaraItemMap.GetValueOrDefault(cueId);
	}

	private void ClearFullScreenNiagaraItem()
	{
		if (FullScreenNiagaraItemMap.Count <= 0)
		{
			return;
		}
		foreach (FullScreenNiagaraItem value in FullScreenNiagaraItemMap.Values)
		{
			value.Reset();
		}
		FullScreenNiagaraItemMap.Clear();
		PendingDisplayUniqueIdSet.Clear();
	}

	private void AddScreenEffectFightRoot()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		BP_ScreenEffectSystem_C instance = ScreenEffectSystem.GetInstance();
		if (((UnrealObject)instance).IsValid())
		{
			instance.GetScreenEffectFightRoot(ref ScreenEffectFightRoot);
			AUIContainerActor? screenEffectFightRoot = ScreenEffectFightRoot;
			if (screenEffectFightRoot != null)
			{
				((AActor)screenEffectFightRoot).K2_AttachRootComponentTo((USceneComponent)(object)RootItem, default(FName), (EAttachLocation)0, true);
			}
			ScreenEffectModel.Instance.SetFightRootInited(isInit: true);
		}
	}

	private void RemoveScreenEffectFightRoot()
	{
		AUIContainerActor? screenEffectFightRoot = ScreenEffectFightRoot;
		if (screenEffectFightRoot != null && ((UnrealObject)screenEffectFightRoot).IsValid())
		{
			((AActor)ScreenEffectFightRoot).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		}
		ScreenEffectFightRoot = null;
		ScreenEffectModel.Instance.SetFightRootInited(isInit: false);
	}
}
