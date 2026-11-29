using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaEntranceView : PhantomArenaRootViewBase<PhantomArenaEntranceViewModel>
{
	private class EComponent
	{
		public const int ItemCaption = 0;

		public const int TextLevel = 1;

		public const int ItemBtnMission = 2;

		public const int ItemBtnLevel = 3;

		public const int TextExpNow = 4;

		public const int TextExpMax = 5;

		public const int SpriteExp = 6;

		public const int ItemContent = 7;

		public const int PanelMatch = 8;

		public const int PanelMatchTips = 9;

		public const int IconTitle = 10;

		public const int IconTitleBg = 11;

		public const int TextTitle = 12;

		public const int BtnLevel = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTab_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaEntranceView phantomArenaEntranceView = _003C_003E4__this;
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
						goto IL_0182;
					}
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(phantomArenaEntranceView.TabItemProxyCreate, phantomArenaEntranceView.ToggleCallBack, phantomArenaEntranceView.GetCommonData);
					phantomArenaEntranceView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(phantomArenaEntranceView.GetItem(0), data, phantomArenaEntranceView.OnClickBtnBack, bAsync: true);
					val2 = phantomArenaEntranceView.TabComponent.CreateThenShowByActorAsync(((UActorComponent)phantomArenaEntranceView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTab_003Ed__12>(ref val, ref this);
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
				phantomArenaEntranceView.TabComponent.SetScrollViewVisible(state: false);
				phantomArenaEntranceView.TabComponent.NeedCaptionSwitchWithToggle = false;
				phantomArenaEntranceView.TabComponent.SetHelpButtonShowState(state: true);
				phantomArenaEntranceView.TabComponent.SetHelpButtonCallBack(phantomArenaEntranceView.OnClickedHelp);
				phantomArenaEntranceView.TabComponent.SetTitleByTextIdAndArgNew("Activity_100805001_Title");
				val2 = phantomArenaEntranceView.TabComponent.RefreshTabItemByLengthAsync(0);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTab_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_0182;
				IL_0182:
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaEntranceView phantomArenaEntranceView = _003C_003E4__this;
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
						goto IL_018c;
					}
					phantomArenaEntranceView.ActivityId = (int)phantomArenaEntranceView.OpenParam;
					val2 = ((PhantomArenaRootViewBase<PhantomArenaEntranceViewModel>)phantomArenaEntranceView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				List<UniTask> list = new List<UniTask>();
				phantomArenaEntranceView.TabViewComponent = new TabViewComponent<UiDynamicTab>(phantomArenaEntranceView.GetItem(7));
				list.Add(phantomArenaEntranceView.InitTab());
				UUIItem item = phantomArenaEntranceView.GetItem(2);
				phantomArenaEntranceView.BtnMission = new ActivityButtonItem();
				phantomArenaEntranceView.BtnMission.SetFunction(phantomArenaEntranceView.OnClickedMission);
				list.Add(phantomArenaEntranceView.BtnMission.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
				UUIItem item2 = phantomArenaEntranceView.GetItem(3);
				phantomArenaEntranceView.BtnLevel = new ActivityButtonItem();
				phantomArenaEntranceView.BtnLevel.SetFunction(phantomArenaEntranceView.OnClickedLevel);
				list.Add(phantomArenaEntranceView.BtnLevel.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_018c;
				IL_018c:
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

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private ActivityButtonItem? BtnMission;

	private ActivityButtonItem? BtnLevel;

	private TimerHandle? TimeHandle;

	public PhantomArenaEntranceView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUITexture)),
			(11, typeof(UUITexture)),
			(12, typeof(UUIText)),
			(13, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (13, new Action(OnClickedLevel)) };
	}

	protected override void OnRegisterDefaultChildView()
	{
		DefaultChildViewName = EPhantomArenaChildViewName.PhantomArenaEntranceGymTabView;
	}

	protected override void OnRegisterContentItem()
	{
		ContentItem = GetItem(7);
	}

	protected override void OnRegisterViewData()
	{
		ViewModel = new PhantomArenaEntranceViewModel();
		ViewModel.Bind(OnViewModelUpdate);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTab_003Ed__12))]
	private UniTask InitTab()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTab_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTab_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		GetItem(8).SetUIActive(false);
		UiViewSequence.AddSequenceFinishEvent("MatchStart", OnMatchStartFinish);
	}

	protected override void OnBeforeShow()
	{
		RefreshInfo();
		BindRedDot();
	}

	protected override void OnBeforeHide()
	{
		UnbindRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.UnBind(OnViewModelUpdate);
		TabViewComponent?.DestroyTabViewComponent();
		TabViewComponent = null;
		if (TimeHandle != null)
		{
			if (TimerSystem.RealTimeInstance.Has(TimeHandle))
			{
				TimerSystem.RealTimeInstance.Remove(TimeHandle);
			}
			TimeHandle = null;
		}
	}

	private void RefreshInfo()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected Obj, but got Unknown
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		int masterLevel = instance.GetMasterLevel(ActivityId);
		GetText(1).SetText(masterLevel.ToString(), true);
		int masterExpNextNeed = instance.GetMasterExpNextNeed(ActivityId);
		string text = StringUtils.Format("/{0}", new string[1] { masterExpNextNeed.ToString() });
		GetText(5).SetText(text, true);
		int masterExpNow = instance.GetMasterExpNow(ActivityId);
		GetText(4).SetText(masterExpNow.ToString(), true);
		Nullable masterLevelConfig = instance.GetMasterLevelConfig(masterLevel, ActivityId);
		if (masterLevelConfig.HasValue)
		{
			PhantomBattleMasterLevel value = masterLevelConfig.Value;
			int titleId = value.TitleId;
			PhantomBattleMasterTitle phantomBattleMasterTitleById = PhantomArenaConfig.Instance.GetPhantomBattleMasterTitleById(titleId);
			SetTextureByPath(phantomBattleMasterTitleById.Icon, GetTexture(10));
			SetTextureByPath(phantomBattleMasterTitleById.IconBg, GetTexture(11));
			int num = masterExpNow;
			value = masterLevelConfig.Value;
			float num2 = num - value.ExpNeed;
			value = masterLevelConfig.Value;
			float fillAmount = num2 / (float)value.ExpNext;
			GetSprite(6).SetFillAmount(fillAmount);
			LguiUtil.Instance.SetLocalTextNew(GetText(12), phantomBattleMasterTitleById.Name);
			var (flag, text2) = PhantomArenaModel.Instance.IsInLimitTime(ActivityId);
			BtnMission?.SetUiActive(flag);
			if (flag)
			{
				TimeHandle = TimerSystem.RealTimeInstance.Forever((TTimerAction)OnTimerRefresh, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
				BtnMission?.SetText(text2);
			}
			int masterLevelMax = instance.GetMasterLevelMax(ActivityId);
			BtnLevel?.SetLocalTextNew("PhantomBattle_1025", masterLevel, masterLevelMax);
		}
	}

	private void RefreshMatchView()
	{
		GetItem(8).SetUIActive(true);
		UiViewSequence.PlaySequence("MatchStart");
	}

	private void OnMatchStartFinish(string _)
	{
		int repeatChallenge = ViewModel.GetRepeatChallenge();
		EPhantomArenaChildViewName openView = ((!PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId)) ? EPhantomArenaChildViewName.PhantomArenaChallengeDetailTabView : EPhantomArenaChildViewName.PhantomArenaChallengeDetailTabViewNew);
		PhantomArenaMainViewOpenParam param = new PhantomArenaMainViewOpenParam
		{
			ChallengeId = repeatChallenge,
			OpenView = openView,
			ActivityId = ActivityId
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaMainView, param, (bool flag, int num) =>
		{
			GetItem(8).SetUIActive(false);
		});
	}

	private void OnClickBtnBack()
	{
		Back();
	}

	private void OnClickedMission()
	{
		BattleShopViewOpenParam param = new BattleShopViewOpenParam
		{
			TabViewName = EUiTabViewName.PhantomArenaEntranceTaskTabView,
			ActivityId = ActivityId
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaEntranceShopMainView, param);
	}

	private void OnClickedLevel()
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaMasterInfoView, ActivityId);
	}

	private void OnClickedHelp()
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaHelpView, 334);
	}

	private void OnViewModelUpdate(EViewData data)
	{
		switch (data)
		{
		case EViewData.TabViewName:
		{
			EPhantomArenaChildViewName tabView = ViewModel.GetTabView();
			OpenChildView(tabView);
			break;
		}
		case EViewData.RepeatChallengeId:
			RefreshMatchView();
			break;
		}
	}

	private CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
	}

	private CommonTabData GetCommonData(int index)
	{
		return new CommonTabData("", null);
	}

	private void BindRedDot()
	{
		BtnMission?.BindRedDot(ERedDotName.RedDotPhantomArenaLimitReward, ActivityId);
		BtnLevel?.BindRedDot(ERedDotName.RedDotPhantomArenaLevelReward, ActivityId);
	}

	private void UnbindRedDot()
	{
		BtnMission?.UnBindRedDot();
		BtnLevel?.UnBindRedDot();
	}

	private void OnTimerRefresh(float gap)
	{
		var (flag, text) = PhantomArenaModel.Instance.IsInLimitTime(ActivityId);
		BtnMission?.SetUiActive(flag);
		if (flag)
		{
			BtnMission?.SetText(text);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "GuideHook")
		{
			if (configParams.Length < 2)
			{
				return null;
			}
			return GetCurChildView()?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
