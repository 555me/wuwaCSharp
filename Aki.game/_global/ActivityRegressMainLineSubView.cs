using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityRegressMainLineSubView : ActivityRegressMainSubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressMainLineSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressMainLineSubView activityRegressMainLineSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)activityRegressMainLineSubView.GetItem(6)).GetOwner();
					activityRegressMainLineSubView.ActivityRecallMainLineActivityInfoPanel = new ActivityRegressMainLineActivityInfoPanel();
					UniTask val = activityRegressMainLineSubView.ActivityRecallMainLineActivityInfoPanel.CreateThenShowByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private ActivityRegressTabGroupPanel? ActivityRecallTabGroupPanel;

	private ActivityRegressMainLineActivityInfoPanel? ActivityRecallMainLineActivityInfoPanel;

	private List<ActivityRegressTabSwitchItemCommonData>? TabCommonDataList;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = ActivityRegressMainViewComponentsInfo.Value;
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

	protected override void OnStart()
	{
		base.OnStart();
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(0);
		UUIItem item = GetItem(5);
		ActivityRecallTabGroupPanel = new ActivityRegressTabGroupPanel(horizontalLayout, item, TabCallBack);
		ActivityRecallTabGroupPanel.Init();
		GetItem(3).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		ActivityRecallTabGroupPanel.Destroy();
		ActivityRecallTabGroupPanel = null;
	}

	protected override void OnUpdate(int subTabIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RegressBase> lastestRegressBaseConfigList = ActivityRegressModel.Instance.GetLastestRegressBaseConfigList(EActivityRegressEntranceType.NewMainLine);
		TabCommonDataList = new List<ActivityRegressTabSwitchItemCommonData>();
		if (lastestRegressBaseConfigList != null)
		{
			foreach (RegressBase item2 in lastestRegressBaseConfigList)
			{
				RegressBase current = item2;
				ActivityRegressTabSwitchItemCommonData item = new ActivityRegressTabSwitchItemCommonData
				{
					RecallEntryType = EActivityRegressEntranceType.NewMainLine,
					Config = current,
					Title = current.Title
				};
				TabCommonDataList.Add(item);
			}
		}
		GetItem(7).SetUIActive(TabCommonDataList.Count > 1);
		ActivityRecallTabGroupPanel.RefreshByData(TabCommonDataList, subTabIndex);
	}

	private void TabCallBack(int index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = TabCommonDataList[index].Config;
		ActivityRecallMainLineActivityInfoPanel.RefreshByData(config.Value);
		SequencePlayer.PlaySequence("Start");
	}
}
