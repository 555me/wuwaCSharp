using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSelectSpecialView : RogueSelectBaseView
{
	private static class EComponent
	{
		public const int TopPanelItem = 0;

		public const int ElementPanelItem = 1;

		public const int SpecialItemLayout = 2;

		public const int RefreshButton = 3;

		public const int ConfirmButton = 4;

		public const int RefreshCostTexture = 5;

		public const int RefreshCostText = 6;

		public const int RefreshTimeText = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeSelectSpecialView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeSelectSpecialView roguelikeSelectSpecialView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					roguelikeSelectSpecialView.TopPanel = new TopPanel();
					roguelikeSelectSpecialView.TopPanel.CloseCallback = roguelikeSelectSpecialView.CloseMySelf;
					val2 = roguelikeSelectSpecialView.TopPanel.CreateThenShowByActorAsync(((UActorComponent)roguelikeSelectSpecialView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00ac;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ac;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0128:
					val.GetResult();
					val2 = roguelikeSelectSpecialView.TopPanel.RefreshCurrency(new List<int>(1) { 80100000 });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_00ac:
					val.GetResult();
					roguelikeSelectSpecialView.ElementPanel = new ElementPanel();
					val2 = roguelikeSelectSpecialView.ElementPanel.CreateThenShowByActorAsync(((UActorComponent)roguelikeSelectSpecialView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0128;
				}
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

	private GenericLayout<RoguelikeSelectSpecialItem, RogueGainEntry>? SpecialItemLayout;

	private RoguelikeSelectSpecialItem? CurChooseSpecialItem;

	private RogueGainEntry? CurRogueGainEntry;

	private RoguelikeChooseData? RoguelikeChooseData;

	private TopPanel? TopPanel;

	private ElementPanel? ElementPanel;

	public RoguelikeSelectSpecialView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickRefreshButton));
		num++;
		span2[num] = (4, new Action(OnClickConfirmButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RoguelikeChooseData = OpenParam as RoguelikeChooseData;
		if (RoguelikeChooseData == null)
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)59, "RoguelikeSelectSpecialView无效输入", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SpecialItemLayout = new GenericLayout<RoguelikeSelectSpecialItem, RogueGainEntry>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateSpecialItem);
		RoguelikeModel.Instance.CurrentRogueGainEntry = null;
		TopPanel.CloseCallback = CloseMySelf;
		RefreshUi();
	}

	private void RefreshUi()
	{
		RefreshElementPanel();
		RefreshSpecialItemLayout();
		RefreshBottomPanel();
	}

	private void RefreshSpecialItemLayout()
	{
		List<RogueGainEntry> rogueGainEntryList = RoguelikeChooseData.RogueGainEntryList;
		SpecialItemLayout.RefreshByData(rogueGainEntryList, null, playGridAnim: true);
	}

	private void RefreshElementPanel()
	{
		ElementPanel.Refresh();
	}

	private void RefreshBottomPanel()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		int value = RoguelikeChooseData.MaxTime.Value;
		int num = value - RoguelikeChooseData.UseTime.Value;
		UUIText text = GetText(7);
		if (num <= 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoguelikeView_29_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, value }));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoguelikeView_28_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, value }));
		}
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(value > 0);
		((UUISelectableComponent)GetButton(4)).SetSelfInteractive(CurRogueGainEntry != null);
		IReadOnlyList<NumItem> costCurrency = RoguelikeChooseData.CostCurrency;
		if (costCurrency.Count > 0)
		{
			NumItem val = costCurrency[0];
			bool flag = InventoryModel.Instance.GetItemCountByConfigId(val.Id) >= val.Count;
			string textStringId = (flag ? "RogueSpecialRefreshCost" : "RogueSpecialRefreshCost_Not");
			LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(val.Count));
			Nullable rogueCurrencyConfig = RoguelikeConfig.Instance.GetRogueCurrencyConfig(val.Id);
			RogueCurrency value2 = rogueCurrencyConfig.Value;
			SetTextureByPath(value2.IconSmall, GetTexture(5));
			((UUISelectableComponent)GetButton(3)).SetSelfInteractive((num > 0) & flag);
		}
	}

	protected override void OnDescModelChange()
	{
		RefreshSpecialItemLayout();
	}

	private RoguelikeSelectSpecialItem CreateSpecialItem()
	{
		return new RoguelikeSelectSpecialItem(OnClickRoguelikeSpecialItem);
	}

	private void OnClickRefreshButton()
	{
		if (RoguelikeChooseData.UseTime.Value < RoguelikeChooseData.MaxTime.Value)
		{
			RoguelikeController.Instance.RoguelikeRefreshGainRequest(RoguelikeChooseData.Index);
		}
	}

	private void OnClickConfirmButton()
	{
		RoguelikeModel.Instance.CurrentRogueGainEntry = CurRogueGainEntry;
		RoguelikeController.Instance.RogueChooseDataResultRequest(EPerkType.Special);
	}

	private void OnClickRoguelikeSpecialItem(RoguelikeSelectSpecialItem item, RogueGainEntry data)
	{
		if (CurChooseSpecialItem == item)
		{
			CurChooseSpecialItem = null;
			item.SetSelect(state: false);
			CurRogueGainEntry = null;
			RogueGainEntry rogueGainEntry = null;
			ElementPanel.Refresh(rogueGainEntry);
			RefreshBottomPanel();
			return;
		}
		if (CurChooseSpecialItem != null)
		{
			CurChooseSpecialItem.SetSelect(state: false);
		}
		CurChooseSpecialItem = item;
		item.SetSelect(state: true);
		CurRogueGainEntry = data;
		ElementPanel.Refresh(data);
		RefreshBottomPanel();
	}

	protected override void RoguelikeChooseDataResult(RogueGainEntry newRogueGainEntry, RogueGainEntry oldRogueGainEntry, bool isSuccess, int bindId, RoguelikeChooseDataResultResponse response)
	{
		if (!isSuccess || bindId != RoguelikeChooseData?.Index)
		{
			return;
		}
		UiManager.Instance.CloseAndOpenView(ViewInfo.Name, EUiViewName.RoguelikeSpecialDetailView, new object[2]
		{
			newRogueGainEntry,
			RoguelikeController.Instance.CreateCloseViewCallBack(response, (bool? _) =>
			{
				RogueSelectResult rogueSelectResult = new RogueSelectResult(RoguelikeModel.Instance.RogueInfo.PhantomEntry, oldRogueGainEntry, null);
				if (rogueSelectResult.GetNewUnlockAffixEntry().Count > 0)
				{
					UiManager.Instance.OpenView(EUiViewName.CommonSelectResultView, rogueSelectResult);
				}
			})
		});
	}

	protected override void RoguelikeRefreshGain(int index)
	{
		RoguelikeModel.Instance.CurrentRogueGainEntry = null;
		RoguelikeChooseData roguelikeChooseDataById = RoguelikeModel.Instance.GetRoguelikeChooseDataById(index);
		RoguelikeChooseData = roguelikeChooseDataById;
		CurChooseSpecialItem = null;
		CurRogueGainEntry = null;
		RefreshUi();
	}
}
