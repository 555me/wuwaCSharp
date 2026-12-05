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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGameShopInfoItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtName = 0;

		public const int TxtType = 1;

		public const int TxtDesc = 2;

		public const int BtnConfirm = 3;

		public const int ItemStoreCost = 4;

		public const int TextureCostIcon = 5;

		public const int TxtCost = 6;

		public const int TxtPlace = 7;

		public const int TxtItemRound = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeGameShopInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeGameShopInfoItem roverlikeGameShopInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeGameShopInfoItem.ConfirmBtn = new ButtonItem(roverlikeGameShopInfoItem.GetItem(3));
					roverlikeGameShopInfoItem.StoreCost = new RoverlikeGameShopCostItem();
					UniTask val = roverlikeGameShopInfoItem.StoreCost.CreateThenShowByActorAsync(((UActorComponent)roverlikeGameShopInfoItem.GetItem(4)).GetOwner());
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
				ITermExplanationRegistryParam param = new TermExplanationRegistryParam
				{
					UiText = roverlikeGameShopInfoItem.GetText(2),
					ViewType = ETermExplanationViewType.Center,
					ReportType = ETermExplanationReportType.Roverlike
				};
				TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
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

	private ButtonItem? ConfirmBtn;

	private RoverlikeGameShopCostItem? StoreCost;

	private Action? OnConfirm;

	private int InsideCurrencyItemId;

	public void BindOnConfirm(Action cb)
	{
		OnConfirm = cb;
	}

	public void SetCurrencyContext(int insideCurrencyItemId)
	{
		InsideCurrencyItemId = insideCurrencyItemId;
	}

	public void Refresh(IRoverlikeGameShopGridData? data)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			SetUiActive(visibility: false);
			return;
		}
		Nullable itemConfig = RoverlikeConfig.Instance.GetItemConfig(data.ShowItemId);
		if (!itemConfig.HasValue)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		UUIText text = GetText(0);
		LguiUtil instance = LguiUtil.Instance;
		RoverRogueItem value = itemConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		UUIText text2 = GetText(1);
		LguiUtil instance2 = LguiUtil.Instance;
		value = itemConfig.Value;
		instance2.SetLocalTextNew(text2, value.Type);
		UUIText text3 = GetText(2);
		LguiUtil instance3 = LguiUtil.Instance;
		value = itemConfig.Value;
		string desc = value.Desc;
		value = itemConfig.Value;
		instance3.SetLocalTextNew(text3, desc, value.DescParams());
		UUIText text4 = GetText(8);
		LguiUtil instance4 = LguiUtil.Instance;
		value = itemConfig.Value;
		instance4.SetLocalTextNew(text4, "RoverRogue_ItemDurationOutGame", new _003C_003Ez__ReadOnlySingleElementList<object>(value.RoomPassedRequired));
		value = itemConfig.Value;
		((UUIItem)text4).SetUIActive(value.Classify == 2);
		int gold = RoverlikeModel.Instance.Gold;
		StoreCost?.Refresh(data, InsideCurrencyItemId, gold);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!data.IsBought);
		}
	}

	private void OnClickConfirm()
	{
		OnConfirm?.Invoke();
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		ConfirmBtn?.SetFunction((int _) =>
		{
			OnClickConfirm();
		});
	}

	protected override void OnBeforeDestroy()
	{
		OnConfirm = null;
	}
}
