using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class TopPanel : UiPanelBase
{
	private class ETopPanelCom
	{
		public const int PopupCaptionItem = 0;

		public const int BackBtn = 1;

		public const int TabToggle = 2;

		public const int DescText = 3;

		public const int TotalInfoBtn = 4;

		public const int SelectTipsText = 5;

		public const int SelectTipsText2 = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCurrency_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TopPanel _003C_003E4__this;

		public List<int> currencyList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TopPanel topPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = topPanel.PopupCaptionItem.SetCurrencyItemList(currencyList.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrency_003Ed__12>(ref val2, ref this);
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

	private PopupCaptionItem? PopupCaptionItem;

	private readonly Action<EToggleState> TabBtn = (EToggleState state) =>
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		RoguelikeModel.Instance.UpdateDescModel((int)state == 1);
	};

	private readonly Action TotalInfoBtn = () =>
	{
		RoguelikeController.Instance.OpenRogueInfoView();
	};

	public Action? CloseCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(BackBtn));
		num++;
		span2[num] = (2, TabBtn);
		num++;
		span2[num] = (4, TotalInfoBtn);
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		PopupCaptionItem = new PopupCaptionItem(GetItem(0));
		PopupCaptionItem.SetCloseBtnActive(state: false);
		PopupCaptionItem.SetHelpBtnActive(state: false);
	}

	protected override void OnBeforeShow()
	{
		RefreshTabBtn();
	}

	public void RefreshTabBtn()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(RoguelikeModel.Instance.GetDescModel() == EDescModel.SIMPLE);
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, true, false, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		CloseCallback = null;
	}

	public void RefreshTitle(string titleText)
	{
		PopupCaptionItem.SetTitleByTextIdAndArgNew(titleText);
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrency_003Ed__12))]
	public UniTask RefreshCurrency(List<int> currencyList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrency_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.currencyList = currencyList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrency_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshSelectTipsText(string selectTipsText, bool isUseTypeB = false, params object[] args)
	{
		if (isUseTypeB)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(6), selectTipsText, args);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), selectTipsText, args);
		}
	}

	public void EmptySelectTipsText()
	{
		GetText(5).SetText("", true);
	}

	private void BackBtn()
	{
		CloseCallback?.Invoke();
	}

	public UUIItem? GetCostItemByIndex(int index)
	{
		List<CommonCurrencyItem> list = PopupCaptionItem?.GetCurrencyItemList();
		if (list != null && list.Count > index)
		{
			return list[index].GetRootItem();
		}
		return null;
	}
}
