using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleSummaryTokenTabView : UiTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleSummaryTokenTabView _003C_003E4__this;

		private List<RogueResGainData> _003CtokenData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleSummaryTokenTabView rogueBattleSummaryTokenTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueBattleSummaryTokenTabView.TokenScrollView = new LoopScrollView<RogueBattleTokenGrid, RogueResGainData>(rogueBattleSummaryTokenTabView.GetLoopScrollViewComponent(0), (AUIBaseActor)((UActorComponent)rogueBattleSummaryTokenTabView.GetItem(2)).GetOwner(), rogueBattleSummaryTokenTabView.CreateItem);
					rogueBattleSummaryTokenTabView.TokenComponent = new RogueBattleTokenItem();
					_003CtokenData_003E5__2 = RogueBattleModel.Instance.GetTokenData();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						rogueBattleSummaryTokenTabView.TokenComponent.CreateThenShowByActorAsync(((UActorComponent)rogueBattleSummaryTokenTabView.GetItem(1)).GetOwner()),
						rogueBattleSummaryTokenTabView.TokenScrollView.RefreshByDataAsync(_003CtokenData_003E5__2, keepContentPosition: true)
					});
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
				if (_003CtokenData_003E5__2.Count > 0)
				{
					((ULGUIBehaviour)rogueBattleSummaryTokenTabView.GetLoopScrollViewComponent(0)).RootUIComp.Get().SetUIActive(true);
					rogueBattleSummaryTokenTabView.TokenScrollView.SelectGridProxy(0);
					rogueBattleSummaryTokenTabView.TokenComponent.Refresh(_003CtokenData_003E5__2[0], isSelected: false, 0);
					rogueBattleSummaryTokenTabView.TokenComponent.SetUiActive(visibility: true);
				}
				else
				{
					((ULGUIBehaviour)rogueBattleSummaryTokenTabView.GetLoopScrollViewComponent(0)).RootUIComp.Get().SetUIActive(false);
					rogueBattleSummaryTokenTabView.TokenComponent.SetUiActive(visibility: false);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtokenData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtokenData_003E5__2 = null;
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

	private LoopScrollView<RogueBattleTokenGrid, RogueResGainData>? TokenScrollView;

	private RogueBattleTokenItem? TokenComponent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	private RogueBattleTokenGrid CreateItem()
	{
		return new RogueBattleTokenGrid
		{
			SelectCallback = OnSelectCallback
		};
	}

	private void OnSelectCallback(int index, RogueResGainData data)
	{
		TokenComponent?.Refresh(data, isSelected: false, 0);
		TokenComponent?.SetUiActive(visibility: true);
		TokenScrollView?.SelectGridProxy(index);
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
}
