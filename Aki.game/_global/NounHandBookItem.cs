using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class NounHandBookItem : UiPanelBase, IDynamicScrollItem<HandBookNounDynamicData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NounHandBookItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NounHandBookItem nounHandBookItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d7;
					}
					val2 = nounHandBookItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = nounHandBookItem.InitChildItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_00d7;
				IL_00d7:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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
	private struct _003CInitChildItem_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NounHandBookItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NounHandBookItem nounHandBookItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					nounHandBookItem.HandBookNounToggleItem = new HandBookNounToggleItem();
					nounHandBookItem.AddChild(nounHandBookItem.HandBookNounToggleItem);
					nounHandBookItem.HandBookNounDesItem = new HandBookNounDesItem();
					nounHandBookItem.AddChild(nounHandBookItem.HandBookNounDesItem);
					UUIItem item = nounHandBookItem.GetItem(0);
					item.SetUIActive(false);
					UUIItem item2 = nounHandBookItem.GetItem(1);
					item2.SetUIActive(false);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						nounHandBookItem.HandBookNounToggleItem.CreateByActorAsync(((UActorComponent)item).GetOwner()),
						nounHandBookItem.HandBookNounDesItem.CreateByActorAsync(((UActorComponent)item2).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChildItem_003Ed__5>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				if (nounHandBookItem.OnToggleCallback != null)
				{
					nounHandBookItem.HandBookNounToggleItem.BindToggleCallback(nounHandBookItem.OnToggleCallback);
				}
				if (nounHandBookItem.OnChildToggleCallback != null)
				{
					nounHandBookItem.HandBookNounDesItem.BindChildToggleCallback(nounHandBookItem.OnChildToggleCallback);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	private HandBookNounToggleItem? HandBookNounToggleItem;

	private HandBookNounDesItem? HandBookNounDesItem;

	private TNounToggleFunction? OnToggleCallback;

	private TChildNounToggleFunction? OnChildToggleCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitChildItem_003Ed__5))]
	private UniTask InitChildItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChildItem_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChildItem_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public AUIBaseActor GetUsingItem(HandBookNounDynamicData data)
	{
		if (data.HandBookNounConfigId.HasValue && data.HandBookNounConfigId != 0)
		{
			AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
			return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		}
		AActor owner2 = ((UActorComponent)GetItem(0)).GetOwner();
		return (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
	}

	public void ClearItem()
	{
		Destroy();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	public void Update(HandBookNounDynamicData data, int gridIndex)
	{
		if (HandBookNounDesItem != null)
		{
			HandBookNounDesItem.SetUiActive(visibility: false);
		}
		if (HandBookNounToggleItem != null)
		{
			HandBookNounToggleItem.SetUiActive(visibility: false);
		}
		if (RootItem != null)
		{
			RootItem.SetAlpha(1f);
		}
		if (data.HandBookNounConfigId.HasValue && data.HandBookNounConfigId != 0)
		{
			if (HandBookNounDesItem != null)
			{
				HandBookNounDesItem.SetUiActive(visibility: true);
				HandBookNounDesItem.Refresh(data.HandBookNounConfigId.Value, data.IsShowContent);
			}
		}
		else if (data.HandBookCommonItemData != null && HandBookNounToggleItem != null)
		{
			HandBookNounToggleItem.SetUiActive(visibility: true);
			HandBookNounToggleItem.Refresh(data.HandBookCommonItemData, data.IsShowContent);
		}
	}

	public void RefreshNewState()
	{
		if (HandBookNounToggleItem != null)
		{
			HandBookNounToggleItem.RefreshNewState();
		}
		if (HandBookNounDesItem != null)
		{
			HandBookNounDesItem.RefreshNewState();
		}
	}

	public void BindChildToggleCallback(TChildNounToggleFunction toggleFunction)
	{
		OnChildToggleCallback = toggleFunction;
		if (HandBookNounDesItem != null)
		{
			HandBookNounDesItem.BindChildToggleCallback(toggleFunction);
		}
	}

	public void BindToggleCallback(TNounToggleFunction toggleFunction)
	{
		OnToggleCallback = toggleFunction;
		if (HandBookNounToggleItem != null)
		{
			HandBookNounToggleItem.BindToggleCallback(toggleFunction);
		}
	}
}
