using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AdviceExpressionView : UiViewBase
{
	private static class EComponents
	{
		public const int ExpressionScroller = 0;

		public const int ExpressionItem = 1;

		public const int HoriGroupScroller = 2;

		public const int HoriGroupItem = 3;

		public const int CancelBtn = 4;

		public const int ConfirmBtn = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdviceExpressionView _003C_003E4__this;

		private IReadOnlyList<ChatExpressionGroup> _003Cconfigs_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdviceExpressionView adviceExpressionView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				}
				UUIItem? item = adviceExpressionView.GetItem(1);
				AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				AUIBaseActor gridActor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
				adviceExpressionView.ExpressionScrollView = new LoopScrollView<AdviceExpressionItem, ChatExpression>(adviceExpressionView.GetLoopScrollViewComponent(0), gridActor, adviceExpressionView.OnGridProxyCreate);
				adviceExpressionView.TabGroup = new TabComponent<AdviceExpressionSwitchItem>(((ULGUIBehaviour)adviceExpressionView.GetHorizontalLayout(2)).GetRootComponent(), adviceExpressionView.TabItemProxyCreate, adviceExpressionView.ToggleCallBack, adviceExpressionView.GetItem(3));
				AdviceModel.Instance.PreSelectExpressionId = AdviceModel.Instance.CurrentExpressionId;
				_003Cconfigs_003E5__2 = ChatConfig.Instance.GetAllExpressionGroupConfig();
				if (_003Cconfigs_003E5__2 != null && adviceExpressionView.TabGroup != null)
				{
					int count = _003Cconfigs_003E5__2.Count;
					UniTask val2 = adviceExpressionView.TabGroup.RefreshTabItemByLengthAsync(count);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0129;
				}
				goto end_IL_000e;
				IL_0129:
				val.GetResult();
				int num2 = adviceExpressionView.FindExpressionGroupId();
				int index = 0;
				ChatExpressionGroup val3;
				for (int i = 0; i < _003Cconfigs_003E5__2.Count; i++)
				{
					val3 = _003Cconfigs_003E5__2[i];
					if (val3.Id == num2)
					{
						index = i;
						break;
					}
				}
				adviceExpressionView.UpdateTabs();
				adviceExpressionView.TabGroup.SelectToggleByIndex(index);
				val3 = _003Cconfigs_003E5__2[index];
				adviceExpressionView.UpdateExpressions(val3.Id);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfigs_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfigs_003E5__2 = null;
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

	private LoopScrollView<AdviceExpressionItem, ChatExpression>? ExpressionScrollView;

	private TabComponent<AdviceExpressionSwitchItem>? TabGroup;

	public AdviceExpressionView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickCancelBtn)),
			(5, new Action(OnClickConfirmBtn))
		};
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

	private void OnClickConfirmBtn()
	{
		AdviceModel.Instance.CurrentExpressionId = AdviceModel.Instance.PreSelectExpressionId;
		EventSystem.Instance.Emit(EEventName.OnSelectAdviceExpression);
		CloseMe();
	}

	private void OnClickCancelBtn()
	{
		CloseMe();
	}

	private AdviceExpressionItem OnGridProxyCreate()
	{
		return new AdviceExpressionItem();
	}

	private AdviceExpressionSwitchItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new AdviceExpressionSwitchItem();
	}

	private void ToggleCallBack(int groupId)
	{
		UpdateExpressions(groupId);
	}

	private void UpdateExpressions(int groupId)
	{
		IReadOnlyList<ChatExpression> allExpressionConfigByGroupId = ChatConfig.Instance.GetAllExpressionConfigByGroupId(groupId);
		ExpressionScrollView?.ReloadData(allExpressionConfigByGroupId ?? Array.Empty<ChatExpression>());
	}

	private int FindExpressionGroupId()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		IReadOnlyList<ChatExpression> allExpressionConfig = ChatConfig.Instance.GetAllExpressionConfig();
		if (allExpressionConfig == null)
		{
			return result;
		}
		for (int i = 0; i < allExpressionConfig.Count; i++)
		{
			ChatExpression val = allExpressionConfig[i];
			if (val.Id == AdviceModel.Instance.PreSelectExpressionId)
			{
				val = allExpressionConfig[i];
				result = val.GroupId;
				break;
			}
		}
		return result;
	}

	private void UpdateTabs()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ChatExpressionGroup> allExpressionGroupConfig = ChatConfig.Instance.GetAllExpressionGroupConfig();
		if (allExpressionGroupConfig == null || TabGroup == null)
		{
			return;
		}
		foreach (KeyValuePair<int, AdviceExpressionSwitchItem> item in TabGroup.GetTabItemMap())
		{
			AdviceExpressionSwitchItem value = item.Value;
			ChatExpressionGroup val = allExpressionGroupConfig[item.Key];
			value.UpdateView(val.Id);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ExpressionScrollView?.ClearGridProxies();
		TabGroup?.Destroy();
	}
}
