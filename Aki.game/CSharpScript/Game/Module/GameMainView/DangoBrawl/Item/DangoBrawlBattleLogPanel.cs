using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlBattleLogPanel : UiPanelBase
{
	private enum EComp
	{
		TogAttack,
		TogHeal,
		TxtItemName,
		SvDefault,
		PanelItem,
		TogTab1,
		TogTab2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleLogPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleLogPanel dangoBrawlBattleLogPanel = _003C_003E4__this;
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
						goto IL_0127;
					}
					val2 = ((UiPanelBase)dangoBrawlBattleLogPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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
				dangoBrawlBattleLogPanel.LogPanelToggleSelf = new DangoBrawlBattleLogToggle(isSelf: true);
				dangoBrawlBattleLogPanel.LogPanelToggleOpponent = new DangoBrawlBattleLogToggle(isSelf: false);
				val2 = UniTask.WhenAll(new UniTask[2]
				{
					dangoBrawlBattleLogPanel.LogPanelToggleSelf.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBattleLogPanel.GetItem(5)).GetOwner()),
					dangoBrawlBattleLogPanel.LogPanelToggleOpponent.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlBattleLogPanel.GetItem(6)).GetOwner())
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_0127;
				IL_0127:
				val.GetResult();
				dangoBrawlBattleLogPanel.LogPanelToggleSelf.SetOnToggleCallback(dangoBrawlBattleLogPanel.OnToggleTab1);
				dangoBrawlBattleLogPanel.LogPanelToggleOpponent.SetOnToggleCallback(dangoBrawlBattleLogPanel.OnToggleTab2);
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

	private bool IsSelf = true;

	private bool IsAttack = true;

	protected LoopScrollView<DangoBrawlBattleLogItem, DangoBrawlBattleLogInfo>? ScrollView;

	private DangoBrawlBattleLogToggle? LogPanelToggleSelf;

	private DangoBrawlBattleLogToggle? LogPanelToggleOpponent;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleAttack));
		num++;
		span2[num] = (1, new Action<EToggleState>(OnToggleHeal));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(3);
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		ScrollView = new LoopScrollView<DangoBrawlBattleLogItem, DangoBrawlBattleLogInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateLogItem);
	}

	public void SetActiveByToggle(bool isShow)
	{
		SetUiActive(isShow);
		Refresh();
	}

	public void OnShowInit()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		SetActiveByToggle(isShow: false);
		IsSelf = true;
		IsAttack = true;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(1);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState((EToggleState)0, false, false, false);
		}
		LogPanelToggleSelf?.SetSelected(isSelected: true);
		LogPanelToggleOpponent?.SetSelected(isSelected: false);
	}

	public void RefreshOnEmit(bool isSelf, bool isHeal)
	{
		bool flag = !isHeal;
		if (isSelf == IsSelf && flag == IsAttack)
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		if (!RootItem.IsUIActiveSelf())
		{
			return;
		}
		LogPanelToggleSelf?.Refresh(IsSelf);
		LogPanelToggleOpponent?.Refresh(IsSelf);
		DangoBrawlBattleLogAggregator dangoBrawlBattleLogAggregator = DangoBrawlModel.Instance.GetBattleManager()?.Damage?.GetLog();
		if (dangoBrawlBattleLogAggregator == null)
		{
			ScrollView?.RefreshByData(Array.Empty<DangoBrawlBattleLogInfo>());
			return;
		}
		List<DangoBrawlBattleLogInfo> list = NoLinq.OrderByDescendingToList<DangoBrawlBattleLogInfo, int>((IsAttack ? dangoBrawlBattleLogAggregator.GetDamage(IsSelf) : dangoBrawlBattleLogAggregator.GetHeal(IsSelf)).Values, (Func<DangoBrawlBattleLogInfo, int>)((DangoBrawlBattleLogInfo info) => info.Value));
		foreach (DangoBrawlBattleLogInfo item in list)
		{
			item.IsHeal = !IsAttack;
		}
		ScrollView?.RefreshByData(list);
		int num = 0;
		foreach (DangoBrawlBattleLogInfo item2 in list)
		{
			num += item2.Value;
		}
		string textStringId = (IsAttack ? "DangoBrawlBattleUIText_011" : "DangoBrawlBattleUIText_029");
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(num));
	}

	private DangoBrawlBattleLogItem CreateLogItem()
	{
		return new DangoBrawlBattleLogItem();
	}

	private void OnToggleAttack(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			IsAttack = true;
			UUIExtendToggle? extendToggle = GetExtendToggle(1);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			Refresh();
		}
	}

	private void OnToggleHeal(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			IsAttack = false;
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			Refresh();
		}
	}

	private void OnToggleTab1(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			IsSelf = true;
			LogPanelToggleOpponent?.SetSelected(isSelected: false);
			Refresh();
		}
	}

	private void OnToggleTab2(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			IsSelf = false;
			LogPanelToggleSelf?.SetSelected(isSelected: false);
			Refresh();
		}
	}
}
