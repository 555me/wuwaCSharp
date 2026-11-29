using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class MultipleHotKeyItem : HotKeyItem
{
	private class EKeyCommonCom
	{
		public const int Layout = 0;

		public const int SingleHotKeyItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultipleHotKeyItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultipleHotKeyItem multipleHotKeyItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					multipleHotKeyItem.Layout = new GenericLayoutNew<UniTask<HotKeyTypeBase>>(multipleHotKeyItem.GetLayoutBase(0), multipleHotKeyItem.OnInitItem, multipleHotKeyItem.GetItem(1));
					multipleHotKeyItem.HotKeyViewIndex = (int)multipleHotKeyItem.OpenParam;
					UniTask val = multipleHotKeyItem.RefreshHotKey();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
	private struct _003CRefreshHotKey_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultipleHotKeyItem _003C_003E4__this;

		private Awaiter<HotKeyTypeBase[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultipleHotKeyItem multipleHotKeyItem = _003C_003E4__this;
			try
			{
				Awaiter<HotKeyTypeBase[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ed;
				}
				Nullable hotKeyViewConfig = UiNavigationConfig.Instance.GetHotKeyViewConfig(multipleHotKeyItem.HotKeyViewIndex);
				if (hotKeyViewConfig.HasValue)
				{
					HotKeyView value = hotKeyViewConfig.Value;
					if (value.FunctionButtonArrayLength <= 0)
					{
						Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "快捷键界面配置错误, 快捷键类型的数量为0", default(ReadOnlySpan<(string, object)>));
					}
					GenericLayoutNew<UniTask<HotKeyTypeBase?>>? layout = multipleHotKeyItem.Layout;
					value = hotKeyViewConfig.Value;
					layout.RebuildLayoutByDataNew(value.GetFunctionButtonArrayArray());
					val = UniTask.WhenAll<HotKeyTypeBase>((IEnumerable<UniTask<HotKeyTypeBase>>)multipleHotKeyItem.Layout.GetLayoutItemList()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HotKeyTypeBase[]>, _003CRefreshHotKey_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00ed;
				}
				goto end_IL_000e;
				IL_00ed:
				HotKeyTypeBase[] result = val.GetResult();
				if (result != null)
				{
					multipleHotKeyItem.HotKeyTypeList.Clear();
					multipleHotKeyItem.HotKeyTypeList.AddRange(result);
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

	private GenericLayoutNew<UniTask<HotKeyTypeBase?>>? Layout;

	private int HotKeyViewIndex;

	private List<HotKeyTypeBase?> HotKeyTypeList = new List<HotKeyTypeBase>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILayoutBase));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ILayoutItem<UniTask<HotKeyTypeBase?>> OnInitItem(object hotKeyTypeId, UUIItem uiItem, int index)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UniTask<HotKeyTypeBase> value = HotKeyTypeCreator.CreateHotKeyType(((UActorComponent)uiItem).GetOwner(), ((int?)hotKeyTypeId).Value, isMultiKeyItem: true);
		return new LayoutItem<UniTask<HotKeyTypeBase>>
		{
			Key = hotKeyTypeId,
			Value = value
		};
	}

	protected override void OnClear()
	{
		foreach (HotKeyTypeBase hotKeyType in HotKeyTypeList)
		{
			hotKeyType.Clear();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshHotKey_003Ed__8))]
	private UniTask RefreshHotKey()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshHotKey_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshHotKey_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override List<HotKeyComponent?> GetHotKeyComponentArray()
	{
		List<HotKeyTypeBase?> hotKeyTypeList = HotKeyTypeList;
		List<HotKeyComponent> list = new List<HotKeyComponent>();
		foreach (HotKeyTypeBase item in hotKeyTypeList)
		{
			list.AddRange(item.GetHotKeyComponents());
		}
		return list;
	}
}
