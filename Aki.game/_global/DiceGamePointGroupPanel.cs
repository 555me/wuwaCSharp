using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGamePointGroupPanel : GridProxyAbstract<DiceGamePointGroupData>
{
	private enum EComponents
	{
		NameText,
		DescriptionText,
		RowLayout,
		RowTemplate
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePointGroupPanel _003C_003E4__this;

		public DiceGamePointGroupData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePointGroupPanel diceGamePointGroupPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ac;
				}
				diceGamePointGroupPanel.SetConfigText(0, data.NameKey);
				diceGamePointGroupPanel.SetConfigText(1, data.DescriptionKey);
				if (diceGamePointGroupPanel.Rows != null)
				{
					UniTask val2 = diceGamePointGroupPanel.Rows.RefreshByDataAsync(data.Rows);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00ac;
				}
				goto end_IL_000e;
				IL_00ac:
				val.GetResult();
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

	private GenericLayout<DiceGamePointRowPanel, DiceGamePointRowData>? Rows;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIGridLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)RootItem).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIVerticalLayout.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIVerticalLayout) ? componentByClass : null);
		if (obj != null)
		{
			((UUIVerticalLayout)obj).SetHeightFitToChildren(true);
		}
		if (obj != null)
		{
			((UUIVerticalLayout)obj).SetExpendChildrenHeight(false);
		}
		UUIGridLayout gridLayout = GetGridLayout(2);
		gridLayout.SetHeightFitToChildren(true);
		Func<DiceGamePointRowPanel> gridProxyCreateFunction = CreateRowPanel;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		Rows = new GenericLayout<DiceGamePointRowPanel, DiceGamePointRowData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public override void Refresh(DiceGamePointGroupData data, bool isSelected, int gridIndex)
	{
		SetConfigText(0, data.NameKey);
		SetConfigText(1, data.DescriptionKey);
		Rows?.RefreshByData(data.Rows);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__5))]
	public override UniTask RefreshAsync(DiceGamePointGroupData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Clear()
	{
		Rows?.RefreshByData(Array.Empty<DiceGamePointRowData>());
	}

	public override object GetKey(DiceGamePointGroupData data, int gridIndex)
	{
		return data.Id;
	}

	protected override void OnBeforeDestroy()
	{
		Rows = null;
	}

	private void SetConfigText(int component, string value)
	{
		UUIText text = GetText(component);
		bool flag = !string.IsNullOrEmpty(value);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text, value);
		}
	}

	private DiceGamePointRowPanel CreateRowPanel()
	{
		return new DiceGamePointRowPanel();
	}
}
