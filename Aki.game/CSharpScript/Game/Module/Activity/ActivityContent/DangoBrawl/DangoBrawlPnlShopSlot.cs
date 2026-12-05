using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlPnlShopSlot : UiPanelBase
{
	private enum EComponents
	{
		PnlEmpty,
		PnlNor,
		SprQuality,
		PnlItem,
		BtnLock,
		PnlCost,
		TxtCost,
		TemplateWeight,
		ItemFxLock,
		SprRecommend,
		TemplateIcon,
		ItemSelf,
		TxtPreCost,
		SprUnLock,
		SprLock
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public UUIItem pnlItem;

		public DangoBrawlPnlShopSlot _003C_003E4__this;

		internal void _003CCreateIconPanel_003Eb__0()
		{
			UUIItem val = pnlItem;
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}

		internal void _003CCreateIconPanel_003Eb__1()
		{
			UUIItem val = pnlItem;
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}

		internal bool _003CCreateIconPanel_003Eb__2()
		{
			return _003C_003E4__this.IsRefreshFxPlaying;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateIconPanel_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlShopSlot _003C_003E4__this;

		private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

		private DangoBrawlPnlShopSlotIcon _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlShopSlot dangoBrawlPnlShopSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass23_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003Cpanel_003E5__2 = new DangoBrawlPnlShopSlotIcon();
					dangoBrawlPnlShopSlot.IconPanel = _003Cpanel_003E5__2;
					UniTask val = _003Cpanel_003E5__2.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlPnlShopSlot.GetItem(10)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateIconPanel_003Ed__23>(ref val2, ref this);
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
				_003C_003E8__1.pnlItem = dangoBrawlPnlShopSlot.GetItem(3);
				_003Cpanel_003E5__2.OnDragBegin = () =>
				{
					UUIItem val3 = _003C_003E8__1.pnlItem;
					if (val3 != null)
					{
						val3.SetUIActive(false);
					}
				};
				_003Cpanel_003E5__2.OnDragEnd = () =>
				{
					UUIItem val3 = _003C_003E8__1.pnlItem;
					if (val3 != null)
					{
						val3.SetUIActive(true);
					}
				};
				_003Cpanel_003E5__2.IsRefreshFxPlaying = () => _003C_003E8__1._003C_003E4__this.IsRefreshFxPlaying;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cpanel_003E5__2 = null;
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
	private struct _003CCreateWeightPanel_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlShopSlot _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlShopSlot dangoBrawlPnlShopSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = (dangoBrawlPnlShopSlot.WeightPanel = new DangoBrawlViewCost()).CreateThenShowByActorAsync(((UActorComponent)dangoBrawlPnlShopSlot.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateWeightPanel_003Ed__25>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlShopSlot _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlShopSlot dangoBrawlPnlShopSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlPnlShopSlot.CreateIconPanel(),
						dangoBrawlPnlShopSlot.CreateWeightPanel()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				dangoBrawlPnlShopSlot.BineEvents();
				dangoBrawlPnlShopSlot.InitSequencePlayer();
				dangoBrawlPnlShopSlot.IconPanel?.ApplyLayerMode(isLayerMode: false);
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
	private struct _003COnToggleLockAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlShopSlot _003C_003E4__this;

		public bool isOn;

		private int? _003Cuid_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlShopSlot dangoBrawlPnlShopSlot = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				if (!DangoBrawlViewManager.TryBlockIfThreeChoose())
				{
					DangoBrawlShopSlotInfo slot = dangoBrawlPnlShopSlot.GetSlot();
					int? num2;
					if (slot == null)
					{
						num2 = null;
					}
					else
					{
						DangoBrawlBaseItemInfo item = slot.Item;
						num2 = ((item != null) ? new int?(item.Uid) : ((int?)null));
					}
					_003Cuid_003E5__2 = num2;
					if (_003Cuid_003E5__2.HasValue)
					{
						val = ActivityDangoBrawlController.Instance.RequestShopLock(_003Cuid_003E5__2.Value, isOn).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnToggleLockAsync_003Ed__38>(ref val, ref this);
							return;
						}
						goto IL_00dd;
					}
				}
				goto end_IL_000e;
				IL_00dd:
				if (val.GetResult())
				{
					DangoBrawlShopSlotInfo? slot2 = dangoBrawlPnlShopSlot.GetSlot();
					bool flag;
					if (slot2 == null)
					{
						flag = _003Cuid_003E5__2.HasValue;
					}
					else
					{
						DangoBrawlBaseItemInfo item2 = slot2.Item;
						flag = ((item2 != null) ? new int?(item2.Uid) : ((int?)null)) != _003Cuid_003E5__2;
					}
					if (!flag)
					{
						dangoBrawlPnlShopSlot.RefreshLock(isOn);
					}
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

	private ActivityDangoBrawlData ActData;

	private int SlotIndex = -1;

	private int SlotUid = -1;

	private bool IsLocked;

	private bool IsRefreshFxPlaying;

	private DangoBrawlPnlShopSlotIcon? IconPanel;

	private DangoBrawlViewCost? WeightPanel;

	private UiSequencePlayer? SequencePlayer;

	public int MySlotIndex => SlotIndex;

	public int GetConfigId()
	{
		DangoBrawlShopSlotInfo? slot = GetSlot();
		int? num;
		if (slot == null)
		{
			num = null;
		}
		else
		{
			DangoBrawlBaseItemInfo item = slot.Item;
			num = ((item != null) ? new int?(item.ConfigId) : ((int?)null));
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickLock));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		UnBindEvents();
		ClearSequencePlayer();
	}

	private void BineEvents()
	{
		EventSystem.Instance.Add(EEventName.OnDangoBrawlLayerModeChanged, (Delegate)new Action<bool>(OnDangoBrawlLayerModeChanged));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlCoinUpdated, (Action)OnDangoBrawlCoinUpdated);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlItemGiveCoinNotify, (Delegate)new Action<DangoBrawlItemGiveCoinNotify>(OnDangoBrawlItemGiveCoinNotify));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopRefreshed, (Action)OnDangoBrawlShopRefreshed);
	}

	private void UnBindEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlLayerModeChanged, (Delegate)new Action<bool>(OnDangoBrawlLayerModeChanged));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlCoinUpdated, (Action)OnDangoBrawlCoinUpdated);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlItemGiveCoinNotify, (Delegate)new Action<DangoBrawlItemGiveCoinNotify>(OnDangoBrawlItemGiveCoinNotify));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopRefreshed, (Action)OnDangoBrawlShopRefreshed);
	}

	public void BindShopSlot(int slotIndex, ActivityDangoBrawlData actData)
	{
		ActData = actData;
		SlotIndex = slotIndex;
		DangoBrawlShopSlotInfo? slot = GetSlot();
		int? num;
		if (slot == null)
		{
			num = null;
		}
		else
		{
			DangoBrawlBaseItemInfo item = slot.Item;
			num = ((item != null) ? new int?(item.Uid) : ((int?)null));
		}
		SlotUid = num ?? (-1);
		RefreshView();
	}

	private void InitSequencePlayer()
	{
		ClearSequencePlayer();
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			SequencePlayer = new UiSequencePlayer(rootItem);
			SequencePlayer.BindOnStartSequenceEvent(OnStartSequenceEvent);
			SequencePlayer.BindOnEndSequenceEvent(OnEndSequenceEvent);
		}
	}

	private void ClearSequencePlayer()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void SetSelected(bool selected)
	{
		IconPanel?.SetSelected(selected);
	}

	private void OnDangoBrawlLayerModeChanged(bool isLayerMode)
	{
		IconPanel?.ApplyLayerMode(isLayerMode);
	}

	private DangoBrawlShopSlotInfo? GetSlot()
	{
		RepeatedField<DangoBrawlShopSlotInfo> shopSlots = ActData.ShopSlots;
		if (SlotIndex < 0 || SlotIndex >= shopSlots.Count)
		{
			return null;
		}
		return shopSlots[SlotIndex];
	}

	[AsyncStateMachine(typeof(_003CCreateIconPanel_003Ed__23))]
	private UniTask CreateIconPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateIconPanel_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateIconPanel_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TryToggleLock()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlShopSlotInfo slot = GetSlot();
		if (((slot != null) ? slot.Item : null) != null)
		{
			UniTaskExtensions.Forget(OnToggleLockAsync(!slot.Locked));
		}
	}

	[AsyncStateMachine(typeof(_003CCreateWeightPanel_003Ed__25))]
	private UniTask CreateWeightPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateWeightPanel_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateWeightPanel_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshView()
	{
		DangoBrawlShopSlotInfo slot = GetSlot();
		DangoBrawlBaseItemInfo val = ((slot != null) ? slot.Item : null);
		bool flag = val != null && val.ConfigId > 0;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (!flag || slot == null)
		{
			IconPanel?.OnSell();
			return;
		}
		IconPanel?.BindData(val.ConfigId, SlotIndex, ActData);
		RefreshLock(slot.Locked);
		RefreshCost(slot.Price, val.ConfigId);
		RefreshQuality(val.ConfigId);
		RefreshRecommend(val.ConfigId);
		WeightPanel?.BindData(val.ConfigId);
	}

	private void RefreshCostView()
	{
		DangoBrawlShopSlotInfo slot = GetSlot();
		if (slot != null && slot.Item != null && slot.Item.ConfigId > 0)
		{
			RefreshCost(slot.Price, slot.Item.ConfigId);
		}
	}

	private void RefreshLock(bool locked)
	{
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(locked);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(locked);
		}
		UUIItem? item3 = GetItem(13);
		if (item3 != null)
		{
			item3.SetUIActive(!locked);
		}
		if (locked && !IsLocked)
		{
			SequencePlayer?.PlaySequencePurely("Lock");
		}
		IsLocked = locked;
	}

	private void RefreshCost(int price, int configId)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(price.ToString(), true);
		}
		DangoBrawlInstBaseNotify? instBase = ActData.InstBase;
		int num = ((instBase != null) ? instBase.Coin : 0);
		Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(configId);
		int num2;
		if (!itemConfigById.HasValue)
		{
			num2 = 0;
		}
		else
		{
			DangoBrawlItem valueOrDefault = itemConfigById.GetValueOrDefault();
			num2 = valueOrDefault.Price;
		}
		int num3 = num2;
		bool flag = num3 > 0 && price < num3;
		string text2;
		if (num < price)
		{
			text2 = "FF6767FF";
		}
		else
		{
			text2 = ((!flag) ? "FFFFFFFF" : "FFF77EFF");
		}
		UUIText? text3 = GetText(6);
		if (text3 != null)
		{
			((UUIItem)text3).SetColor(FColor.FromHex(text2));
		}
		UUIText? text4 = GetText(12);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(flag);
		}
		if (text4 != null)
		{
			text4.SetText(num3.ToString(), true);
		}
	}

	private void RefreshRecommend(int configId)
	{
		int roleId = ActData.GetRoleId();
		DangoBrawlInstBaseNotify? instBase = ActData.InstBase;
		bool uIActive = DangoBrawlRecommendUtil.IsItemRecommended(configId, roleId, (instBase != null) ? instBase.ChallengeId : 0, ActData.GetShopRound());
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshQuality(int configId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(configId);
		if (!itemConfigById.HasValue)
		{
			return;
		}
		DangoBrawlConfig instance = DangoBrawlConfig.Instance;
		DangoBrawlItem value = itemConfigById.Value;
		Nullable itemQualityConfigById = instance.GetItemQualityConfigById(value.Quality);
		object obj;
		if (!itemQualityConfigById.HasValue)
		{
			obj = null;
		}
		else
		{
			DangoBrawlItemQuality valueOrDefault = itemQualityConfigById.GetValueOrDefault();
			obj = valueOrDefault.ShopBackgroundColor;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			UUISprite? sprite = GetSprite(2);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(FColor.FromHex(text));
			}
		}
	}

	private void OnStartSequenceEvent(string sequenceStartEvent)
	{
	}

	private void OnEndSequenceEvent(string sequenceStartEvent)
	{
		if (sequenceStartEvent == "Refresh")
		{
			IsRefreshFxPlaying = false;
		}
	}

	private void OnClickLock()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlShopSlotInfo slot = GetSlot();
		if (((slot != null) ? slot.Item : null) != null)
		{
			UniTaskExtensions.Forget(OnToggleLockAsync(!slot.Locked));
		}
	}

	private void OnDangoBrawlCoinUpdated()
	{
		RefreshCostView();
	}

	private void OnDangoBrawlItemGiveCoinNotify(DangoBrawlItemGiveCoinNotify message)
	{
		RefreshCostView();
	}

	private void OnDangoBrawlShopRefreshed()
	{
		DangoBrawlShopSlotInfo? slot = GetSlot();
		if (slot == null || !slot.Locked)
		{
			DangoBrawlShopSlotInfo? slot2 = GetSlot();
			int? num;
			if (slot2 == null)
			{
				num = null;
			}
			else
			{
				DangoBrawlBaseItemInfo item = slot2.Item;
				num = ((item != null) ? new int?(item.Uid) : ((int?)null));
			}
			if ((num ?? (-1)) != SlotUid)
			{
				IsRefreshFxPlaying = true;
				SequencePlayer?.PlaySequencePurely("Refresh");
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnToggleLockAsync_003Ed__38))]
	private UniTask OnToggleLockAsync(bool isOn)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnToggleLockAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isOn = isOn;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnToggleLockAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
