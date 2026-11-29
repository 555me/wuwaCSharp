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

public class FloroRanchDebugInfoItem : UiPanelBase, IGridProxy<string>
{
	private class EComponent
	{
		public const int Text = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private void MoveNext()
		{
			try
			{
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

	public IScrollViewDelegate<IGridProxy<string>, string>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(string data, bool isSelected, int gridIndex)
	{
		GetText(0).SetText(data, true);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__15))]
	public UniTask RefreshAsync(string data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object? GetKey(string data, int gridIndex)
	{
		return null;
	}
}
