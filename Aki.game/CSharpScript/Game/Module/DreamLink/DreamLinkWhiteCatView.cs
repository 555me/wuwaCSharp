using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkWhiteCatView : UiTickViewBase
{
	private class EDreamLinkWhiteCatViewDefine
	{
		public const int CaptionItem = 0;

		public const int SelectRolePanel = 1;

		public const int FunctionArea = 2;

		public const int SpineCat = 3;

		public const int SpineCharacter = 4;

		public const int CharacterMaleItem = 5;

		public const int CharacterFemaleItem = 6;

		public const int PanelLayout = 7;

		public const int InstanceItem = 8;

		public const int ButtonReward = 9;

		public const int InstTitle = 10;

		public const int InstDescription = 11;

		public const int InstAttribute = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkWhiteCatView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkWhiteCatView CS_0024_003C_003E8__locals24 = _003C_003E4__this;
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
						goto IL_01fe;
					}
					CS_0024_003C_003E8__locals24.ActivityBaseData = DreamLinkController.Instance.GetCurrentActivityData();
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals24.CaptionComponent = new PopupCaptionItem();
					CS_0024_003C_003E8__locals24.CaptionComponent.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals24.CloseMe();
					});
					list.Add(CS_0024_003C_003E8__locals24.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals24.SelectRolePanel = new DreamLinkRoleSelectPanel();
					list.Add(CS_0024_003C_003E8__locals24.SelectRolePanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(1)).GetOwner()));
					UUIItem item = CS_0024_003C_003E8__locals24.GetItem(2);
					CS_0024_003C_003E8__locals24.FunctionalComponent = new ActivityFunctionalTypeA(null);
					list.Add(CS_0024_003C_003E8__locals24.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals24.GetLoopScrollViewComponent(7);
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(8)).GetOwner();
					CS_0024_003C_003E8__locals24.LoopScrollView = new LoopScrollView<DreamLinkBossInstanceItem, DreamLinkBossInstanceData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals24.OnCreateInstanceItem);
					CS_0024_003C_003E8__locals24.ButtonItem = new ButtonItem(CS_0024_003C_003E8__locals24.GetItem(9));
					CS_0024_003C_003E8__locals24.ButtonItem.SetFunction(CS_0024_003C_003E8__locals24.OpenBossReward);
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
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
				CS_0024_003C_003E8__locals24.FunctionalComponent.FunctionButton.SetFunction(CS_0024_003C_003E8__locals24.OnBtnConfirmClick);
				CS_0024_003C_003E8__locals24.FunctionalComponent.SetLockConditionButtonVisible(bVisible: false);
				val2 = CS_0024_003C_003E8__locals24.RefreshLayout();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_01fe;
				IL_01fe:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshLayout_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkWhiteCatView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkWhiteCatView dreamLinkWhiteCatView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dreamLinkWhiteCatView.LoopScrollView.RefreshByDataAsync(dreamLinkWhiteCatView.ActivityBaseData.GetAllBossInstData(), keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLayout_003Ed__25>(ref val2, ref this);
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
				dreamLinkWhiteCatView.LoopScrollView.SelectGridProxy(0, fireEvent: true);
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

	protected DreamLinkData? ActivityBaseData;

	private PopupCaptionItem? CaptionComponent;

	private DreamLinkRoleSelectPanel? SelectRolePanel;

	private ButtonItem? ButtonItem;

	private LoopScrollView<DreamLinkBossInstanceItem, DreamLinkBossInstanceData>? LoopScrollView;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private DreamLinkBossInstanceData? SelectOnData;

	private bool NeedTickState;

	private int SelectOnIndex;

	public DreamLinkWhiteCatView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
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
		span[num2] = (3, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (4, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
		EDreamLinkSpineDefine eDreamLinkSpineDefine = (flag ? EDreamLinkSpineDefine.MainFemale : EDreamLinkSpineDefine.MainMale);
		GetSpine(4).SetAnimation(0, eDreamLinkSpineDefine.ToString(), true);
		GetItem(5).SetUIActive(!flag);
		GetItem(6).SetUIActive(flag);
	}

	protected override void OnBeforeShow()
	{
		RefreshRedDot();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
		EventSystem.Instance.Add(EEventName.ActivityCrossDayRefresh, (Action)OnActivityCrossDayRefresh);
		EventSystem.Instance.Add(EEventName.DreamLinkRewardRefresh, (Action)RefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Remove(EEventName.ActivityCrossDayRefresh, (Action)OnActivityCrossDayRefresh);
		EventSystem.Instance.Remove(EEventName.DreamLinkRewardRefresh, (Action)RefreshRedDot);
	}

	protected override void OnTick(float delta)
	{
		if (NeedTickState)
		{
			RefreshFunctionCondition();
		}
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Start")
		{
			GetSpine(3).SetAnimation(0, EDreamLinkSpineDefine.Start.ToString(), false);
		}
		else if (param == "idle")
		{
			GetSpine(3).SetAnimation(0, EDreamLinkSpineDefine.Idle.ToString(), true);
		}
	}

	private void OnActivityCrossDayRefresh()
	{
		if (SelectOnData != null)
		{
			LoopScrollView.RefreshAllGridProxies();
			RefreshFunctionArea(SelectOnData);
		}
	}

	private void RefreshRedDot()
	{
		ButtonItem.SetRedDotVisible(ActivityBaseData.CheckHasBossReward());
	}

	private DreamLinkBossInstanceItem OnCreateInstanceItem()
	{
		return new DreamLinkBossInstanceItem
		{
			ToggleFunction = InstItemSelectOnFunction
		};
	}

	private void InstItemSelectOnFunction(DreamLinkBossInstanceData data, int index)
	{
		SelectOnData = data;
		RefreshFunctionArea(data);
		if (SelectOnIndex != index)
		{
			LoopScrollView.DeselectCurrentGridProxy(fireEvent: true);
			SelectOnIndex = index;
			LoopScrollView.SelectGridProxy(SelectOnIndex);
		}
	}

	private void RefreshFunctionArea(DreamLinkBossInstanceData data)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		SelectOnData = data;
		NeedTickState = data.GetTickState();
		SelectRolePanel.SetActive(data.IsUnlock);
		ActivityBaseData.FixBossRoleId(data.InstId);
		SelectRolePanel.RefreshInstId(data.InstId);
		FunctionalComponent.FunctionButton.SetActive(data.IsUnlock);
		FunctionalComponent.SetPanelConditionVisible(!data.IsUnlock);
		RefreshFunctionCondition();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(data.InstId);
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(10);
			InstanceDungeon value = config.Value;
			instance.SetLocalTextNew(text, value.MapName);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(11);
			value = config.Value;
			instance2.SetLocalTextNew(text2, value.DungeonDesc);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(12);
			value = config.Value;
			instance3.SetLocalTextNew(text3, value.MonsterTips);
		}
	}

	private void RefreshFunctionCondition()
	{
		if (SelectOnData != null)
		{
			FunctionalComponent.SetLockTextByText(SelectOnData.GetUnlockText());
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshLayout_003Ed__25))]
	private UniTask RefreshLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshLayout_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshLayout_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBtnConfirmClick()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		int[] bossRoleIdList = SelectOnData.GetBossRoleIdList();
		int[] array = bossRoleIdList;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("DaMaoTips_NotEnough");
				return;
			}
		}
		int instId = SelectOnData.InstId;
		RogueWhiteCatCtx val = new RogueWhiteCatCtx();
		val.ActivityId = ActivityBaseData.Id;
		val.IsFirst = false;
		val.Idnex = SelectOnData.TypeId;
		InstanceDungeonModel.Instance.InstanceEnterContentText.RogueWhiteCatCtx = val;
		InstanceDungeonController.Instance.PrewarTeamFightRequest(instId, new List<int>(bossRoleIdList));
	}

	private void OpenBossReward(int _)
	{
		ActivityBaseData.SaveFirstCheckRedDotState(7);
		UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, ActivityBaseData.GetBossRewardData());
		RefreshRedDot();
	}
}
