using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleGrowingMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int Caption = 0;

		public const int Stage1 = 1;

		public const int Stage2 = 2;

		public const int Stage3 = 3;

		public const int Stage4 = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleGrowingMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleGrowingMainView CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals14.ActivityBaseData = CS_0024_003C_003E8__locals14.OpenParam as ActivityLongShanData;
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals14.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals14.GetItem(0));
					CS_0024_003C_003E8__locals14.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals14.CloseMe();
					});
					CS_0024_003C_003E8__locals14.CaptionItem.SetTitle(CS_0024_003C_003E8__locals14.ActivityBaseData.GetTitle());
					for (int num2 = 0; num2 < CS_0024_003C_003E8__locals14.ActivityBaseData.StageIds.Length; num2++)
					{
						RoleGrowingStageItem roleGrowingStageItem = new RoleGrowingStageItem(CS_0024_003C_003E8__locals14.ActivityBaseData.StageIds[num2])
						{
							OnClickStageDetail = CS_0024_003C_003E8__locals14.OnClickStageDetail
						};
						list.Add(roleGrowingStageItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(1 + num2)).GetOwner()));
						CS_0024_003C_003E8__locals14.AddChild(roleGrowingStageItem);
						CS_0024_003C_003E8__locals14.StageItems.Add(roleGrowingStageItem);
					}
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

	protected ActivityLongShanData? ActivityBaseData;

	private PopupCaptionItem? CaptionItem;

	private readonly List<RoleGrowingStageItem> StageItems = new List<RoleGrowingStageItem>();

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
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

	protected override void OnBeforeShow()
	{
		ActivityController.Instance.CheckIsActivityClose(null, ActivityBaseData.Id);
		OnDataUpdate();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.LongShanUpdate, (Action)OnDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.LongShanUpdate, (Action)OnDataUpdate);
	}

	private void OnDataUpdate()
	{
		foreach (RoleGrowingStageItem stageItem in StageItems)
		{
			stageItem.Refresh(ActivityBaseData);
		}
	}

	private void OnClickStageDetail(int stageId)
	{
		if (ActivityBaseData.GetStageInfoById(stageId) != null)
		{
			UiManager.Instance.OpenView(EUiViewName.RoleGrowingTaskView, new object[2] { ActivityBaseData, stageId });
		}
		else
		{
			ActivityLongShanController.Instance.ShowUnlockTip(stageId);
		}
	}
}
