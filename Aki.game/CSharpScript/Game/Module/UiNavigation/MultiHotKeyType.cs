using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class MultiHotKeyType : HotKeyTypeBase
{
	private class EMultiHotKeyType
	{
		public const int HotKey = 0;

		public const int Layout = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiHotKeyType _003C_003E4__this;

		private Awaiter<HotKeyComponent[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiHotKeyType multiHotKeyType = _003C_003E4__this;
			try
			{
				Awaiter<HotKeyComponent[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				UUILayoutBase layoutBase = multiHotKeyType.GetLayoutBase(1);
				if (layoutBase != null)
				{
					multiHotKeyType.Layout = new GenericLayoutNew<UniTask<HotKeyComponent>>(layoutBase, multiHotKeyType.OnInitItem, multiHotKeyType.GetItem(0));
					int[] data = multiHotKeyType.OpenParam as int[];
					multiHotKeyType.Layout.RebuildLayoutByDataNew(data);
					val = UniTask.WhenAll<HotKeyComponent>((IEnumerable<UniTask<HotKeyComponent>>)multiHotKeyType.Layout.GetLayoutItemList()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotKeyComponent[]>, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00c7;
				}
				goto end_IL_000e;
				IL_00c7:
				HotKeyComponent[] result = val.GetResult();
				if (result != null)
				{
					multiHotKeyType.HotKeyComponentList.AddRange(result);
				}
				end_IL_000e:;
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

	protected GenericLayoutNew<UniTask<HotKeyComponent?>> Layout;

	private List<HotKeyComponent?> HotKeyComponentList = new List<HotKeyComponent>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ILayoutItem<UniTask<HotKeyComponent?>>? OnInitItem(object hotKeyMapId, UUIItem uiItem, int index)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)uiItem).GetOwner();
		if (owner == null)
		{
			return null;
		}
		UniTask<HotKeyComponent> value = HotKeyItemFactory.CreateHotKeyComponent(owner, (int)hotKeyMapId, this);
		return new LayoutItem<UniTask<HotKeyComponent>>
		{
			Key = hotKeyMapId,
			Value = value
		};
	}

	protected override void OnClear()
	{
		foreach (HotKeyComponent hotKeyComponent in HotKeyComponentList)
		{
			hotKeyComponent?.Clear();
		}
	}

	public override List<HotKeyComponent?> GetHotKeyComponents()
	{
		return HotKeyComponentList;
	}

	public override void KeyItemNotifySetActive(bool value)
	{
		bool active = false;
		foreach (HotKeyComponent hotKeyComponent in HotKeyComponentList)
		{
			if (hotKeyComponent != null && hotKeyComponent.IsHotKeyActive())
			{
				active = true;
				break;
			}
		}
		SetActive(active);
	}
}
