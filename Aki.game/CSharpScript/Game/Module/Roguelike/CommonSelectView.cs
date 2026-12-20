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

public class CommonSelectView(UiViewInfo Info) : RogueSelectBaseView(Info)
{
	private class ECommonSelectViewCom
	{
		public const int PhantomPanelItem = 0;

		public const int TopPanelItem = 1;

		public const int CommonSelectItemListLayout = 2;

		public const int CommonSelectItem = 3;

		public const int ElementPanelItem = 4;

		public const int ConfirmBtn = 5;

		public const int RefreshBtn = 6;

		public const int RefreshCostTexture = 7;

		public const int RefreshCostText = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonSelectView commonSelectView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					commonSelectView.PhantomInfoPanel = new PhantomInfoPanel();
					val2 = commonSelectView.PhantomInfoPanel.CreateThenShowByActorAsync(((UActorComponent)commonSelectView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0095;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0111:
					val.GetResult();
					commonSelectView.TopPanel = new TopPanel();
					val2 = commonSelectView.TopPanel.CreateThenShowByActorAsync(((UActorComponent)commonSelectView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
						return;
					}
					break;
					IL_0095:
					val.GetResult();
					commonSelectView.ElementPanel = new ElementPanel();
					val2 = commonSelectView.ElementPanel.CreateThenShowByActorAsync(((UActorComponent)commonSelectView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0111;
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

	protected RoguelikeChooseData? RoguelikeChooseData;

	protected TopPanel? TopPanel;

	protected ElementPanel? ElementPanel;

	protected PhantomInfoPanel? PhantomInfoPanel;

	protected ButtonItem? ButtonItem;

	protected ButtonItem? RefreshButtonItem;

	protected GenericLayout<CommonSelectItem, RogueGainEntry>? CommonSelectItemLayout;

	protected CommonSelectItem? CurSelectItem;

	protected double LastRefreshTime;

	protected bool IsFirstOpen = true;

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	private void ConfirmBtn(int _)
	{
		CommonSelectItem commonSelectItem = GetCommonSelectItem();
		if (commonSelectItem != null)
		{
			RoguelikeModel.Instance.CurrentRogueGainEntry = commonSelectItem.RogueGainEntry;
			RoguelikeController.Instance.RogueChooseDataResultRequest(EPerkType.Phantom);
		}
	}

	private void RefreshBtn(int _)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (!(serverTime - LastRefreshTime < 1.0) || LastRefreshTime == 0.0)
		{
			LastRefreshTime = serverTime;
			RoguelikeController.Instance.RoguelikeRefreshGainRequest(RoguelikeChooseData.Index);
		}
	}

	private CommonSelectItem? GetCommonSelectItem()
	{
		foreach (CommonSelectItem layoutItem in CommonSelectItemLayout.GetLayoutItemList())
		{
			if (layoutItem.IsSelect())
			{
				return layoutItem;
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeModel.Instance.CurrentRogueGainEntry = null;
		RoguelikeChooseData = OpenParam as RoguelikeChooseData;
		TopPanel.CloseCallback = CloseMySelf;
		PhantomInfoPanel.Update(RoguelikeModel.Instance.RogueInfo.PhantomEntry);
		ButtonItem = new ButtonItem(((ULGUIBehaviour)GetButton(5)).GetRootComponent());
		ButtonItem.SetFunction(ConfirmBtn);
		RefreshButtonItem = new ButtonItem(((ULGUIBehaviour)GetButton(6)).GetRootComponent());
		RefreshButtonItem.SetFunction(RefreshBtn);
		CommonSelectItemLayout = new GenericLayout<CommonSelectItem, RogueGainEntry>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateCommonSelectItem);
		TopPanel? topPanel = TopPanel;
		if (topPanel != null)
		{
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = 80100000;
			topPanel.RefreshCurrency(list);
		}
		Refresh();
	}

	protected override void OnBeforeShow()
	{
		if (!IsFirstOpen)
		{
			TopPanel?.RefreshTabBtn();
			OnDescModelChange();
		}
		else
		{
			IsFirstOpen = false;
		}
	}

	protected CommonSelectItem CreateCommonSelectItem()
	{
		CommonSelectItem commonSelectItem = new CommonSelectItem();
		commonSelectItem.SetClickCallBack(RefreshPreview);
		return commonSelectItem;
	}

	protected override void OnBeforeDestroy()
	{
		TopPanel.Destroy();
		ElementPanel.Destroy();
		PhantomInfoPanel.Destroy();
	}

	protected override void RoguelikeChooseDataResult(RogueGainEntry newRogueGainEntry, RogueGainEntry oldRogueGainEntry, bool isSuccess, int bindId, RoguelikeChooseDataResultResponse response)
	{
		if (!isSuccess || bindId != RoguelikeChooseData?.Index)
		{
			return;
		}
		CommonSelectItem commonSelectItem = GetCommonSelectItem();
		if (commonSelectItem == null)
		{
			return;
		}
		RogueSelectResult rogueSelectResult = new RogueSelectResult(newRogueGainEntry, oldRogueGainEntry, commonSelectItem.RogueGainEntry);
		bool flag = response.ExtraRogueGainEntrys.Count > 0;
		if (flag)
		{
			rogueSelectResult.IsShowCommon = true;
			using IEnumerator<RogueGainEntry> enumerator = response.ExtraRogueGainEntrys.GetEnumerator();
			if (enumerator.MoveNext())
			{
				RogueGainEntry current = enumerator.Current;
				rogueSelectResult.ExtraRogueGainEntry = new RogueGainEntry(current);
			}
		}
		if (rogueSelectResult.GetNewUnlockAffixEntry().Count <= 0 && !flag)
		{
			UiManager.Instance.CloseView(ViewInfo.Name);
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.CommonSelectResultView, rogueSelectResult, (bool _, int _) =>
		{
			CloseMe();
		});
	}

	protected override void OnDescModelChange()
	{
		foreach (CommonSelectItem layoutItem in CommonSelectItemLayout.GetLayoutItemList())
		{
			layoutItem.RefreshPanel();
		}
		RefreshPreview(CurSelectItem);
	}

	protected override void RoguelikeRefreshGain(int index)
	{
		RoguelikeModel.Instance.CurrentRogueGainEntry = null;
		RoguelikeChooseData roguelikeChooseDataById = RoguelikeModel.Instance.GetRoguelikeChooseDataById(index);
		RoguelikeChooseData = roguelikeChooseDataById;
		Refresh();
	}

	private void Refresh()
	{
		RefreshPhantomSelectItemList();
		RefreshTopPanel();
		RefreshElementPanel();
		RefreshPhantomInfoPanel();
		RefreshPreview(CurSelectItem);
		RefreshBtnText();
		RefreshRefreshBtnText();
	}

	protected void RefreshPhantomSelectItemList()
	{
		CommonSelectItemLayout.RefreshByData(RoguelikeChooseData.RogueGainEntryList ?? new List<RogueGainEntry>(), () =>
		{
			GenericLayout<CommonSelectItem, RogueGainEntry>? commonSelectItemLayout = CommonSelectItemLayout;
			if (commonSelectItemLayout != null)
			{
				UUIInturnAnimController? uiAnimController = commonSelectItemLayout.GetUiAnimController();
				if (uiAnimController != null)
				{
					uiAnimController.Play("", -1, false);
				}
			}
		});
	}

	protected void RefreshTopPanel()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		foreach (RogueGainEntry rogueGainEntry in RoguelikeChooseData.RogueGainEntryList)
		{
			Nullable rogueBuffConfig = RoguelikeConfig.Instance.GetRogueBuffConfig(rogueGainEntry.ConfigId);
			if (rogueBuffConfig.HasValue)
			{
				RogueBuffPool valueOrDefault = rogueBuffConfig.GetValueOrDefault();
				if (valueOrDefault.PerkType == 5)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			TopPanel.RefreshTitle("RoguelikeView_11_Text");
			TopPanel.RefreshSelectTipsText("RoguelikeView_12_Text", false);
		}
		else
		{
			TopPanel.RefreshTitle("RoguelikeView_9_Text");
			TopPanel.RefreshSelectTipsText("RoguelikeView_10_Text", false, SceneTeamModel.Instance.GetTeamNormalRoleLength() - 1);
		}
	}

	protected void RefreshElementPanel()
	{
		ElementPanel.Refresh();
	}

	protected void RefreshPhantomInfoPanel()
	{
		PhantomInfoPanel.Refresh();
	}

	protected void RefreshBtnText()
	{
		ButtonItem.SetShowText("RoguelikeView_13_Text");
	}

	protected void RefreshRefreshBtnText()
	{
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		int? useTime = RoguelikeChooseData.UseTime;
		int? maxTime = RoguelikeChooseData.MaxTime;
		RefreshButtonItem.SetActive(maxTime > 0);
		int? num = maxTime - useTime;
		if (num <= 0)
		{
			RefreshButtonItem.SetLocalTextNew("RoguelikeView_29_Text", num, maxTime);
		}
		else
		{
			RefreshButtonItem.SetLocalTextNew("RoguelikeView_28_Text", num, maxTime);
		}
		IReadOnlyList<NumItem> costCurrency = RoguelikeChooseData.CostCurrency;
		if (costCurrency.Count > 0)
		{
			NumItem val = costCurrency[0];
			bool flag = InventoryModel.Instance.GetItemCountByConfigId(val.Id) >= val.Count;
			string textStringId = (flag ? "RogueSpecialRefreshCost" : "RogueSpecialRefreshCost_Not");
			LguiUtil.Instance.SetLocalTextNew(GetText(8), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(val.Count));
			RefreshButtonItem.SetEnableClick((num > 0) & flag);
			Nullable rogueCurrencyConfig = RoguelikeConfig.Instance.GetRogueCurrencyConfig(val.Id);
			RogueCurrency value = rogueCurrencyConfig.Value;
			SetTextureByPath(value.IconSmall, GetTexture(7));
		}
	}

	protected void RefreshPreview(CommonSelectItem? selectItem = null)
	{
		if (selectItem == null)
		{
			ButtonItem.SetEnableClick(state: false);
			PhantomInfoPanel.RefreshPhantomEntryItemRefreshPreview();
			ElementPanel.Refresh();
		}
		else
		{
			CurSelectItem = (selectItem.IsSelect() ? selectItem : null);
			ButtonItem.SetEnableClick(selectItem.IsSelect());
			RogueGainEntry rogueGainEntry = selectItem?.RogueGainEntry;
			PhantomInfoPanel.RefreshPhantomEntryItemRefreshPreview(rogueGainEntry?.ElementDict);
			ElementPanel.Refresh(rogueGainEntry);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 2 && int.TryParse(configParams[0], out var _))
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		UUIItem val = null;
		if (configParams[1] == "Attribute")
		{
			val = PhantomInfoPanel?.GetAttributeItem(int.Parse(configParams[0]));
		}
		else if (configParams[1] == "Cost")
		{
			val = TopPanel?.GetCostItemByIndex(int.Parse(configParams[0]));
		}
		if (val != null)
		{
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
