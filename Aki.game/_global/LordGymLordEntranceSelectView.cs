using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordGymLordEntranceSelectView : UiViewBase
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int LordEntranceScrollView = 1;

		public const int LordEntranceLoopItem = 2;

		public const int ShopButton = 3;

		public const int ShopText = 4;

		public const int ConfirmButton = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymLordEntranceSelectView _003C_003E4__this;

		private Nullable _003Cconfig_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymLordEntranceSelectView lordGymLordEntranceSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_021a;
					}
					val2 = LordGymController.Instance.LordGymInfoRequest().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
				LordGymEntranceSet value;
				if (lordGymLordEntranceSelectView.OpenParam is LordGymLordEntranceSelectViewParam lordGymLordEntranceSelectViewParam)
				{
					lordGymLordEntranceSelectView.EntranceSetId = lordGymLordEntranceSelectViewParam.EntranceSetId;
					if (lordGymLordEntranceSelectView.EntranceSetId == 200105)
					{
						lordGymLordEntranceSelectView._shopTextIdOverride = "GymShopNew1.0_Text";
						lordGymLordEntranceSelectView._shopTabIndexOverride = 2;
					}
					_003Cconfig_003E5__2 = ConfigLordGymEntranceSetById.GetConfig(lordGymLordEntranceSelectView.EntranceSetId, true);
					if (_003Cconfig_003E5__2.HasValue)
					{
						value = _003Cconfig_003E5__2.Value;
						lordGymLordEntranceSelectView.LordEntranceList = new List<int>(value.GetLordEntranceListArray());
						lordGymLordEntranceSelectView.ReBuildLordEntranceList();
						UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = lordGymLordEntranceSelectView.GetScrollViewWithScrollbar(1);
						Func<LordGymLordEntranceItem> gridProxyCreateFunction = lordGymLordEntranceSelectView.CreateLordEntranceLoopItem;
						AActor owner = ((UActorComponent)lordGymLordEntranceSelectView.GetItem(2)).GetOwner();
						lordGymLordEntranceSelectView.LordEntranceScrollView = new GenericScrollViewNew<LordGymLordEntranceItem, int>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
						lordGymLordEntranceSelectView.CaptionItem = new PopupCaptionItem();
						lordGymLordEntranceSelectView.ConfirmButtonItem = new ButtonItem();
						UniTask val3 = UniTask.WhenAll(new UniTask[3]
						{
							lordGymLordEntranceSelectView.LordEntranceScrollView.RefreshByDataAsync(lordGymLordEntranceSelectView.LordEntranceList),
							lordGymLordEntranceSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)lordGymLordEntranceSelectView.GetItem(0)).GetOwner()),
							lordGymLordEntranceSelectView.ConfirmButtonItem.CreateThenShowByActorAsync(((UActorComponent)((ULGUIBehaviour)lordGymLordEntranceSelectView.GetButton(5)).RootUIComp.Get()).GetOwner())
						});
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_021a;
					}
				}
				goto end_IL_000e;
				IL_021a:
				val.GetResult();
				lordGymLordEntranceSelectView.ConfirmButtonItem.SetFunction(lordGymLordEntranceSelectView.OnConfirmButtonClick);
				lordGymLordEntranceSelectView.ConfirmButtonItem.SetLocalTextNew(lordGymLordEntranceSelectView.ConfirmTextId);
				lordGymLordEntranceSelectView.CaptionItem.SetCloseCallBack(lordGymLordEntranceSelectView.OnCloseBtnClick);
				PopupCaptionItem? captionItem = lordGymLordEntranceSelectView.CaptionItem;
				value = _003Cconfig_003E5__2.Value;
				captionItem.SetTitleByTextIdAndArgNew(value.Title);
				lordGymLordEntranceSelectView.CaptionItem.SetHelpCallBack(lordGymLordEntranceSelectView.OnHelpBtnClick);
				lordGymLordEntranceSelectView.InitSelect();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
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

	protected PopupCaptionItem? CaptionItem;

	protected GenericScrollViewNew<LordGymLordEntranceItem, int>? LordEntranceScrollView;

	protected int EntranceSetId;

	protected int SelectedEntranceId;

	protected List<int>? LordEntranceList;

	protected ButtonItem? ConfirmButtonItem;

	private string? _shopTextIdOverride;

	private int? _shopTabIndexOverride;

	protected virtual string ShopTextId => _shopTextIdOverride ?? "Text_GymShopNew_Text";

	protected virtual string ConfirmTextId => "NewChallenge_Start";

	protected virtual int ShopTabIndex => _shopTabIndexOverride ?? 3;

	public LordGymLordEntranceSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnShopButtonClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void InitSelect()
	{
		int index = 0;
		int lastChallengeLordEntranceId = LordGymModel.Instance.LastChallengeLordEntranceId;
		if (lastChallengeLordEntranceId > 0)
		{
			for (int i = 0; i < LordEntranceList.Count; i++)
			{
				if (LordEntranceList[i] == lastChallengeLordEntranceId)
				{
					index = i;
					break;
				}
			}
		}
		SelectLordEntranceByIndex(index);
		RefreshLordGymCurrency();
		LordGymModel instance = LordGymModel.Instance;
		foreach (int lordEntrance in LordEntranceList)
		{
			instance.RecordNewLordGymEntrance(lordEntrance);
		}
	}

	protected virtual void ReBuildLordEntranceList()
	{
	}

	protected override void OnHandleLoadScene()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UiSceneManager.Instance.InitLordSkeletalHandle();
		LordGymController.Instance.CreateLordModelByEntranceId();
		LordGymController.Instance.LoadLordModelByEntranceId(SelectedEntranceId);
	}

	protected override void OnHandleReleaseScene()
	{
		UiSceneManager.Instance.DestroyLordSkeletalHandle();
	}

	protected virtual void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnHelpBtnClick()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		LordGymEntranceSet value = ConfigLordGymEntranceSetById.GetConfig(EntranceSetId, true).Value;
		int helpId = value.HelpId;
		HelpController.Instance.OpenHelpById(helpId);
	}

	private LordGymLordEntranceItem CreateLordEntranceLoopItem()
	{
		return CreateItem();
	}

	protected virtual LordGymLordEntranceItem CreateItem()
	{
		return new LordGymLordEntranceItem
		{
			OnToggleClick = OnLordEntranceToggleClick,
			CanExecuteChangeCallBack = CanLordEntranceToggleChange
		};
	}

	protected void OnLordEntranceToggleClick(int index)
	{
		if (CanLordEntranceToggleChange(index))
		{
			SelectLordEntranceByIndex(index);
		}
	}

	public virtual void SelectLordEntranceByIndex(int index)
	{
		LordEntranceScrollView?.GetGenericLayout()?.SelectGridProxy(index);
		SelectedEntranceId = LordEntranceList[index];
		OnLordEntranceSelect();
	}

	protected void ScrollEntranceIntoView(int index)
	{
		UUIItem val = LordEntranceScrollView?.GetItemByIndex(index);
		if (val != null)
		{
			LordEntranceScrollView.LateScrollTo(val);
		}
	}

	private void OnLordEntranceSelect()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		LordGymController.Instance.LoadLordModelByEntranceId(SelectedEntranceId);
	}

	public void RefreshLordGymCurrency()
	{
		(int, int) lordGymCurrencyRewardAndTotalCount = LordGymModel.Instance.GetLordGymCurrencyRewardAndTotalCount(EntranceSetId);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), ShopTextId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { lordGymCurrencyRewardAndTotalCount.Item1, lordGymCurrencyRewardAndTotalCount.Item2 }));
	}

	protected bool CanLordEntranceToggleChange(int index)
	{
		return index != LordEntranceScrollView.GetGenericLayout().GetSelectedGridIndex();
	}

	private void OnShopButtonClick()
	{
		PayShopController.Instance.OpenPayShopViewWithTab(PayShopDefine.EPayShopTabType.ActivityShop, ShopTabIndex);
	}

	private void OnConfirmButtonClick(int _)
	{
		OpenSelectView();
	}

	protected virtual void OpenSelectView()
	{
		LordGymDifficultySelectViewParam param = new LordGymDifficultySelectViewParam
		{
			LordEntranceSetId = EntranceSetId,
			LordEntranceId = SelectedEntranceId,
			IsPlaySpecialSequence = false
		};
		UiManager.Instance.OpenView(EUiViewName.LordGymDifficultySelectView, param);
	}
}
