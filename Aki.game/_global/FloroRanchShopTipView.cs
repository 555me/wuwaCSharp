using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchShopTipView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int CloseButton = 0;

		public const int ToyTipItem = 1;

		public const int ToyLayout = 2;

		public const int ToyItemTemplate = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateToyItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchShopTipView _003C_003E4__this;

		private FloroRanchToyGridItem _003CtoyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchShopTipView floroRanchShopTipView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003CtoyItem_003E5__2 = new FloroRanchToyGridItem();
					_003CtoyItem_003E5__2.BindClickCallback(floroRanchShopTipView.OnClickToyItem);
					UUIItem item = floroRanchShopTipView.GetItem(3);
					UUIItem item2 = floroRanchShopTipView.GetItem(2);
					UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
					UniTask val2 = _003CtoyItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateToyItem_003Ed__11>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				floroRanchShopTipView.ToyItemList.Add(_003CtoyItem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtoyItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtoyItem_003E5__2 = null;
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

		public FloroRanchShopTipView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchShopTipView floroRanchShopTipView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0142;
					}
					List<UniTask> list = new List<UniTask>();
					floroRanchShopTipView.ToyItemList.Clear();
					floroRanchShopTipView.CurSelectToyPoint = -1;
					int enableToyCount = FloroRanchGamePlayModel.Instance.EnableToyCount;
					for (int i = 0; i < enableToyCount; i++)
					{
						list.Add(floroRanchShopTipView.CreateToyItem());
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				floroRanchShopTipView.ToyTipItem = new FloroRanchCommonTipItem();
				floroRanchShopTipView.ToyTipItem.TermGroup = ETermExplanationGroup.FloroRanchPopupToy;
				UUIItem item = floroRanchShopTipView.GetItem(1);
				val2 = floroRanchShopTipView.ToyTipItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0142;
				IL_0142:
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

	private readonly List<FloroRanchToyGridItem> ToyItemList = new List<FloroRanchToyGridItem>();

	private int CurSelectToyPoint = -1;

	private Action<int> SellCallback = (int point) =>
	{
	};

	private Action<bool> ShowToyListCallback = (bool isActive) =>
	{
	};

	private FloroRanchCommonTipItem ToyTipItem;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCloseButton));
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

	protected override void OnBeforeShow()
	{
		if (OpenParam != null)
		{
			FloroRanchShopTipViewParam floroRanchShopTipViewParam = (FloroRanchShopTipViewParam)OpenParam;
			int toyPoint = floroRanchShopTipViewParam.ToyPoint;
			SellCallback = floroRanchShopTipViewParam.SellCallback;
			ShowToyListCallback = floroRanchShopTipViewParam.ShowToyListCallback;
			if (SellCallback != null && ShowToyListCallback != null)
			{
				ShowToyListCallback(obj: false);
				RefreshToyView();
				ShowToyTip(toyPoint);
			}
		}
	}

	protected override void OnBeforeHide()
	{
		ShowToyListCallback(obj: true);
	}

	[AsyncStateMachine(typeof(_003CCreateToyItem_003Ed__11))]
	private UniTask CreateToyItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateToyItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateToyItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshToyView()
	{
		int enableToyCount = FloroRanchGamePlayModel.Instance.EnableToyCount;
		List<FloroRanchEntityBase> list = new List<FloroRanchEntityBase>();
		for (int i = 0; i < enableToyCount; i++)
		{
			FloroRanchEntityBase toyEntityByPoint = FloroRanchGamePlayModel.Instance.GetToyEntityByPoint(i);
			if (toyEntityByPoint != null)
			{
				list.Add(toyEntityByPoint);
			}
			else
			{
				list.Add(null);
			}
		}
		for (int j = 0; j < ToyItemList.Count; j++)
		{
			FloroRanchToyGridItem floroRanchToyGridItem = ToyItemList[j];
			if (list[j] != null)
			{
				floroRanchToyGridItem.RefreshItemGrid(list[j]);
			}
			else
			{
				floroRanchToyGridItem.RefreshItemGrid(null);
			}
		}
	}

	private void OnSellCallback(FloroRanchEntityBase entity)
	{
		CloseMe();
		SellCallback?.Invoke(CurSelectToyPoint);
	}

	private void OnClickToyItem(int point)
	{
		ShowToyTip(point);
	}

	private void HideToyTip()
	{
		if (CurSelectToyPoint != -1)
		{
			ToyItemList[CurSelectToyPoint]?.SetSelectState(isSelect: false);
		}
	}

	private void ShowToyTip(int point)
	{
		HideToyTip();
		if (CurSelectToyPoint != point)
		{
			CurSelectToyPoint = point;
		}
		ToyItemList[CurSelectToyPoint]?.SetSelectState(isSelect: true);
		FloroRanchEntityBase toyEntityByPoint = FloroRanchGamePlayModel.Instance.GetToyEntityByPoint(point);
		if (toyEntityByPoint != null)
		{
			ToyTipItem.RefreshInfoTipByParam(new FloroRanchCommonTipParam
			{
				TipType = EFloroRanchCommonTipType.Entity,
				EntityData = toyEntityByPoint,
				RemoveCallback = OnSellCallback
			});
		}
	}

	private void ClearData()
	{
		CurSelectToyPoint = -1;
	}

	private void OnClickCloseButton()
	{
		CloseMe();
		ClearData();
	}
}
