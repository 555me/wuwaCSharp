using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRewardViewEnergy : UiViewBase
{
	private class EComponentDefine
	{
		public const int Layout = 0;

		public const int CaptionItem = 1;

		public const int Text = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkRewardViewEnergy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkRewardViewEnergy CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals8.CaptionComponent = new PopupCaptionItem();
					list.Add(CS_0024_003C_003E8__locals8.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals8.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals8.CaptionComponent.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals8.CloseMe();
					});
					CS_0024_003C_003E8__locals8.TaskLayout = new GenericScrollViewNew<DreamLinkRewardEnergyItem, DreamLinkRewardData>(CS_0024_003C_003E8__locals8.GetScrollViewWithScrollbar(0), CS_0024_003C_003E8__locals8.CreateTaskItem);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
	private struct _003CRefreshLayout_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkRewardViewEnergy _003C_003E4__this;

		private List<DreamLinkRewardData> _003CdataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkRewardViewEnergy dreamLinkRewardViewEnergy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CdataList_003E5__2 = dreamLinkRewardViewEnergy.ActivityDataBase.GetEnergyRewardDataList();
					UniTask val = dreamLinkRewardViewEnergy.TaskLayout.RefreshByDataAsync(_003CdataList_003E5__2, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLayout_003Ed__13>(ref val2, ref this);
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
				int num2 = 0;
				for (int i = 0; i < _003CdataList_003E5__2.Count; i++)
				{
					if (_003CdataList_003E5__2[i].Status != EActivityTaskState.FinishedAndClaimed)
					{
						num2 = i;
						break;
					}
				}
				int index = Math.Min(num2 + 2, _003CdataList_003E5__2.Count - 1);
				UUIItem itemByIndex = dreamLinkRewardViewEnergy.TaskLayout.GetItemByIndex(index);
				if (itemByIndex != null)
				{
					dreamLinkRewardViewEnergy.TaskLayout.LateScrollTo(itemByIndex);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdataList_003E5__2 = null;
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

	private DreamLinkData? ActivityDataBase;

	private PopupCaptionItem? CaptionComponent;

	private GenericScrollViewNew<DreamLinkRewardEnergyItem, DreamLinkRewardData>? TaskLayout;

	public DreamLinkRewardViewEnergy(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ActivityDataBase = DreamLinkController.Instance.GetCurrentActivityData();
	}

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshLayout();
		RefreshEnergy();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.DreamLinkRewardRefresh, (Action)OnLayoutRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DreamLinkRewardRefresh, (Action)OnLayoutRefresh);
	}

	private DreamLinkRewardEnergyItem CreateTaskItem()
	{
		DreamLinkRewardEnergyItem dreamLinkRewardEnergyItem = new DreamLinkRewardEnergyItem();
		dreamLinkRewardEnergyItem.SetBtnClickCallback(() =>
		{
			int[] ids = NoLinq.WhereSelectToArray<DreamLinkRewardData, int>((IEnumerable<DreamLinkRewardData>)ActivityDataBase.GetEnergyRewardDataList(), (Func<DreamLinkRewardData, bool>)((DreamLinkRewardData data) => data.Status == EActivityTaskState.FinishedAndUnclaimed), (Func<DreamLinkRewardData, int>)((DreamLinkRewardData data) => data.Id));
			DreamLinkController.Instance.MultiEnergyRewardRequest(ids);
		});
		return dreamLinkRewardEnergyItem;
	}

	private void OnLayoutRefresh()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshLayout();
		EventSystem.Instance.Emit(EEventName.RefreshActivityTab, ActivityDataBase.Id);
	}

	[AsyncStateMachine(typeof(_003CRefreshLayout_003Ed__13))]
	private UniTask RefreshLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshLayout_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshLayout_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshEnergy()
	{
		int maxEnergy = ActivityDataBase.MaxEnergy;
		int energyItemCount = ActivityDataBase.GetEnergyItemCount();
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "DreamLink_Reward_Ins_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { energyItemCount, maxEnergy }));
	}
}
