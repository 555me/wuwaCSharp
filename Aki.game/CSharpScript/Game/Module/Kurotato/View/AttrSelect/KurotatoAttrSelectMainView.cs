using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

public class KurotatoAttrSelectMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildComp
	{
		public const int CommonPopupPanel = 0;

		public const int TextChangeNum = 1;

		public const int HorizontalLayoutAttr = 2;

		public const int CardItem = 3;

		public const int BtnRefresh = 4;

		public const int TextNum = 5;

		public const int TextDiscountNum = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePopupPanel_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoAttrSelectMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoAttrSelectMainView kurotatoAttrSelectMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoAttrSelectMainView.CommonPopupPanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoAttrSelectMainView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePopupPanel_003Ed__9>(ref val2, ref this);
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
				kurotatoAttrSelectMainView.CommonPopupPanel.SetCloseCb(() =>
				{
					UiManager.Instance.OpenView(EUiViewName.KurotatoPauseView);
				});
				kurotatoAttrSelectMainView.CommonPopupPanel.SetHelpButtonCallBack(() =>
				{
					int helpIdAttrSelect = KurotatoConfig.Instance.GetHelpIdAttrSelect();
					HelpController.Instance.OpenHelpById(helpIdAttrSelect);
				});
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoAttrSelectMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoAttrSelectMainView kurotatoAttrSelectMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoAttrSelectMainView.CreateAttrSelectLayout();
					UniTask val = UniTask.WhenAll(new UniTask[1] { kurotatoAttrSelectMainView.CreatePopupPanel() });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
	private struct _003COnClickSelectFunctionImpAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoAttrSelectMainView _003C_003E4__this;

		public int selectionId;

		private int _003CrewardIndex_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoAttrSelectMainView kurotatoAttrSelectMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				}
				if (!kurotatoAttrSelectMainView.RequestPending)
				{
					kurotatoAttrSelectMainView.RequestPending = true;
					_003CrewardIndex_003E5__2 = KurotatoModel.Instance.GetUpgradeRewardIndex();
					val = KurotatoController.Instance.RequestKurotatoUpgradeRewardSelect(selectionId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnClickSelectFunctionImpAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0093;
				}
				goto end_IL_000e;
				IL_0093:
				if (!val.GetResult())
				{
					kurotatoAttrSelectMainView.RequestPending = false;
				}
				else if (KurotatoModel.Instance.GetUpgradeRewardIndex() == _003CrewardIndex_003E5__2)
				{
					kurotatoAttrSelectMainView.ClearAttrSelectLayout();
				}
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
	private struct _003CRequestRefreshAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoAttrSelectMainView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoAttrSelectMainView kurotatoAttrSelectMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = KurotatoController.Instance.RequestKurotatoUpgradeRewardRefresh().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestRefreshAsync_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					kurotatoAttrSelectMainView.RequestPending = false;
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

	private readonly KurotatoCommonPopupPanel CommonPopupPanel = new KurotatoCommonPopupPanel();

	private GenericLayout<KurotatoAttrSelectCard, IKurotatoAttrSelectCardData>? AttrSelectLayout;

	private bool RequestPending;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickRefresh));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.KurotatoOnUpgradeRewardDataChanged, (Action)OnUpgradeRewardChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.KurotatoOnUpgradeRewardDataChanged, (Action)OnUpgradeRewardChanged);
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

	[AsyncStateMachine(typeof(_003CCreatePopupPanel_003Ed__9))]
	private UniTask CreatePopupPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePopupPanel_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePopupPanel_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateAttrSelectLayout()
	{
		AttrSelectLayout = new GenericLayout<KurotatoAttrSelectCard, IKurotatoAttrSelectCardData>((UUILayoutBase)(object)GetHorizontalLayout(2), () =>
		{
			KurotatoAttrSelectCard kurotatoAttrSelectCard = new KurotatoAttrSelectCard();
			kurotatoAttrSelectCard.SetFunctionCb(OnClickSelectFunction);
			kurotatoAttrSelectCard.SetAttrPreviewCb(OnCardAttrPreview);
			return kurotatoAttrSelectCard;
		});
	}

	protected override void OnStart()
	{
		RefreshAttrSelectLayout();
		RefreshBtnRefresh();
		RefreshChangeNum();
		CommonPopupPanel.SetTitleLocalText("Kurotato_LevelUp_Title");
	}

	protected override void OnBeforeShow()
	{
		CommonPopupPanel.HideAttrChangeFx();
		OnUpgradeRewardChanged();
	}

	private void RefreshAttrSelectLayout()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		KurotatoConfig instance2 = KurotatoConfig.Instance;
		int roleId = instance.GetRoleId();
		Nullable characterById = instance2.GetCharacterById(roleId);
		object obj;
		KurotatoCharacter valueOrDefault;
		if (!characterById.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = characterById.GetValueOrDefault();
			obj = valueOrDefault.RecommendedTagsIter();
		}
		IEnumerable<string> enumerable = (IEnumerable<string>)obj;
		List<string> list = ((enumerable != null) ? new List<string>(enumerable) : new List<string>());
		object obj2;
		if (!characterById.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = characterById.GetValueOrDefault();
			obj2 = valueOrDefault.ExcludedRecommendItemIdsIter();
		}
		IEnumerable<int> enumerable2 = (IEnumerable<int>)obj2;
		List<int> list2 = ((enumerable2 != null) ? new List<int>(enumerable2) : new List<int>());
		CommonPopupPanel.ClearAttrPreview();
		foreach (KurotatoAttrSelectCard item in AttrSelectLayout?.GetLayoutItemList() ?? new List<KurotatoAttrSelectCard>())
		{
			item.ClearAttrPreviewSelection();
		}
		List<IKurotatoAttrSelectCardData> list3 = new List<IKurotatoAttrSelectCardData>();
		foreach (KurotatoItemRewardPbData upgradeRewardDatum in instance.GetUpgradeRewardData())
		{
			Nullable itemConfigByItemId = instance2.GetItemConfigByItemId(upgradeRewardDatum.ItemId);
			object obj3;
			if (!itemConfigByItemId.HasValue)
			{
				obj3 = null;
			}
			else
			{
				KurotatoItem valueOrDefault2 = itemConfigByItemId.GetValueOrDefault();
				obj3 = valueOrDefault2.TagsIter();
			}
			IEnumerable<string> enumerable3 = (IEnumerable<string>)obj3;
			List<string> list4 = ((enumerable3 != null) ? new List<string>(enumerable3) : new List<string>());
			bool flag = list2.Contains(upgradeRewardDatum.ItemId);
			bool isRecommend = false;
			if (!flag)
			{
				foreach (string item2 in list)
				{
					if (list4.Contains(item2))
					{
						isRecommend = true;
						break;
					}
				}
			}
			list3.Add(new KurotatoAttrSelectCardData
			{
				ItemId = upgradeRewardDatum.ItemId,
				SelectionId = upgradeRewardDatum.SelectionId,
				IsRecommend = isRecommend,
				SelectType = EKurotatoAttrSelectType.Upgrade
			});
		}
		AttrSelectLayout.RefreshByData(list3, null, playGridAnim: true);
	}

	private void ClearAttrSelectLayout()
	{
		CommonPopupPanel.ClearAttrPreview();
		AttrSelectLayout?.RefreshByData(new List<IKurotatoAttrSelectCardData>());
	}

	private void RefreshBtnRefresh()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		int refreshCost = instance.GetRefreshCost();
		UUIText text = GetText(5);
		text.SetText(refreshCost.ToString(), true);
		((UUIItem)GetText(6)).SetUIActive(false);
		bool flag = instance.BattleData.GetCurrencyCount() < refreshCost;
		((UUISelectableComponent)GetButton(4)).SetSelfInteractive(!flag);
		bool flag2 = flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
	}

	private void RefreshChangeNum()
	{
		KurotatoModel instance = KurotatoModel.Instance;
		int upgradeRewardIndex = instance.GetUpgradeRewardIndex();
		int upgradeRewardCount = instance.GetUpgradeRewardCount();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Kurotato_Levelchoose", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			upgradeRewardIndex.ToString(),
			upgradeRewardCount.ToString()
		}));
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || configParams[0] != "UpgradeRecommend")
		{
			return null;
		}
		if (!int.TryParse(configParams[1], out var result))
		{
			return null;
		}
		int num = result - 1;
		if (num < 0)
		{
			return null;
		}
		return GetNthRecommendCard(num)?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private KurotatoAttrSelectCard? GetNthRecommendCard(int idx)
	{
		int num = 0;
		foreach (KurotatoAttrSelectCard item in AttrSelectLayout?.GetLayoutItemList() ?? new List<KurotatoAttrSelectCard>())
		{
			if (item.IsRecommend())
			{
				if (num == idx)
				{
					return item;
				}
				num++;
			}
		}
		return null;
	}

	private void OnClickRefresh()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!RequestPending)
		{
			KurotatoModel instance = KurotatoModel.Instance;
			if (instance.BattleData.GetCurrencyCount() < instance.GetRefreshCost())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Kurotato_Insufficient_Gold_Coins");
				return;
			}
			RequestPending = true;
			UniTaskExtensions.Forget(RequestRefreshAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CRequestRefreshAsync_003Ed__20))]
	private UniTask RequestRefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRefreshAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRefreshAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickSelectFunction(int selectionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OnClickSelectFunctionImpAsync(selectionId));
	}

	[AsyncStateMachine(typeof(_003COnClickSelectFunctionImpAsync_003Ed__22))]
	private UniTask OnClickSelectFunctionImpAsync(int selectionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnClickSelectFunctionImpAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.selectionId = selectionId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnClickSelectFunctionImpAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnUpgradeRewardChanged()
	{
		RequestPending = false;
		RefreshAttrSelectLayout();
		RefreshBtnRefresh();
		RefreshChangeNum();
	}

	private void OnCardAttrPreview(int selectionId, bool active, IReadOnlyList<IKurotatoAttrPreviewDelta> deltas)
	{
		if (!active)
		{
			CommonPopupPanel.ClearAttrPreview();
			return;
		}
		CommonPopupPanel.ShowAttrPreview(deltas);
		foreach (KurotatoAttrSelectCard item in AttrSelectLayout?.GetLayoutItemList() ?? new List<KurotatoAttrSelectCard>())
		{
			if (item.GetSelectionId() != selectionId)
			{
				item.ClearAttrPreviewSelection();
			}
		}
	}
}
