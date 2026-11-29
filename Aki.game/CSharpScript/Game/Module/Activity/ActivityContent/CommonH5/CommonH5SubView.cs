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

namespace CSharpScript.Game.Module.Activity.ActivityContent.CommonH5;

public class CommonH5SubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonH5SubView _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonH5SubView commonH5SubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<AActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0186;
					}
					UUIItem item = commonH5SubView.GetItem(0);
					CommonH5Data commonH5Data = commonH5SubView.ActivityBaseData as CommonH5Data;
					val2 = LguiUtil.Instance.LoadPrefabByResourceIdAsync(commonH5Data.GetBgPrefabPath(), item, null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val2.GetResult();
				if (result != null)
				{
					UActorComponent componentByClass = result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					commonH5SubView.UiSequencePlayer = new UiSequencePlayer((UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null));
					commonH5SubView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					commonH5SubView.CommonInfoPanel.SetData(commonH5SubView.ActivityBaseData);
					commonH5SubView.CommonInfoPanel.SetClickFunc(commonH5SubView.ClickCommonInfo);
					commonH5SubView.CommonInfoPanel.SetShowReceivedCallBack(commonH5SubView.ShowReceivedCallBack);
					AActor owner = ((UActorComponent)commonH5SubView.GetItem(1)).GetOwner();
					UniTask val3 = commonH5SubView.CommonInfoPanel.CreateThenShowByActorAsync(owner);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0186;
				}
				goto end_IL_000e;
				IL_0186:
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

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	private UiSequencePlayer? UiSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		RefreshRedDot();
		CommonInfoPanel.SetBtnText("Activity_Exploration_Go");
		UniTaskExtensions.Forget(UiSequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>()));
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshCommonH5ActivityRedDot, (Action)OnDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonH5ActivityRedDot, (Action)OnDataUpdate);
	}

	private void OnDataUpdate()
	{
		RefreshRedDot();
	}

	private void RefreshRedDot()
	{
		bool redPointShowState = (ActivityBaseData as CommonH5Data).RedPointShowState;
		CommonInfoPanel.SetFunctionRedDotVisible(redPointShowState);
	}

	private void ClickCommonInfo(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			CommonH5Data activityData = ActivityBaseData as CommonH5Data;
			CommonH5Controller.Instance.HandleOnEnterClick(activityData);
		});
	}

	private bool ShowReceivedCallBack(TItem _)
	{
		return (ActivityBaseData as CommonH5Data).GetRewardClaimState();
	}
}
