using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncLevelView : UiViewBase
{
	private enum EComponents
	{
		ItemCaption,
		ScrollView,
		ScrollViewItem,
		ItemTaskInfo,
		BtnGameInfo,
		TextGameInfo,
		ScrollViewItemLast
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCaptionAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelView mechaSyncLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSyncLevelView.CaptionItem = new PopupCaptionItem();
					UniTask val = mechaSyncLevelView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)mechaSyncLevelView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaptionAsync_003Ed__18>(ref val2, ref this);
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
				mechaSyncLevelView.CaptionItem.SetCloseCallBack(mechaSyncLevelView.OnClickClose);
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
	private struct _003CCreateLevelLastItemAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelView mechaSyncLevelView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				UUIItem item = mechaSyncLevelView.GetItem(6);
				if (item != null)
				{
					MechaSyncLevelInfo lastLevelInfo = mechaSyncLevelView.GetLastLevelInfo(mechaSyncLevelView.ActivityData?.GetLevelInfos() ?? Array.Empty<MechaSyncLevelInfo>());
					if (lastLevelInfo != null)
					{
						item.SetHierarchyIndex(mechaSyncLevelView.GetNormalLevelInfos().Count + 1);
						mechaSyncLevelView.LevelLastItem = new MechaSyncLevelLastItem();
						mechaSyncLevelView.LevelLastItem.SetData(lastLevelInfo);
						UniTask val2 = mechaSyncLevelView.LevelLastItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateLevelLastItemAsync_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_00e4;
					}
					item.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00e4:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateLevelScrollAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelView mechaSyncLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = mechaSyncLevelView.GetScrollViewWithScrollbar(1);
					UUIItem item = mechaSyncLevelView.GetItem(2);
					Func<MechaSyncLevelItem> gridProxyCreateFunction = () => new MechaSyncLevelItem();
					AActor owner = ((UActorComponent)item).GetOwner();
					mechaSyncLevelView.LevelScroll = new GenericScrollViewNew<MechaSyncLevelItem, MechaSyncLevelInfo>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					item.SetUIActive(false);
					UniTask val = mechaSyncLevelView.LevelScroll.RefreshByDataAsync(mechaSyncLevelView.GetNormalLevelInfos());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateLevelScrollAsync_003Ed__20>(ref val2, ref this);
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
	private struct _003CCreateTaskInfoAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelView mechaSyncLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSyncLevelView.TaskInfo = new MechaSyncTaskInfo();
					mechaSyncLevelView.TaskInfo.SetData(mechaSyncLevelView.ActivityData);
					UniTask val = mechaSyncLevelView.TaskInfo.CreateThenShowByActorAsync(((UActorComponent)mechaSyncLevelView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTaskInfoAsync_003Ed__19>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLevelView mechaSyncLevelView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					mechaSyncLevelView.ActivityData = mechaSyncLevelView.OpenParam as ActivityMechaSyncData;
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						mechaSyncLevelView.CreateCaptionAsync(),
						mechaSyncLevelView.CreateTaskInfoAsync()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00a7;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0105;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0105:
					val.GetResult();
					val2 = mechaSyncLevelView.CreateLevelLastItemAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					break;
					IL_00a7:
					val.GetResult();
					val2 = mechaSyncLevelView.CreateLevelScrollAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0105;
				}
				val.GetResult();
				mechaSyncLevelView.CreateLevelScrollAnimController();
				IEnumerator<MechaSyncLevelInfo> enumerator = (mechaSyncLevelView.ActivityData?.GetLevelInfos() ?? Array.Empty<MechaSyncLevelInfo>()).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						MechaSyncLevelInfo current = enumerator.Current;
						if (MechaSyncUtil.IsLevelUnlockedNotPassed(current))
						{
							mechaSyncLevelView.ActivityData.SetNewLevelSeenState(current.LevelId, isSeen: true);
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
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

	private const string EnterSequenceEvent = "Enter";

	private ActivityMechaSyncData? ActivityData;

	private PopupCaptionItem? CaptionItem;

	private MechaSyncTaskInfo? TaskInfo;

	private MechaSyncLevelLastItem? LevelLastItem;

	private GenericScrollViewNew<MechaSyncLevelItem, MechaSyncLevelInfo>? LevelScroll;

	private UUIInturnAnimController? LevelScrollAnimController;

	private TimerHandle? RefreshTimer;

	public MechaSyncLevelView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickGameInfo));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRedDotRefresh));
		EventSystem.Instance.Add(EEventName.MechaSyncLevelInfoUpdate, (Action)OnLevelInfoUpdate);
		EventSystem.Instance.Add(EEventName.MechaSyncTaskInfoUpdate, (Action)OnTaskInfoUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRedDotRefresh));
		EventSystem.Instance.Remove(EEventName.MechaSyncLevelInfoUpdate, (Action)OnLevelInfoUpdate);
		EventSystem.Instance.Remove(EEventName.MechaSyncTaskInfoUpdate, (Action)OnTaskInfoUpdate);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		RefreshTaskInfoView();
		ScrollToInitialLevel();
		if (RefreshTimer == null)
		{
			RefreshTimer = TimerSystem.RealTimeInstance.Forever((TTimerAction)OnRefreshTimer, 1000f, 1f, (Stat)null, (string)null, true);
		}
	}

	protected override void OnBeforeHide()
	{
		StopRefreshTimer();
	}

	protected override void OnStart()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		StopRefreshTimer();
	}

	[AsyncStateMachine(typeof(_003CCreateCaptionAsync_003Ed__18))]
	private UniTask CreateCaptionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaptionAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaptionAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTaskInfoAsync_003Ed__19))]
	private UniTask CreateTaskInfoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTaskInfoAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTaskInfoAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateLevelScrollAsync_003Ed__20))]
	private UniTask CreateLevelScrollAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateLevelScrollAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateLevelScrollAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateLevelScrollAnimController()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		AUIBaseActor content = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent();
		UActorComponent obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		LevelScrollAnimController = (UUIInturnAnimController?)(object)((obj is UUIInturnAnimController) ? obj : null);
	}

	[AsyncStateMachine(typeof(_003CCreateLevelLastItemAsync_003Ed__22))]
	private UniTask CreateLevelLastItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateLevelLastItemAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateLevelLastItemAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private IReadOnlyList<MechaSyncLevelInfo> GetNormalLevelInfos()
	{
		List<MechaSyncLevelInfo> list = new List<MechaSyncLevelInfo>();
		foreach (MechaSyncLevelInfo item in ActivityData?.GetLevelInfos() ?? Array.Empty<MechaSyncLevelInfo>())
		{
			if (!MechaSyncUtil.IsLastLevel(item.LevelId))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private MechaSyncLevelInfo? GetLastLevelInfo(IReadOnlyList<MechaSyncLevelInfo> levelInfos)
	{
		foreach (MechaSyncLevelInfo levelInfo in levelInfos)
		{
			if (MechaSyncUtil.IsLastLevel(levelInfo.LevelId))
			{
				return levelInfo;
			}
		}
		return null;
	}

	private void RefreshLevelView()
	{
		LevelScroll?.RefreshByData(GetNormalLevelInfos());
		MechaSyncLevelInfo lastLevelInfo = GetLastLevelInfo(ActivityData?.GetLevelInfos() ?? Array.Empty<MechaSyncLevelInfo>());
		if (LevelLastItem != null && lastLevelInfo != null)
		{
			LevelLastItem.SetData(lastLevelInfo);
			LevelLastItem.RefreshView();
		}
	}

	private void RefreshTaskInfoView()
	{
		TaskInfo?.RefreshView();
	}

	private void OnRefreshTimer(float _)
	{
		bool flag = false;
		foreach (MechaSyncLevelItem item in LevelScroll?.GetScrollItemList() ?? new List<MechaSyncLevelItem>())
		{
			flag |= item.RefreshTimeLock();
		}
		if ((flag | (LevelLastItem?.RefreshTimeLock() ?? false)) && ActivityData != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
		}
	}

	private void StopRefreshTimer()
	{
		if (RefreshTimer != null)
		{
			TimerSystem.RealTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	private void ScrollToInitialLevel()
	{
		UUIItem initialScrollTargetItem = GetInitialScrollTargetItem();
		if (initialScrollTargetItem != null)
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
			if (scrollViewWithScrollbar != null)
			{
				scrollViewWithScrollbar.ScrollToRightLater(initialScrollTargetItem, false);
			}
			if (Info.Instance.IsInGamepad())
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(initialScrollTargetItem, checkDirty: true, waitListenerActive: true, suppressDefaultFind: true);
			}
		}
	}

	private UUIItem? GetInitialScrollTargetItem()
	{
		IReadOnlyList<MechaSyncLevelInfo> normalLevelInfos = GetNormalLevelInfos();
		int val = -1;
		for (int i = 0; i < normalLevelInfos.Count; i++)
		{
			MechaSyncLevelInfo val2 = normalLevelInfos[i];
			if (MechaSyncUtil.GetLevelLockState(val2, ActivityData) == EMechaSyncLevelLockState.None)
			{
				if (val2.BestScore == 0)
				{
					return LevelScroll?.GetItemByIndex(i);
				}
				val = i;
			}
		}
		MechaSyncLevelInfo lastLevelInfo = GetLastLevelInfo(ActivityData?.GetLevelInfos() ?? Array.Empty<MechaSyncLevelInfo>());
		if (lastLevelInfo != null && MechaSyncUtil.GetLevelLockState(lastLevelInfo, ActivityData) == EMechaSyncLevelLockState.None)
		{
			return LevelLastItem?.GetRootItem();
		}
		if (normalLevelInfos.Count <= 0)
		{
			return LevelLastItem?.GetRootItem();
		}
		return LevelScroll?.GetItemByIndex(Math.Max(val, 0));
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length != 2 || configParams[0] != "LevelScroll" || !int.TryParse(configParams[1], out var result) || result < 1)
		{
			return null;
		}
		UUIItem val = (LevelScroll?.GetScrollItemByIndex(result - 1))?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		LevelScroll?.ScrollTo(val);
		return new UUIItem[2] { val, val };
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnLevelInfoUpdate()
	{
		RefreshLevelView();
	}

	private void OnTaskInfoUpdate()
	{
		RefreshTaskInfoView();
	}

	private void OnClickGameInfo()
	{
		MechaSyncRuleViewData param = new MechaSyncRuleViewData
		{
			TipsFrom = EMechaSyncDetailTipsFrom.LevelChoose
		};
		UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncRuleView, param);
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (!(eventName != "Enter"))
		{
			UUIInturnAnimController? levelScrollAnimController = LevelScrollAnimController;
			if (levelScrollAnimController != null)
			{
				levelScrollAnimController.Play("", -1, false);
			}
		}
	}

	private void OnRedDotRefresh(int activityId)
	{
		if (ActivityData != null && activityId == ActivityData.Id)
		{
			RefreshLevelView();
			RefreshTaskInfoView();
		}
	}
}
