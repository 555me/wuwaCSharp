using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ActivityCommonRootView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolRewardTipView : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAcquireItemForNextRewardTipAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SolarSchoolRewardTipItemBase> _003C_003Et__builder;

		public SolarSchoolRewardTipColumnState column;

		public SolarSchoolRewardTipView _003C_003E4__this;

		private SolarSchoolRewardTipItemTypeState _003CtypeState_003E5__2;

		private Awaiter<SolarSchoolRewardTipItemBase> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRewardTipView solarSchoolRewardTipView = _003C_003E4__this;
			SolarSchoolRewardTipItemBase result;
			try
			{
				Awaiter<SolarSchoolRewardTipItemBase> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				}
				SolarSchoolRewardTipData solarSchoolRewardTipData = default;
				SolarSchoolRewardTipItemBase solarSchoolRewardTipItemBase;
				if (column.RewardTipQueue.TryGetFront(ref solarSchoolRewardTipData) && !(solarSchoolRewardTipData == null))
				{
					_003CtypeState_003E5__2 = solarSchoolRewardTipView.GetItemTypeState(solarSchoolRewardTipData.Type);
					List<SolarSchoolRewardTipItemBase> itemPool = _003CtypeState_003E5__2.ItemPool;
					if (itemPool.Count > 0)
					{
						solarSchoolRewardTipItemBase = itemPool[0];
						itemPool.RemoveAt(0);
						goto IL_00dc;
					}
					val = solarSchoolRewardTipView.CreateItemAsync(_003CtypeState_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SolarSchoolRewardTipItemBase>, _003CAcquireItemForNextRewardTipAsync_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_00d3;
				}
				result = null;
				goto end_IL_000e;
				IL_00dc:
				solarSchoolRewardTipView.RewardTipItems.Add(new SolarSchoolRewardTipItemInstance(solarSchoolRewardTipItemBase, _003CtypeState_003E5__2));
				result = solarSchoolRewardTipItemBase;
				goto end_IL_000e;
				IL_00d3:
				solarSchoolRewardTipItemBase = val.GetResult();
				goto IL_00dc;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtypeState_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtypeState_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CCreateItemAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SolarSchoolRewardTipItemBase> _003C_003Et__builder;

		public SolarSchoolRewardTipItemTypeState typeState;

		public SolarSchoolRewardTipView _003C_003E4__this;

		private SolarSchoolRewardTipItemBase _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRewardTipView solarSchoolRewardTipView = _003C_003E4__this;
			SolarSchoolRewardTipItemBase result;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					SolarSchoolRewardTipColumnState columnState = typeState.ColumnState;
					UUIItem val = LguiUtil.Instance.CopyItem(typeState.Template, (USceneComponent?)(object)columnState.ParentUiItem);
					val.SetUIActive(false);
					if (columnState.ChildHeight == 0f)
					{
						columnState.ChildHeight = val.GetHeight();
					}
					_003Citem_003E5__2 = typeState.CreateItem();
					_003Citem_003E5__2.SetShiftData(columnState.DequeueRewardTip);
					UniTask val2 = _003Citem_003E5__2.CreateByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItemAsync_003Ed__41>(ref val3, ref this);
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
				solarSchoolRewardTipView.OwnedItems.Add(_003Citem_003E5__2);
				result = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CLoadNextRewardTipAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRewardTipView _003C_003E4__this;

		public SolarSchoolRewardTipColumnState column;

		private SolarSchoolRewardTipItemBase _003Citem_003E5__2;

		private Awaiter<SolarSchoolRewardTipItemBase?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRewardTipView solarSchoolRewardTipView = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					_003Citem_003E5__2 = null;
				}
				try
				{
					Awaiter val;
					Awaiter<SolarSchoolRewardTipItemBase> val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_012a;
						}
						val2 = solarSchoolRewardTipView.AcquireItemForNextRewardTipAsync(column).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SolarSchoolRewardTipItemBase>, _003CLoadNextRewardTipAsync_003Ed__39>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					SolarSchoolRewardTipItemBase result = val2.GetResult();
					_003Citem_003E5__2 = result;
					if (!solarSchoolRewardTipView.IsDestroyOrDestroying)
					{
						if (_003Citem_003E5__2 != null)
						{
							column.PendingRewardTipItem = _003Citem_003E5__2;
							UniTask val3 = _003Citem_003E5__2.AsyncLoadUiResource();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadNextRewardTipAsync_003Ed__39>(ref val, ref this);
								return;
							}
							goto IL_012a;
						}
						column.ResetPendingRewardTip();
					}
					goto end_IL_001a;
					IL_012a:
					val.GetResult();
					if (!solarSchoolRewardTipView.IsDestroyOrDestroying && column.PendingRewardTipItem == _003Citem_003E5__2)
					{
						_003Citem_003E5__2.InitData();
						_003Citem_003E5__2.SetActive(visibility: false);
						column.NextRewardTipLoadState = EItemLoadState.Loaded;
					}
					end_IL_001a:;
				}
				catch (Exception item)
				{
					Log.Instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchoolRewardTipView] 加载奖励提示项失败", new ReadOnlySpan<(string, object)>(("Exception", (object)item)));
					solarSchoolRewardTipView.CancelPendingRewardTip(column, _003Citem_003E5__2);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003CPrewarmItemAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolRewardTipView _003C_003E4__this;

		public ESolarSchoolRewardTipType type;

		private SolarSchoolRewardTipItemTypeState _003CtypeState_003E5__2;

		private Awaiter<SolarSchoolRewardTipItemBase> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolRewardTipView solarSchoolRewardTipView = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<SolarSchoolRewardTipItemBase> val;
					if (num != 0)
					{
						_003CtypeState_003E5__2 = solarSchoolRewardTipView.GetItemTypeState(type);
						val = solarSchoolRewardTipView.CreateItemAsync(_003CtypeState_003E5__2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SolarSchoolRewardTipItemBase>, _003CPrewarmItemAsync_003Ed__42>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					SolarSchoolRewardTipItemBase result = val.GetResult();
					if (solarSchoolRewardTipView.IsDestroyOrDestroying || !solarSchoolRewardTipView.AreColumnsInitialized)
					{
						solarSchoolRewardTipView.OwnedItems.Remove(result);
						result.Destroy();
					}
					else
					{
						_003CtypeState_003E5__2.ItemPool.Add(result);
						_003CtypeState_003E5__2 = null;
					}
				}
				catch (Exception item)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("type", type);
					buffer[1] = ("Exception", item);
					instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchoolRewardTipView] 预创建奖励提示项失败", (ReadOnlySpan<(string, object)>)buffer);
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

	private float BatchIdleElapsedTime;

	private bool AreColumnsActive;

	private bool AreColumnsInitialized;

	private bool? LastCanShowNewRewardTip;

	private readonly Queue<SolarSchoolRewardTipData> AttrRewardTipQueue = new Queue<SolarSchoolRewardTipData>(4);

	private readonly Queue<SolarSchoolRewardTipData> ItemRewardTipQueue = new Queue<SolarSchoolRewardTipData>(4);

	private readonly Dictionary<ESolarSchoolRewardTipType, SolarSchoolRewardTipItemTypeState> ItemTypeStates = new Dictionary<ESolarSchoolRewardTipType, SolarSchoolRewardTipItemTypeState>();

	private readonly List<SolarSchoolRewardTipItemInstance> RewardTipItems = new List<SolarSchoolRewardTipItemInstance>();

	private readonly List<SolarSchoolRewardTipItemBase> OwnedItems = new List<SolarSchoolRewardTipItemBase>();

	private SolarSchoolRewardTipColumnState AttrColumnState;

	private SolarSchoolRewardTipColumnState ItemColumnState;

	public bool SuppressShow { get; set; }

	public SolarSchoolRewardTipView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolRewardTipColumnState solarSchoolRewardTipColumnState = new SolarSchoolRewardTipColumnState(GetVerticalLayout(0), AttrRewardTipQueue);
		SolarSchoolRewardTipColumnState solarSchoolRewardTipColumnState2 = new SolarSchoolRewardTipColumnState(GetVerticalLayout(2), ItemRewardTipQueue);
		UUIItem item = GetItem(1);
		UUIItem item2 = GetItem(3);
		UUIItem item3 = GetItem(4);
		item.SetUIActive(false);
		item2.SetUIActive(false);
		item3.SetUIActive(false);
		AttrColumnState = solarSchoolRewardTipColumnState;
		ItemColumnState = solarSchoolRewardTipColumnState2;
		ItemTypeStates.Add(ESolarSchoolRewardTipType.Attr, new SolarSchoolRewardTipItemTypeState(solarSchoolRewardTipColumnState, item, () => new SolarSchoolRewardTipAttrItem()));
		ItemTypeStates.Add(ESolarSchoolRewardTipType.Item, new SolarSchoolRewardTipItemTypeState(solarSchoolRewardTipColumnState2, item2, () => new SolarSchoolRewardTipPropItem()));
		ItemTypeStates.Add(ESolarSchoolRewardTipType.Favor, new SolarSchoolRewardTipItemTypeState(solarSchoolRewardTipColumnState2, item3, () => new SolarSchoolRewardTipFavorItem()));
		ItemTypeStates.Add(ESolarSchoolRewardTipType.QuestDone, new SolarSchoolRewardTipItemTypeState(solarSchoolRewardTipColumnState2, item2, () => new SolarSchoolRewardTipQuestDoneItem()));
		ItemTypeStates.Add(ESolarSchoolRewardTipType.QuestRewardDone, new SolarSchoolRewardTipItemTypeState(solarSchoolRewardTipColumnState2, item2, () => new SolarSchoolRewardTipQuestRewardDoneItem()));
		AreColumnsActive = IsAnyColumnActive();
		AreColumnsInitialized = true;
		UniTaskExtensions.Forget(PrewarmItemAsync(ESolarSchoolRewardTipType.Favor));
	}

	protected override void OnBeforeDestroy()
	{
		SuppressShow = false;
		LastCanShowNewRewardTip = null;
		AttrRewardTipQueue.Clear();
		ItemRewardTipQueue.Clear();
		if (!AreColumnsInitialized)
		{
			return;
		}
		AreColumnsInitialized = false;
		((ULGUIBehaviour)AttrColumnState.Layout).SetEnable(true);
		((ULGUIBehaviour)ItemColumnState.Layout).SetEnable(true);
		foreach (SolarSchoolRewardTipItemBase ownedItem in OwnedItems)
		{
			ownedItem.Destroy();
		}
		OwnedItems.Clear();
		RewardTipItems.Clear();
		ItemTypeStates.Clear();
		AttrColumnState.ResetPendingRewardTip();
		ItemColumnState.ResetPendingRewardTip();
	}

	protected override void OnTick(float delta)
	{
		UpdateColumnActiveState();
		if (!AreColumnsActive)
		{
			return;
		}
		bool flag = HasVisibleRewardTips();
		bool flag2 = HasQueuedOrPendingRewardTips();
		if (!flag && !flag2)
		{
			return;
		}
		bool flag3 = CanShowNewRewardTip();
		bool flag4 = flag3 & flag2;
		if (flag || flag4)
		{
			float num = Math.Min(delta, 20f);
			BatchIdleElapsedTime = (flag4 ? 0f : (BatchIdleElapsedTime + num));
			TickRewardTipItems(num);
			UpdateOldestRewardTip(num, flag3);
			UpdateColumnSlideOffset(AttrColumnState, num);
			UpdateColumnSlideOffset(ItemColumnState, num);
			bool flag5 = RecycleFinishedRewardTips();
			UpdateColumnHeight(AttrColumnState);
			UpdateColumnHeight(ItemColumnState);
			if (flag5)
			{
				UpdateRewardTipItemPositions();
			}
			if (flag3)
			{
				TickColumnRewardTip(AttrColumnState, num);
				TickColumnRewardTip(ItemColumnState, num);
			}
		}
	}

	private void TickColumnRewardTip(SolarSchoolRewardTipColumnState column, float delta)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (CountVisibleRewardTips() < 5)
		{
			if (column.NextRewardTipLoadState == EItemLoadState.Loading && column.NextRewardTipElapsedTime > 2000f)
			{
				CancelPendingRewardTip(column, column.PendingRewardTipItem);
			}
			if (column.NextRewardTipLoadState == EItemLoadState.Loaded && (column.NextRewardTipElapsedTime >= 100f || column.RewardTipQueue.Empty))
			{
				PlayPendingRewardTip(column);
			}
			if (column.NextRewardTipLoadState == EItemLoadState.None && !column.RewardTipQueue.Empty)
			{
				column.NextRewardTipLoadState = EItemLoadState.Loading;
				UniTaskExtensions.Forget(LoadNextRewardTipAsync(column));
			}
			column.NextRewardTipElapsedTime += delta;
		}
	}

	private void UpdateColumnActiveState()
	{
		bool flag = IsAnyColumnActive();
		if (flag == AreColumnsActive)
		{
			return;
		}
		AreColumnsActive = flag;
		Log.Instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchoolRewardTipView] 奖励提示列显隐变化", new ReadOnlySpan<(string, object)>(("active", (object)flag)));
		foreach (SolarSchoolRewardTipItemInstance rewardTipItem in RewardTipItems)
		{
			rewardTipItem.Item.ActiveStatusChange(flag);
		}
	}

	private bool IsAnyColumnActive()
	{
		if (!AttrColumnState.ParentUiItem.IsUIActiveInHierarchy())
		{
			return ItemColumnState.ParentUiItem.IsUIActiveInHierarchy();
		}
		return true;
	}

	private bool CanShowNewRewardTip()
	{
		UiViewBase topView = GetTopView();
		bool flag = IsRewardTipAllowed(topView);
		if (flag != LastCanShowNewRewardTip)
		{
			LastCanShowNewRewardTip = flag;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("canShow", flag);
			buffer[1] = ("topView", topView?.ViewInfo.Name);
			buffer[2] = ("childView", (topView as SolarSchoolRootView)?.CurrentChildViewName);
			buffer[3] = ("suppressShow", SuppressShow);
			buffer[4] = ("isInGamePlay", SolarSchoolGamePlayModel.Instance.IsInGamePlay);
			instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchoolRewardTipView] 奖励提示放行状态变化", (ReadOnlySpan<(string, object)>)buffer);
		}
		return flag;
	}

	private bool IsRewardTipAllowed(UiViewBase? topView)
	{
		if (SuppressShow || !SolarSchoolGamePlayModel.Instance.IsInGamePlay || topView == null)
		{
			return false;
		}
		if (!SolarSchoolGamePlayModel.Instance.IsViewAllowRewardTip(topView.ViewInfo.Name.ToString(), isChildView: false))
		{
			return false;
		}
		if (!(topView is SolarSchoolRootView { CurrentChildViewName: var currentChildViewName }))
		{
			return true;
		}
		if (currentChildViewName.HasValue)
		{
			return SolarSchoolGamePlayModel.Instance.IsViewAllowRewardTip(currentChildViewName.Value.ToEnumString(), isChildView: true);
		}
		return false;
	}

	private UiViewBase? GetTopView()
	{
		return UiModel.Instance.GetTopView(ELayerType.Pop) ?? UiModel.Instance.GetTopView(ELayerType.Plot) ?? UiModel.Instance.GetTopView(ELayerType.Normal);
	}

	private bool HasQueuedOrPendingRewardTips()
	{
		if (AttrRewardTipQueue.Empty && ItemRewardTipQueue.Empty && AttrColumnState.NextRewardTipLoadState == EItemLoadState.None)
		{
			return ItemColumnState.NextRewardTipLoadState != EItemLoadState.None;
		}
		return true;
	}

	internal bool HasVisibleRewardTips()
	{
		return CountVisibleRewardTips() > 0;
	}

	private int CountVisibleRewardTips(SolarSchoolRewardTipColumnState? column = null)
	{
		int num = 0;
		foreach (SolarSchoolRewardTipItemInstance rewardTipItem in RewardTipItems)
		{
			if ((column == null || rewardTipItem.TypeState.ColumnState == column) && IsRewardTipVisible(rewardTipItem.Item))
			{
				num++;
			}
		}
		return num;
	}

	private static bool IsRewardTipVisible(SolarSchoolRewardTipItemBase item)
	{
		if (item.Status != EStatus.None)
		{
			return item.Status != EStatus.Destroy;
		}
		return false;
	}

	private void TickRewardTipItems(float delta)
	{
		UpdateRewardTipItemPositions();
		foreach (SolarSchoolRewardTipItemInstance rewardTipItem in RewardTipItems)
		{
			rewardTipItem.Item.Tick(delta);
		}
	}

	private void UpdateRewardTipItemPositions()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (SolarSchoolRewardTipItemInstance rewardTipItem in RewardTipItems)
		{
			SolarSchoolRewardTipColumnState columnState = rewardTipItem.TypeState.ColumnState;
			int num3 = ((columnState == AttrColumnState) ? num++ : num2++);
			float anchorOffsetY = 0f - columnState.SliderHeight - columnState.Layout.Padding.Top - columnState.ChildHeight * 0.5f - (float)num3 * (columnState.ChildHeight + columnState.Layout.Spacing);
			rewardTipItem.Item.GetRootItem().SetAnchorOffsetY(anchorOffsetY);
		}
	}

	private void UpdateOldestRewardTip(float delta, bool canShowNewRewardTip)
	{
		SolarSchoolRewardTipItemBase solarSchoolRewardTipItemBase = RewardTipItems.Find((SolarSchoolRewardTipItemInstance instance) => IsRewardTipVisible(instance.Item))?.Item;
		if (solarSchoolRewardTipItemBase == null)
		{
			return;
		}
		if (solarSchoolRewardTipItemBase.Status == EStatus.Finish)
		{
			solarSchoolRewardTipItemBase.Status = EStatus.Destroy;
		}
		else if (solarSchoolRewardTipItemBase.Status == EStatus.Halfway)
		{
			solarSchoolRewardTipItemBase.AddShowTime += delta;
			if (ShouldDismissOldestItem(canShowNewRewardTip))
			{
				solarSchoolRewardTipItemBase.Status = EStatus.Over;
				solarSchoolRewardTipItemBase.PlayEnd();
			}
		}
	}

	private bool ShouldDismissOldestItem(bool canShowNewRewardTip)
	{
		if (!canShowNewRewardTip || !HasQueuedOrPendingRewardTips())
		{
			return BatchIdleElapsedTime >= 1000f;
		}
		return CountVisibleRewardTips() >= 5;
	}

	private void UpdateColumnSlideOffset(SolarSchoolRewardTipColumnState column, float delta)
	{
		if (!(column.SliderHeight <= 0f) && !(column.ChildHeight <= 0f))
		{
			float num = ((column == AttrColumnState) ? (column.ChildHeight + column.Layout.Spacing) : column.ChildHeight);
			column.SliderHeight -= num / 100f * delta;
			if (column.SliderHeight < 0f)
			{
				column.SliderHeight = 0f;
			}
		}
	}

	private bool RecycleFinishedRewardTips()
	{
		bool result = false;
		int num = 0;
		while (num < RewardTipItems.Count)
		{
			SolarSchoolRewardTipItemInstance solarSchoolRewardTipItemInstance = RewardTipItems[num];
			if (solarSchoolRewardTipItemInstance.Item.Status != EStatus.Destroy)
			{
				num++;
				continue;
			}
			RewardTipItems.RemoveAt(num);
			ReturnItemToPool(solarSchoolRewardTipItemInstance);
			SolarSchoolRewardTipColumnState column = solarSchoolRewardTipItemInstance.TypeState.ColumnState;
			if (column == AttrColumnState)
			{
				result = true;
				if (!RewardTipItems.Exists((SolarSchoolRewardTipItemInstance remaining) => remaining.TypeState.ColumnState == column && IsRewardTipVisible(remaining.Item)))
				{
					column.SliderHeight = 0f;
				}
			}
			else if (RewardTipItems.Exists((SolarSchoolRewardTipItemInstance remaining) => remaining.TypeState.ColumnState == column))
			{
				column.SliderHeight += column.ChildHeight + column.Layout.Spacing;
			}
			else
			{
				column.SliderHeight = 0f;
			}
		}
		return result;
	}

	private void UpdateColumnHeight(SolarSchoolRewardTipColumnState column)
	{
		UpdateColumnHeight(column, CountVisibleRewardTips(column));
	}

	private void UpdateColumnHeight(SolarSchoolRewardTipColumnState column, int count)
	{
		float num = (float)count * column.ChildHeight;
		if (column == AttrColumnState && count > 1)
		{
			num += (float)(count - 1) * column.Layout.Spacing;
		}
		column.ParentUiItem.SetHeight(num);
	}

	private void PlayPendingRewardTip(SolarSchoolRewardTipColumnState column)
	{
		SolarSchoolRewardTipItemBase pendingItem = column.PendingRewardTipItem;
		if (pendingItem == null)
		{
			return;
		}
		SolarSchoolRewardTipItemInstance solarSchoolRewardTipItemInstance = RewardTipItems.Find((SolarSchoolRewardTipItemInstance instance) => instance.Item == pendingItem);
		if (solarSchoolRewardTipItemInstance != null)
		{
			RewardTipItems.Remove(solarSchoolRewardTipItemInstance);
			RewardTipItems.Add(solarSchoolRewardTipItemInstance);
		}
		int num = 0;
		if (column == AttrColumnState)
		{
			num = CountVisibleRewardTips(AttrColumnState);
			if (num > 0)
			{
				AttrColumnState.SliderHeight += AttrColumnState.ChildHeight + AttrColumnState.Layout.Spacing;
			}
		}
		pendingItem.SetActive(visibility: true);
		if (column == AttrColumnState)
		{
			UpdateColumnHeight(AttrColumnState, num + 1);
			UpdateRewardTipItemPositions();
		}
		pendingItem.Play();
		column.ResetPendingRewardTip();
	}

	[AsyncStateMachine(typeof(_003CLoadNextRewardTipAsync_003Ed__39))]
	private UniTask LoadNextRewardTipAsync(SolarSchoolRewardTipColumnState column)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNextRewardTipAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.column = column;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNextRewardTipAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAcquireItemForNextRewardTipAsync_003Ed__40))]
	private UniTask<SolarSchoolRewardTipItemBase?> AcquireItemForNextRewardTipAsync(SolarSchoolRewardTipColumnState column)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAcquireItemForNextRewardTipAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SolarSchoolRewardTipItemBase>.Create();
		obj._003C_003E4__this = this;
		obj.column = column;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAcquireItemForNextRewardTipAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateItemAsync_003Ed__41))]
	private UniTask<SolarSchoolRewardTipItemBase> CreateItemAsync(SolarSchoolRewardTipItemTypeState typeState)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SolarSchoolRewardTipItemBase>.Create();
		obj._003C_003E4__this = this;
		obj.typeState = typeState;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrewarmItemAsync_003Ed__42))]
	private UniTask PrewarmItemAsync(ESolarSchoolRewardTipType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrewarmItemAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrewarmItemAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelPendingRewardTip(SolarSchoolRewardTipColumnState column, SolarSchoolRewardTipItemBase? item)
	{
		int num = ((item == null) ? (-1) : RewardTipItems.FindIndex((SolarSchoolRewardTipItemInstance instance) => instance.Item == item));
		if (num >= 0)
		{
			SolarSchoolRewardTipItemInstance itemInstance = RewardTipItems[num];
			RewardTipItems.RemoveAt(num);
			ReturnItemToPool(itemInstance);
		}
		column.ResetPendingRewardTip();
	}

	private static void ReturnItemToPool(SolarSchoolRewardTipItemInstance itemInstance)
	{
		itemInstance.Item.Status = EStatus.None;
		itemInstance.Item.SetActive(visibility: false);
		itemInstance.TypeState.ItemPool.Add(itemInstance.Item);
	}

	private SolarSchoolRewardTipItemTypeState GetItemTypeState(ESolarSchoolRewardTipType type)
	{
		if (!ItemTypeStates.TryGetValue(type, out SolarSchoolRewardTipItemTypeState value))
		{
			return ItemTypeStates[ESolarSchoolRewardTipType.Attr];
		}
		return value;
	}

	internal bool HasUnfinishedRewardTips()
	{
		if (AttrRewardTipQueue.Empty && ItemRewardTipQueue.Empty)
		{
			return RewardTipItems.Count > 0;
		}
		return true;
	}

	internal void EnqueueRewardTip(ESolarSchoolRewardTipType type, int targetId, int delta)
	{
		if (targetId > 0 && delta != 0)
		{
			GetRewardTipQueue(type).Push(new SolarSchoolRewardTipData(type, targetId, delta));
		}
	}

	internal void EnqueueQuestDoneTip(int questId)
	{
		if (questId > 0)
		{
			GetRewardTipQueue(ESolarSchoolRewardTipType.QuestDone).Push(new SolarSchoolRewardTipData(ESolarSchoolRewardTipType.QuestDone, questId, 0));
		}
	}

	private Queue<SolarSchoolRewardTipData> GetRewardTipQueue(ESolarSchoolRewardTipType type)
	{
		if (type != ESolarSchoolRewardTipType.Attr)
		{
			return ItemRewardTipQueue;
		}
		return AttrRewardTipQueue;
	}
}
