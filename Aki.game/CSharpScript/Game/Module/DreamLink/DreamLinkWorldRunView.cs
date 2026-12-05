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

public class DreamLinkWorldRunView : UiTickViewBase
{
	private class EComponents
	{
		public const int Layout = 0;

		public const int CaptionItem = 1;

		public const int ButtonScore = 2;

		public const int SpineA = 3;

		public const int SpineB = 4;

		public const int SpineCharacter = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkWorldRunView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkWorldRunView dreamLinkWorldRunView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c5;
				}
				dreamLinkWorldRunView.ActivityDataBase = DreamLinkController.Instance.GetCurrentActivityData();
				if (dreamLinkWorldRunView.ActivityDataBase != null)
				{
					List<UniTask> list = new List<UniTask>();
					dreamLinkWorldRunView.RewardItem = new DreamLinkScoreRewardItem(dreamLinkWorldRunView.ActivityDataBase);
					list.Add(dreamLinkWorldRunView.RewardItem.CreateByActorAsync(((UActorComponent)dreamLinkWorldRunView.GetItem(2)).GetOwner()));
					dreamLinkWorldRunView.AddChild(dreamLinkWorldRunView.RewardItem);
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00c5;
				}
				goto end_IL_000e;
				IL_00c5:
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

	private const string LAYOUT_ANIMATION_START = "InturnAnimation";

	private DreamLinkData? ActivityDataBase;

	private PopupCaptionItem? CaptionItem;

	private DreamLinkScoreRewardItem? RewardItem;

	private GenericScrollViewNew<DreamLinkWorldRunTaskItem, DreamLinkRunTaskData>? TaskLayout;

	public DreamLinkWorldRunView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (4, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (5, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(1));
		CaptionItem.SetCloseCallBack(OnCloseBtnClick);
		TaskLayout = new GenericScrollViewNew<DreamLinkWorldRunTaskItem, DreamLinkRunTaskData>(GetScrollViewWithScrollbar(0), CreateTaskItem);
		RefreshSpine();
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.DreamLinkRewardRefresh, (Action)RefreshTaskLayout);
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DreamLinkRewardRefresh, (Action)RefreshTaskLayout);
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnTick(float delta)
	{
		if (TaskLayout == null)
		{
			return;
		}
		foreach (DreamLinkWorldRunTaskItem scrollItem in TaskLayout.GetScrollItemList())
		{
			scrollItem.RefreshLockText();
		}
	}

	private DreamLinkWorldRunTaskItem CreateTaskItem()
	{
		return new DreamLinkWorldRunTaskItem();
	}

	private void RefreshSpine()
	{
		GetSpine(3).SetAnimation(0, EDreamLinkSpineDefine.Idle.ToString(), true);
		GetSpine(4).SetAnimation(0, EDreamLinkSpineDefine.Idle.ToString(), true);
		string text = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? EDreamLinkSpineDefine.MainFemale.ToString() : EDreamLinkSpineDefine.MainMale.ToString());
		GetSpine(5).SetAnimation(0, text, true);
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if ("InturnAnimation" == param)
		{
			RefreshTaskLayout();
		}
	}

	private void RefreshTaskLayout()
	{
		if (ActivityDataBase != null)
		{
			TaskLayout.RefreshByData(ActivityDataBase.GetDreamLinkRunTaskDataList(), null, playGridAnim: true);
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
