using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.View.Components;
using CSharpScript.Game.Module.Kurotato.View.Overview;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

public class KurotatoPopupWeaponDetailView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int BtnClose = 0;

		public const int TipItem = 1;

		public const int BtnLeft = 2;

		public const int BtnRight = 3;

		public const int ScrollView = 4;

		public const int ItemGrid = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateWeaponTipAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPopupWeaponDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupWeaponDetailView kurotatoPopupWeaponDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoPopupWeaponDetailView.ItemTip.CreateThenShowByActorAsync(((UActorComponent)kurotatoPopupWeaponDetailView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateWeaponTipAsync_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoPopupWeaponDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoPopupWeaponDetailView kurotatoPopupWeaponDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IKurotatoPopupItemDetailOpenParam kurotatoPopupItemDetailOpenParam = (IKurotatoPopupItemDetailOpenParam)kurotatoPopupWeaponDetailView.OpenParam;
					kurotatoPopupWeaponDetailView.ItemTip.IsOutside = kurotatoPopupItemDetailOpenParam.IsOutSide == true;
					UniTask val = kurotatoPopupWeaponDetailView.CreateWeaponTipAsync();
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

	private readonly KurotatoItemInfoTipPanel ItemTip = new KurotatoItemInfoTipPanel();

	private List<KurotatoCardTip> CardData = new List<KurotatoCardTip>();

	private int Index;

	private KurotatoWeaponSmallItemGrid? SelectItem;

	private GenericScrollViewNew<KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>? WeaponScrollList;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickClose));
		num++;
		span2[num] = (2, new Action(OnClickLeft));
		num++;
		span2[num] = (3, new Action(OnClickRight));
		BtnBindInfo = list2;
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

	[AsyncStateMachine(typeof(_003CCreateWeaponTipAsync_003Ed__9))]
	private UniTask CreateWeaponTipAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateWeaponTipAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateWeaponTipAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CreateWeaponScrollList();
		IKurotatoPopupItemDetailOpenParam kurotatoPopupItemDetailOpenParam = (IKurotatoPopupItemDetailOpenParam)OpenParam;
		CardData = kurotatoPopupItemDetailOpenParam.CardData;
		Index = kurotatoPopupItemDetailOpenParam.Index;
		RefreshScrollList();
		RefreshArrows();
	}

	private void CreateWeaponScrollList()
	{
		WeaponScrollList = new GenericScrollViewNew<KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>(GetScrollViewWithScrollbar(4), () =>
		{
			KurotatoWeaponSmallItemGrid kurotatoWeaponSmallItemGrid = new KurotatoWeaponSmallItemGrid();
			kurotatoWeaponSmallItemGrid.BindCallback(OnClickGrid);
			return kurotatoWeaponSmallItemGrid;
		});
	}

	private void RefreshScrollList()
	{
		KurotatoModel instance = KurotatoModel.Instance;
		List<IKurotatoSmallItemGridData> list = new List<IKurotatoSmallItemGridData>();
		foreach (KurotatoCardTip cardDatum in CardData)
		{
			list.Add(new KurotatoSmallItemGridData
			{
				Type = cardDatum.CardType,
				Id = ((cardDatum.IsConfigId == true) ? cardDatum.SelectId : instance.GetWeaponDataByIncId(cardDatum.SelectId).WeaponId),
				IncId = cardDatum.SelectId,
				Count = 0
			});
		}
		WeaponScrollList.RefreshByData(list, () =>
		{
			RefreshItemTip();
		});
	}

	private void RefreshItemTip()
	{
		Index = Math.Max(0, Math.Min(Index, CardData.Count - 1));
		if (CardData.Count != 0)
		{
			SelectItem?.SetSelected(bSelected: false);
			SelectItem = WeaponScrollList.GetScrollItemByIndex(Index);
			UUIItem itemByIndex = WeaponScrollList.GetItemByIndex(Index);
			ItemTip.Refresh(CardData[Index].CardType, CardData[Index].SelectId, tipShowLeft: true, showBuildInfo: false);
			SelectItem?.SetSelected(bSelected: true);
			if (itemByIndex != null)
			{
				WeaponScrollList.LateScrollTo(itemByIndex);
			}
			RefreshArrows();
		}
	}

	private void RefreshArrows()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = CardData.Count > 1;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		UUIButtonComponent? button2 = GetButton(3);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(uIActive);
			}
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickLeft()
	{
		if (CardData.Count > 1)
		{
			Index = ((Index <= 0) ? (CardData.Count - 1) : (Index - 1));
			RefreshItemTip();
		}
	}

	private void OnClickRight()
	{
		if (CardData.Count > 1)
		{
			Index = ((Index < CardData.Count - 1) ? (Index + 1) : 0);
			RefreshItemTip();
		}
	}

	private void OnClickGrid(IKurotatoSmallItemGridData data, EToggleState state, int gridIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectItem?.SetSelected(bSelected: false);
			Index = gridIndex;
			RefreshItemTip();
		}
	}
}
