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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;

public class ActivityMotorLinkageRewardView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityMotorLinkageRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityMotorLinkageRewardView activityMotorLinkageRewardView = _003C_003E4__this;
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
						goto IL_0190;
					}
					activityMotorLinkageRewardView.Caption = new PopupCaptionItem();
					val2 = activityMotorLinkageRewardView.Caption.CreateThenShowByActorAsync(((UActorComponent)activityMotorLinkageRewardView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				activityMotorLinkageRewardView.QuestScrollView = new GenericScrollViewNew<MotorQuestItem, int>(activityMotorLinkageRewardView.GetScrollViewWithScrollbar(2), activityMotorLinkageRewardView.QuestItemProxyCreate);
				List<UniTask> list = new List<UniTask>();
				List<int>.Enumerator enumerator = activityMotorLinkageRewardView.GetSortedIpList().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						int current = enumerator.Current;
						MotorLinkageIp ipConfig = ActivityMotorLinkageConfig.Instance.GetIpConfig(current);
						MotorLinkageBackgroundItem motorLinkageBackgroundItem = new MotorLinkageBackgroundItem();
						motorLinkageBackgroundItem.SetIpId(current);
						activityMotorLinkageRewardView.BackgroundItemMap[current] = motorLinkageBackgroundItem;
						list.Add(motorLinkageBackgroundItem.CreateByResourceIdAsync(ipConfig.BackgroundPath, activityMotorLinkageRewardView.GetItem(6)));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0190;
				IL_0190:
				val.GetResult();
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

	private PopupCaptionItem? Caption;

	private GenericScrollViewNew<MotorQuestItem, int>? QuestScrollView;

	private int SelectedIpId = -1;

	private readonly Dictionary<int, MotorLinkageBackgroundItem> BackgroundItemMap = new Dictionary<int, MotorLinkageBackgroundItem>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickRight)),
			(5, new Action(OnClickLeft))
		};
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
		Caption?.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		foreach (KeyValuePair<int, MotorLinkageBackgroundItem> item in BackgroundItemMap)
		{
			AActor? rootActor = item.Value.GetRootActor();
			AUIBaseActor val = (AUIBaseActor)(object)((rootActor is AUIBaseActor) ? rootActor : null);
			if (val != null)
			{
				val.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
			}
		}
	}

	protected override void OnBeforeShow()
	{
		int num = SelectedIpId;
		if (num == -1)
		{
			num = ((!(OpenParam is int num2)) ? IndexToIp(0) : num2);
		}
		RefreshByIpId(num);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRedDot));
	}

	private void OnSequencePlayEvent(string seqName, string eventName)
	{
		if (!(seqName != "Switch") && !(eventName != "Switch") && BackgroundItemMap.TryGetValue(SelectedIpId, out MotorLinkageBackgroundItem value))
		{
			value.RefreshTexture();
		}
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (activityId == ActivityMotorLinkageController.Instance?.ActivityId)
		{
			RefreshByIpId(SelectedIpId, skipAnim: true);
		}
	}

	private void OnClickLeft()
	{
		RefreshByIpId(GetLeftIpId());
	}

	private void OnClickRight()
	{
		RefreshByIpId(GetRightIpId());
	}

	private void RefreshByIpId(int ipId, bool skipAnim = false)
	{
		RefreshBackground(ipId, skipAnim);
		SelectedIpId = ipId;
		RefreshIpProgress(ipId);
		RefreshQuestListByIpId(ipId, !skipAnim);
		RefreshArrowRedPoint();
		RefreshTitle();
	}

	private void RefreshTitle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		MotorLinkageIp ipConfig = ActivityMotorLinkageConfig.Instance.GetIpConfig(SelectedIpId);
		Caption?.SetTitleLocalText(ipConfig.IpName);
	}

	private void RefreshArrowRedPoint()
	{
		ActivityMotorLinkageData? activityData = ActivityMotorLinkageController.Instance.ActivityData;
		int leftIpId = GetLeftIpId();
		bool uIActive = activityData.IpHasAnyRewardCanReceive(leftIpId);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		int rightIpId = GetRightIpId();
		bool uIActive2 = activityData.IpHasAnyRewardCanReceive(rightIpId);
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive2);
		}
	}

	private void RefreshBackground(int ipId, bool skipAnim = false)
	{
		BackgroundItemMap.TryGetValue(SelectedIpId, out MotorLinkageBackgroundItem value);
		if (ipId == SelectedIpId)
		{
			value?.Refresh(skipAnim);
			return;
		}
		value?.Hide();
		if (BackgroundItemMap.TryGetValue(ipId, out MotorLinkageBackgroundItem value2))
		{
			value2?.Show();
		}
	}

	private void RefreshIpProgress(int ipId)
	{
		ActivityMotorLinkageData? activityData = ActivityMotorLinkageController.Instance.ActivityData;
		int ipCurrentProgress = activityData.GetIpCurrentProgress(ipId);
		int ipTotalProgress = activityData.GetIpTotalProgress(ipId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "MotorLinkage_IP_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { ipCurrentProgress, ipTotalProgress }));
	}

	private void RefreshQuestListByIpId(int ipId, bool playAnim = true)
	{
		List<int> sortedQuestList = ActivityMotorLinkageController.Instance.ActivityData.GetSortedQuestList(ipId);
		QuestScrollView?.RefreshByData(sortedQuestList, null, playAnim);
	}

	private MotorQuestItem QuestItemProxyCreate()
	{
		return new MotorQuestItem();
	}

	private int GetLeftIpId()
	{
		int num = IpToIndex(SelectedIpId);
		int count = GetSortedIpList().Count;
		int num2 = num - 1;
		if (num2 < 0)
		{
			num2 += count;
		}
		return IndexToIp(num2);
	}

	private int GetRightIpId()
	{
		int num = IpToIndex(SelectedIpId);
		int count = GetSortedIpList().Count;
		int num2 = num + 1;
		if (num2 >= count)
		{
			num2 -= count;
		}
		return IndexToIp(num2);
	}

	private int IpToIndex(int ipId)
	{
		return GetSortedIpList().FindIndex((int id) => id == ipId);
	}

	private int IndexToIp(int index)
	{
		return GetSortedIpList()[index];
	}

	private List<int> GetSortedIpList()
	{
		return ActivityMotorLinkageController.Instance.ActivityData.GetSortedIpList();
	}
}
