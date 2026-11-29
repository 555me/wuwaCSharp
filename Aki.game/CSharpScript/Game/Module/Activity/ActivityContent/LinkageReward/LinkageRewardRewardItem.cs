using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;

public class LinkageRewardRewardItem : GridProxyAbstract<TimePointRewardData>
{
	private static class EComponents
	{
		public const int BtnReward = 0;

		public const int TxtDay = 1;

		public const int SprBgLock = 2;

		public const int SprBgSelect = 3;

		public const int SprBgFinish = 4;

		public const int UiItemItemBaseB = 5;

		public const int PnlRectLock = 6;

		public const int PnlRectSelect = 7;

		public const int PnlRectFinish = 8;

		public const int ItemRedDot = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LinkageRewardRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LinkageRewardRewardItem CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				UUIItem item = CS_0024_003C_003E8__locals6.GetItem(5);
				if (item != null)
				{
					CS_0024_003C_003E8__locals6.RewardItemGrid = new SmallItemGrid();
					CS_0024_003C_003E8__locals6.RewardItemGrid.Initialize(((UActorComponent)item).GetOwner());
					CS_0024_003C_003E8__locals6.RewardItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
					CS_0024_003C_003E8__locals6.RewardItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
					{
						CS_0024_003C_003E8__locals6.OnClickedGrid();
					});
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00d1;
				}
				goto end_IL_000e;
				IL_00d1:
				val.GetResult();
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

	private TimePointRewardData? Data;

	private SmallItemGrid? RewardItemGrid;

	private int TipItemConfigId;

	public Action<int, int, bool>? OnClickToGet;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(TimePointRewardData data, bool isSelected, int gridIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GridIndex = gridIndex;
		ClearRewardVisual();
		if (data == null)
		{
			return;
		}
		Nullable byId = LinkageRewardActivityConfig.Instance.GetById(data.Id);
		int num;
		if (!byId.HasValue)
		{
			num = 0;
		}
		else
		{
			LinkageReward valueOrDefault = byId.GetValueOrDefault();
			num = valueOrDefault.DropId;
		}
		int num2 = num;
		if (num2 > 0)
		{
			ETimePointRewardState rewardState = data.RewardState;
			ApplyRewardState(rewardState, gridIndex);
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(num2);
			if (dropPackagePreviewItemList.Count > 0 && RewardItemGrid != null)
			{
				TItem tItem = dropPackagePreviewItemList[0];
				TipItemConfigId = tItem.ItemData.ItemId;
				PropSmallItemGrid parameters = new PropSmallItemGrid
				{
					Data = Data,
					ItemConfigId = tItem.ItemData.ItemId,
					BottomText = tItem.Count.ToString(),
					IsLockVisible = (rewardState == ETimePointRewardState.Lock),
					IsReceivableVisible = false,
					IsReceivedVisible = (rewardState == ETimePointRewardState.UnlockAndClaimed)
				};
				RewardItemGrid.Apply(parameters);
			}
		}
	}

	public UUIItem? GetNavigationFocusItem()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(0);
		UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			return val;
		}
		SmallItemGrid? rewardItemGrid = RewardItemGrid;
		object obj;
		if (rewardItemGrid == null)
		{
			obj = null;
		}
		else
		{
			UUIExtendToggle itemGridExtendToggle = rewardItemGrid.GetItemGridExtendToggle();
			obj = ((itemGridExtendToggle != null) ? ((ULGUIBehaviour)itemGridExtendToggle).RootUIComp.Get() : null);
		}
		UUIItem val2 = (UUIItem)obj;
		if (val2 != null && ((UnrealObject)val2).IsValid())
		{
			return val2;
		}
		UUIItem rootItem = GetRootItem();
		if (rootItem == null || !((UnrealObject)rootItem).IsValid())
		{
			return null;
		}
		return rootItem;
	}

	private void ClearRewardVisual()
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(8);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		UUISprite? sprite3 = GetSprite(4);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(false);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item4 = GetItem(9);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
	}

	private void ApplyRewardState(ETimePointRewardState state, int gridIndex)
	{
		bool uIActive = state == ETimePointRewardState.Lock;
		bool uIActive2 = state == ETimePointRewardState.UnlockAndUnClaimed;
		bool uIActive3 = state == ETimePointRewardState.UnlockAndClaimed;
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(uIActive);
		}
		UUIText text = GetText(1);
		if (text != null)
		{
			long num = Data?.RewardTime ?? 0;
			((UUIItem)text).SetUIActive(num > 0);
			if (num > 0)
			{
				string item2 = num.ToString().PadLeft(2, '0');
				LguiUtil.Instance.SetLocalTextNew(text, "Dreamchasers_SignDay", new _003C_003Ez__ReadOnlySingleElementList<object>(item2));
				LinkageRewardDayTextUtil.ApplyLinkageRewardDayTextStyle(text, state);
			}
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive2);
		}
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(uIActive2);
		}
		UUIItem? item4 = GetItem(9);
		if (item4 != null)
		{
			item4.SetUIActive(uIActive2);
		}
		UUIItem? item5 = GetItem(8);
		if (item5 != null)
		{
			item5.SetUIActive(uIActive3);
		}
		UUISprite? sprite3 = GetSprite(4);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(uIActive3);
		}
	}

	private void OnClickedButton()
	{
		TryHandleRewardClick();
	}

	private void OnClickedGrid()
	{
		TryHandleRewardClick();
	}

	private void TryHandleRewardClick()
	{
		TimePointRewardData? data = Data;
		if (data != null && data.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
		{
			OnClickToGet?.Invoke(Data.Id, GridIndex, arg3: false);
		}
		else if (TipItemConfigId > 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(TipItemConfigId);
		}
	}
}
