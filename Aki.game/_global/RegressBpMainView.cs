using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RegressBpMainView : ActivityRegressMainSubViewBase
{
	private class ERegressBpComponents
	{
		public const int PanelTopMenu = 0;

		public const int RoleDevelopToggle = 1;

		public const int TxtLevel = 2;

		public const int TxtExpValue = 3;

		public const int SpriteProgressFill = 4;

		public const int BtnBuyExp = 5;

		public const int PanelContent = 6;

		public const int BtnClaimAll = 7;

		public const int BtnPay = 8;

		public const int RedDot = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RegressBpMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RegressBpMainView regressBpMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					regressBpMainView.TabComponent = new TabComponent<RegressBpTabItem>(regressBpMainView.GetItem(0), regressBpMainView.TabItemProxyCreate, regressBpMainView.ToggleCallBack, regressBpMainView.GetItem(1));
					regressBpMainView.TabViewComponent = new TabViewComponent<UiDynamicTab>(regressBpMainView.GetItem(6));
					regressBpMainView.TabDataList = new List<UiDynamicTab>(DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RegressBpMainView));
					UniTask val = regressBpMainView.TabComponent.RefreshTabItemAsync(regressBpMainView.CreateTabItemDataByLength(regressBpMainView.TabDataList.Count));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				regressBpMainView.TabComponent.SelectToggleByIndex(0);
				regressBpMainView.RefreshView();
				regressBpMainView.ExpTweenDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(regressBpMainView.OnExpTweenUpdate));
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
	private struct _003COnRegressBpExpAnim_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int curLevel;

		public int prevLevel;

		public RegressBpMainView _003C_003E4__this;

		public float startFillAmount;

		public float endFillAmount;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RegressBpMainView regressBpMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (curLevel <= prevLevel)
					{
						val2 = regressBpMainView.PlayExpBarAnim(startFillAmount, endFillAmount);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRegressBpExpAnim_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_0093;
					}
					val2 = regressBpMainView.PlayExpBarAnim(startFillAmount, 1f);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRegressBpExpAnim_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0108;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0108;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0093:
					val.GetResult();
					regressBpMainView.RefreshView();
					goto end_IL_000e;
					IL_0108:
					val.GetResult();
					regressBpMainView.RefreshView();
					regressBpMainView.SequencePlayer?.PlaySequence("LevelUp");
					val2 = regressBpMainView.PlayExpBarAnim(0f, endFillAmount);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRegressBpExpAnim_003Ed__26>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				UiManager.Instance.OpenView(EUiViewName.RegressBpLevelUpTipsView, new RegressBpLevelUpTipsData
				{
					PrevLevel = prevLevel,
					CurLevel = curLevel
				});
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
	private struct _003CPlayExpBarAnim_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RegressBpMainView _003C_003E4__this;

		public float startFillAmount;

		public float endFillAmount;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Expected Obj, but got Unknown
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RegressBpMainView regressBpMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				}
				regressBpMainView.KillExpTween();
				UUISprite sprite = regressBpMainView.GetSprite(4);
				if (sprite != null && regressBpMainView.ExpTweenDelegate != null)
				{
					sprite.SetFillAmount(startFillAmount);
					CustomPromise? barAnimPromise = regressBpMainView.BarAnimPromise;
					if (barAnimPromise != null)
					{
						barAnimPromise.SetResult();
					}
					regressBpMainView.BarAnimPromise = new CustomPromise();
					regressBpMainView.ExpTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, regressBpMainView.ExpTweenDelegate, startFillAmount, endFillAmount, 0.4f, 0f, (LTweenEase)12);
					if (regressBpMainView.ExpTweener != null)
					{
						regressBpMainView.ExpTweener.OnCompleteCallBack.Bind((Action)regressBpMainView.OnExpTweenComplete);
					}
					if (regressBpMainView.BarAnimPromise != null)
					{
						UniTask promise = regressBpMainView.BarAnimPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayExpBarAnim_003Ed__27>(ref val, ref this);
							return;
						}
						goto IL_010e;
					}
				}
				goto end_IL_000e;
				IL_010e:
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

	private const float EXP_BAR_ANIM_DURATION = 0.4f;

	private TabComponent<RegressBpTabItem>? TabComponent;

	private TabViewComponent<UiDynamicTab>? TabViewComponent;

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private ULTweener? ExpTweener;

	private FLTweenFloatSetterDynamic? ExpTweenDelegate;

	private CustomPromise? BarAnimPromise;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickBtnBuyExp)),
			(7, new Action(OnClickBtnClaimAll)),
			(8, new Action(OnClickBtnPay))
		};
	}

	protected override void OnUpdate(int subTabIndex)
	{
		RefreshButton();
		RefreshSubView();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnInventoryUpdate(int configId, int count)
	{
		if (configId == 20)
		{
			RefreshSubView();
		}
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnInventoryUpdate);
		EventSystem.Instance.Add(EEventName.RegressBpExpAnim, (Delegate)new Action<int, int, float, float>(EventRegressBpExpAnim));
		RefreshView(playAnim: true);
	}

	protected override void OnBeforeHide()
	{
		base.OnBeforeHide();
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnInventoryUpdate));
		EventSystem.Instance.Remove(EEventName.RegressBpExpAnim, (Delegate)new Action<int, int, float, float>(EventRegressBpExpAnim));
		KillExpTween();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		KillExpTween();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnExpTweenUpdate));
	}

	private void RefreshView(bool playAnim = false)
	{
		IRegressLevelProgressData curLevelProgressData = ActivityRegressModel.Instance.ActivityData.GetCurLevelProgressData();
		GetText(2).SetText(curLevelProgressData.Level.ToString(), true);
		GetText(3).SetText($"{curLevelProgressData.CurScore}/{curLevelProgressData.NeedScore}", true);
		GetSprite(4).SetFillAmount((float)curLevelProgressData.CurScore / (float)curLevelProgressData.NeedScore);
		RefreshButton();
		RefreshSubView(playAnim);
	}

	private void RefreshButton()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		IRegressLevelProgressData curLevelProgressData = ActivityRegressModel.Instance.ActivityData.GetCurLevelProgressData();
		((UUISelectableComponent)GetButton(5)).SetSelfInteractive(curLevelProgressData.Level < curLevelProgressData.MaxLevel);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(!ActivityRegressModel.Instance.ActivityData.IsPayRewardUnlock());
		GetItem(9).SetUIActive(ActivityRegressModel.Instance.ActivityData.CheckBpPayButtonRedDot());
	}

	private void RefreshSubView(bool playAnim = false)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		IRegressBpTabView obj = TabViewComponent?.GetCurrentTabView() as IRegressBpTabView;
		obj?.RefreshView(playAnim);
		obj?.RefreshBtnClaimVisible(((ULGUIBehaviour)GetButton(7)).RootUIComp.Get());
	}

	private void RefreshSubView()
	{
		RefreshSubView(false);
	}

	public List<CommonTabItemData> CreateTabItemDataByLength(int length)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EUiTabViewName, ERedDotName> dictionary = new Dictionary<EUiTabViewName, ERedDotName>();
		dictionary[EUiTabViewName.RegressBpRewardTabView] = ERedDotName.ActivityRegressBpReward;
		dictionary[EUiTabViewName.RegressBpTaskTabView] = ERedDotName.ActivityRegressBpTask;
		List<CommonTabItemData> list = new List<CommonTabItemData>();
		for (int i = 0; i < length; i++)
		{
			CommonTabItemData commonTabItemData = new CommonTabItemData();
			commonTabItemData.Index = i;
			UiDynamicTab val = TabDataList[i];
			commonTabItemData.Data = new CommonTabData("", new CommonTabTitleData(val.TabName));
			if (dictionary.TryGetValue((EUiTabViewName)val.ChildViewName, out var value))
			{
				commonTabItemData.RedDotName = value;
			}
			list.Add(commonTabItemData);
		}
		return list;
	}

	private RegressBpTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new RegressBpTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab data = TabDataList[index];
		TabViewComponent?.ToggleCallBack(data, (EUiTabViewName)data.ChildViewName);
		(TabViewComponent?.GetCurrentTabView() as IRegressBpTabView)?.RefreshBtnClaimVisible(((ULGUIBehaviour)GetButton(7)).RootUIComp.Get());
		SequencePlayer?.StopSequenceByKey("Switch");
		SequencePlayer?.PlaySequence("Switch");
	}

	private void OnClickBtnBuyExp()
	{
		UiManager.Instance.OpenView(EUiViewName.RegressBpBuyLevelView);
	}

	private void OnClickBtnClaimAll()
	{
		(TabViewComponent?.GetCurrentTabView() as IRegressBpTabView)?.OnClickBtnClaimAll();
	}

	private void OnClickBtnPay()
	{
		ActivityRegressModel.Instance.ActivityData.SetBpPayButtonRedDotChecked();
		UiManager.Instance.OpenView(EUiViewName.RegressBpPayView, null, (bool success, int viewId) =>
		{
			UiManager.Instance.GetViewByName(EUiViewName.ActivityRegressMainView)?.AddChildViewById(viewId);
		});
		RefreshView();
	}

	private void EventRegressBpExpAnim(int prevLevel, int curLevel, float startFillAmount, float endFillAmount)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		OnRegressBpExpAnim(prevLevel, curLevel, startFillAmount, endFillAmount);
	}

	[AsyncStateMachine(typeof(_003COnRegressBpExpAnim_003Ed__26))]
	private UniTask OnRegressBpExpAnim(int prevLevel, int curLevel, float startFillAmount, float endFillAmount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003COnRegressBpExpAnim_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.prevLevel = prevLevel;
		obj.curLevel = curLevel;
		obj.startFillAmount = startFillAmount;
		obj.endFillAmount = endFillAmount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnRegressBpExpAnim_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayExpBarAnim_003Ed__27))]
	private UniTask PlayExpBarAnim(float startFillAmount, float endFillAmount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayExpBarAnim_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.startFillAmount = startFillAmount;
		obj.endFillAmount = endFillAmount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayExpBarAnim_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnExpTweenUpdate(float value)
	{
		UUISprite sprite = GetSprite(4);
		if (sprite != null)
		{
			sprite.SetFillAmount(value);
		}
	}

	private void OnExpTweenComplete()
	{
		KillExpTween();
	}

	private void KillExpTween()
	{
		if (BarAnimPromise != null)
		{
			BarAnimPromise.SetResult();
			BarAnimPromise = null;
		}
		if (ExpTweener != null && ((UnrealObject)ExpTweener).IsValid())
		{
			ExpTweener.Kill(false);
		}
		ExpTweener = null;
	}
}
