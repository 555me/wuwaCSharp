using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Choose;

public class PhantomArenaChooseCardPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Layout = 0;

		public const int LayoutItem = 1;

		public const int ContentItem = 2;

		public const int ConfirmBtn = 3;

		public const int VisibleToggle = 4;

		public const int EmptyBtn = 5;

		public const int Title = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaChooseCardPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaChooseCardPanel phantomArenaChooseCardPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaChooseCardPanel.ViewProxy.RegisterCantDragReason(EPhantomArenaCantDragReason.ChooseCardSkillInteract);
					phantomArenaChooseCardPanel.SelectedIdSet.Clear();
					phantomArenaChooseCardPanel.CurrentSelectId = -1;
					UniTask val = phantomArenaChooseCardPanel.Layout.RefreshByDataAsync(phantomArenaChooseCardPanel.Data.CardDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__10>(ref val2, ref this);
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
				phantomArenaChooseCardPanel.LimitCount = phantomArenaChooseCardPanel.Data.LimitCount;
				phantomArenaChooseCardPanel.RefreshConfirmInteractive();
				phantomArenaChooseCardPanel.RefreshTitle();
				phantomArenaChooseCardPanel.ViewProxy.HideCardTips();
				phantomArenaChooseCardPanel.ViewProxy.SetCaptionItemActive(bActive: false);
				phantomArenaChooseCardPanel.ViewProxy.SetIsMainInVisible(value: false);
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
	private struct _003COnShowAsyncImplementImplement_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaChooseCardPanel _003C_003E4__this;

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
			PhantomArenaChooseCardPanel phantomArenaChooseCardPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaChooseCardPanel.ViewProxy.SetInPanelInteractType(EPhantomArenaBattlePanelInteractType.ChooseCardPanel);
					UniTask val = ((UiPanelBase)phantomArenaChooseCardPanel).OnShowAsyncImplementImplement();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__11>(ref val2, ref this);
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

	protected IChooseCardPanelData Data;

	protected PhantomArenaBattleProxy ViewProxy;

	protected HashSet<int> SelectedIdSet = new HashSet<int>();

	protected int LimitCount;

	protected GenericLayout<PhantomArenaChooseCardItem, PhantomCardData> Layout;

	protected int CurrentSelectId = -1;

	public Action ConfirmFunc;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILayoutBase)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnConfirmBtnClick)),
			(4, new Action<EToggleState>(OnVisibleToggleClick)),
			(5, new Action(OnEmptyClick))
		};
	}

	protected override void OnStart()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(0);
		Func<PhantomArenaChooseCardItem> gridProxyCreateFunction = InitItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Layout = new GenericLayout<PhantomArenaChooseCardItem, PhantomCardData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__10))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__11))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		GetItem(2).SetUIActive(true);
		ViewProxy.HideCardTips();
		ViewProxy.SetCaptionItemActive(bActive: true);
		ViewProxy.UnRegisterCantDragReason(EPhantomArenaCantDragReason.ChooseCardSkillInteract);
		ViewProxy.SetIsMainInVisible(value: true);
		ViewProxy.SetInPanelInteractType(EPhantomArenaBattlePanelInteractType.MainView);
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Emit(EEventName.OnPhantomArenaChooseCardPanelShow);
	}

	private PhantomArenaChooseCardItem InitItem()
	{
		return new PhantomArenaChooseCardItem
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
		GetItem(2).SetUIActive(flag);
	}

	private void OnConfirmBtnClick()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(Data.ConfirmFunc(new List<int>(SelectedIdSet)), (Action)(() =>
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			if (Data.GuideType.HasValue)
			{
				ViewProxy.GuideManager.TryFinishGuideByType(Data.GuideType.Value);
			}
		}));
	}

	private void OnEmptyClick()
	{
		CancelSelectState();
	}

	private void CardClick(PhantomCardData data, bool isSelected)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		HandleSelectState(data.CardId);
		if (isSelected && Data.GuideType.HasValue && !ViewProxy.GuideManager.CheckCanExecuteAndShowFailTips(Data.GuideType.Value, data.ConfigId))
		{
			return;
		}
		if (isSelected && SelectedIdSet.Count >= LimitCount)
		{
			if (LimitCount > 1)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1079");
				return;
			}
			CancelChooseLastState();
		}
		HandleChooseState(data.CardId, isSelected);
		RefreshConfirmInteractive();
		RefreshTitle();
	}

	private void HandleChooseState(int selectId, bool isSelected)
	{
		Layout.GetLayoutItemByKey(selectId)?.SetChooseState(isSelected);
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

	private void HandleSelectState(int selectId)
	{
		if (CurrentSelectId != selectId)
		{
			if (CurrentSelectId != -1)
			{
				Layout.GetLayoutItemByKey(CurrentSelectId)?.SetSelectState(value: false);
			}
			PhantomArenaChooseCardItem layoutItemByKey = Layout.GetLayoutItemByKey(selectId);
			if (layoutItemByKey != null)
			{
				layoutItemByKey.SetSelectState(value: true);
				ViewProxy.ShowCardTips(layoutItemByKey.Card.Data, isCardItemShow: false);
			}
			CurrentSelectId = selectId;
		}
	}

	private void CancelSelectState()
	{
		if (CurrentSelectId != -1)
		{
			Layout.GetLayoutItemByKey(CurrentSelectId)?.SetSelectState(value: false);
			CurrentSelectId = -1;
			ViewProxy.HideCardTips();
		}
	}

	private void ResetToggleState(int selectId)
	{
		Layout.GetLayoutItemByKey(selectId)?.Card.SetToggleState((EToggleState)0, bFireEvent: false);
	}

	private void RefreshConfirmInteractive()
	{
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(SelectedIdSet.Count >= LimitCount);
	}

	private void RefreshTitle()
	{
		UUIText text = GetText(6);
		LguiUtil.Instance.SetLocalTextNew(text, "PhantomBattle_1124", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { SelectedIdSet.Count, LimitCount }));
	}

	public void RegisterViewProxy(PhantomArenaBattleProxy proxy)
	{
		ViewProxy = proxy;
	}

	public void SetChooseCardData(IChooseCardPanelData data)
	{
		Data = data;
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "BattleCardChooseById")
		{
			int num = int.Parse(configParams[1]);
			foreach (PhantomArenaChooseCardItem layoutItem in Layout.GetLayoutItemList())
			{
				if (layoutItem.Card.Data.ConfigId == num)
				{
					UUIItem rootItem = layoutItem.Card.GetRootItem();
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
