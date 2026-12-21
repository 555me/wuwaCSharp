using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Discard;

public class PhantomArenaDiscardCardPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Title = 0;

		public const int Scroll = 1;

		public const int ScrollItem = 2;

		public const int ContentItem = 3;

		public const int VisibleToggle = 4;

		public const int ConfirmBtn = 5;

		public const int EmptyBtn = 6;

		public const int TitleTips = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaDiscardCardPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaDiscardCardPanel phantomArenaDiscardCardPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaDiscardCardPanel.ViewProxy.RegisterCantDragReason(EPhantomArenaCantDragReason.DiscardCardInteract);
					phantomArenaDiscardCardPanel.SelectedIdSet.Clear();
					UniTask val = phantomArenaDiscardCardPanel.Scroll.RefreshByDataAsync(phantomArenaDiscardCardPanel.Data.CardDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__9>(ref val2, ref this);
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
				phantomArenaDiscardCardPanel.RefreshTitle();
				phantomArenaDiscardCardPanel.RefreshTitleTips();
				phantomArenaDiscardCardPanel.RefreshConfirmInteractive();
				phantomArenaDiscardCardPanel.ViewProxy.HideCardTips();
				phantomArenaDiscardCardPanel.ViewProxy.SetCaptionItemActive(bActive: false);
				phantomArenaDiscardCardPanel.ViewProxy.SetIsMainInVisible(value: false);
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
	private struct _003COnShowAsyncImplementImplement_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaDiscardCardPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaDiscardCardPanel phantomArenaDiscardCardPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaDiscardCardPanel.ViewProxy.SetInPanelInteractType(EPhantomArenaBattlePanelInteractType.DiscardCardPanel);
					UniTask val = ((UiPanelBase)phantomArenaDiscardCardPanel).OnShowAsyncImplementImplement();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__10>(ref val2, ref this);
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

	protected PhantomArenaBattleProxy ViewProxy;

	protected GenericScrollViewNew<PhantomArenaDiscardCardItem, PhantomCardData> Scroll;

	protected HashSet<int> SelectedIdSet = new HashSet<int>();

	protected IDiscardCardPanelData Data;

	protected int CurrentSelectId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action<EToggleState>(OnVisibleToggleClick)),
			(5, new Action(OnConfirmBtnClick)),
			(6, new Action(OnEmptyBtnClick))
		};
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Func<PhantomArenaDiscardCardItem> gridProxyCreateFunction = InitItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		Scroll = new GenericScrollViewNew<PhantomArenaDiscardCardItem, PhantomCardData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaChooseCardPanelShow);
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__9))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__10))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		GetItem(3).SetUIActive(true);
		ViewProxy.HideCardTips();
		ViewProxy.SetCaptionItemActive(bActive: true);
		ViewProxy.UnRegisterCantDragReason(EPhantomArenaCantDragReason.DiscardCardInteract);
		ViewProxy.SetIsMainInVisible(value: true);
		ViewProxy.SetInPanelInteractType(EPhantomArenaBattlePanelInteractType.MainView);
	}

	private PhantomArenaDiscardCardItem InitItem()
	{
		return new PhantomArenaDiscardCardItem
		{
			ClickCallback = CardClick
		};
	}

	private void OnVisibleToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state != 1;
		ViewProxy.SetIsMainInVisible(!flag);
		ViewProxy.HideCardTips();
		GetItem(3).SetUIActive(flag);
	}

	private void OnConfirmBtnClick()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtension.Finally(Data.ConfirmFunc(new List<int>(SelectedIdSet)), (Action)(() =>
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			if (Data.GuideType.HasValue)
			{
				ViewProxy.GuideManager.TryFinishGuideByType(Data.GuideType.Value);
			}
		})));
	}

	private void OnEmptyBtnClick()
	{
		ViewProxy.HideCardTips();
	}

	private void CardClick(PhantomCardData data, bool isSelected)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		int cardId = data.CardId;
		HandleSelectState(cardId);
		if (isSelected && Data.GuideType.HasValue && !ViewProxy.GuideManager.CheckCanExecuteAndShowFailTips(Data.GuideType.Value, data.ConfigId))
		{
			return;
		}
		if (isSelected && SelectedIdSet.Count >= Data.LimitCount)
		{
			if (Data.LimitCount > 1)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(Data.SelectedTips);
				return;
			}
			CancelChooseLastState();
		}
		HandleChooseState(cardId, isSelected);
		RefreshTitle();
		RefreshConfirmInteractive();
	}

	private void HandleChooseState(int selectId, bool isSelected)
	{
		Scroll.GetScrollItemByKey(selectId)?.SetChooseState(isSelected);
		if (isSelected)
		{
			SelectedIdSet.Add(selectId);
		}
		else
		{
			SelectedIdSet.Remove(selectId);
		}
	}

	private void CancelChooseLastState()
	{
		if (SelectedIdSet.Count <= 0)
		{
			return;
		}
		int num = 0;
		using (HashSet<int>.Enumerator enumerator = SelectedIdSet.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num = enumerator.Current;
			}
		}
		if (num != 0)
		{
			HandleChooseState(num, isSelected: false);
			ResetToggleState(num);
		}
	}

	private void ResetToggleState(int selectId)
	{
		Scroll.GetScrollItemByKey(selectId)?.Card.SetToggleState((EToggleState)0, bFireEvent: false);
	}

	private void HandleSelectState(int selectId)
	{
		if (CurrentSelectId != selectId)
		{
			if (CurrentSelectId != -1)
			{
				Scroll.GetScrollItemByKey(CurrentSelectId)?.SetSelectState(value: false);
			}
			PhantomArenaDiscardCardItem scrollItemByKey = Scroll.GetScrollItemByKey(selectId);
			if (scrollItemByKey != null)
			{
				scrollItemByKey.SetSelectState(value: true);
				ViewProxy.ShowCardTips(scrollItemByKey.Card.Data, isCardItemShow: false);
			}
			CurrentSelectId = selectId;
		}
	}

	private void RefreshTitle()
	{
		GetText(0).SetText(SelectedIdSet.Count + "/" + Data.LimitCount, true);
	}

	private void RefreshTitleTips()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(7), Data.TitleTips);
	}

	private void RefreshConfirmInteractive()
	{
		((UUISelectableComponent)GetButton(5)).SetSelfInteractive(SelectedIdSet.Count >= Data.LimitCount);
	}

	public void RegisterViewProxy(PhantomArenaBattleProxy proxy)
	{
		ViewProxy = proxy;
	}

	public void SetDiscardCardData(IDiscardCardPanelData data)
	{
		Data = data;
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "BattleCardDiscardById")
		{
			int num = int.Parse(configParams[1]);
			foreach (PhantomArenaDiscardCardItem scrollItem in Scroll.GetScrollItemList())
			{
				if (scrollItem.Card.Data.ConfigId == num)
				{
					UUIItem rootItem = scrollItem.Card.GetRootItem();
					if (rootItem != null)
					{
						return new UUIItem[2] { rootItem, rootItem };
					}
				}
			}
		}
		return null;
	}
}
