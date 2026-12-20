using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardInteractPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Layout = 0;

		public const int GridItem = 1;

		public const int AttachItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAllInteractItemBlock_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardInteractPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardInteractPanel dockyardInteractPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = dockyardInteractPanel.GetItem(1);
					FishingDelivery fishingDelivery = FishingConfig.Instance.GetFishingDelivery(dockyardInteractPanel.PanelModel.ConfigId);
					List<UniTask> list = new List<UniTask>();
					Dictionary<int, IntArray>.Enumerator enumerator = fishingDelivery.NeedItems().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, IntArray> current = enumerator.Current;
							list.Add(dockyardInteractPanel.InitInteractItemBlock(current.Key, current.Value, item.Width));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAllInteractItemBlock_003Ed__13>(ref val2, ref this);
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
				dockyardInteractPanel.SetAllInteractItemBlockIncId();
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
	private struct _003CInitInteractItemBlock_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IntArray dataList;

		public int itemId;

		public float gridWidth;

		public DockyardInteractPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardInteractPanel dockyardInteractPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PanelPos startPos = new PanelPos
					{
						ColIndex = dataList.ArrayInt(0),
						RowIndex = dataList.ArrayInt(1)
					};
					int rotateType = dataList.ArrayInt(2);
					DockyardInteractItemBlock dockyardInteractItemBlock = new DockyardInteractItemBlock(itemId, startPos, rotateType, gridWidth)
					{
						OpenParam = dockyardInteractPanel.PanelModel
					};
					dockyardInteractPanel.InteractItemBlockSet.Add(dockyardInteractItemBlock);
					UniTask val = dockyardInteractItemBlock.CreateThenShowByResourceIdAsync("UiItem_InteractionSeaGridIcon", dockyardInteractPanel.GetItem(2));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitInteractItemBlock_003Ed__12>(ref val2, ref this);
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
	private struct _003CInitLayout_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardInteractPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardInteractPanel dockyardInteractPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = dockyardInteractPanel.GetItem(1);
					UUILayoutBase? layoutBase = dockyardInteractPanel.GetLayoutBase(0);
					Func<DockyardInteractGrid> gridProxyCreateFunction = dockyardInteractPanel.InitItem;
					AActor owner = ((UActorComponent)item).GetOwner();
					dockyardInteractPanel.Layout = new GenericLayout<DockyardInteractGrid, IPanelPos>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UniTask val = dockyardInteractPanel.Layout.RefreshByDataAsync(dockyardInteractPanel.PanelModel.PosDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLayout_003Ed__11>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardInteractPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardInteractPanel dockyardInteractPanel = _003C_003E4__this;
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
						goto IL_00d0;
					}
					dockyardInteractPanel.InitOther();
					val2 = dockyardInteractPanel.InitAllInteractItemBlock();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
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
				val2 = dockyardInteractPanel.InitLayout();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_00d0;
				IL_00d0:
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

	private readonly HashSet<DockyardInteractGrid> InteractGridSet = new HashSet<DockyardInteractGrid>();

	private readonly HashSet<DockyardInteractItemBlock> InteractItemBlockSet = new HashSet<DockyardInteractItemBlock>();

	protected GenericLayout<DockyardInteractGrid, IPanelPos> Layout;

	public UUIItem AttachItem;

	private readonly IPanelPosRange LastLeftTopPos = new PanelPosRange
	{
		RowStartIndex = -1,
		RowEndIndex = -1,
		ColStartIndex = -1,
		ColEndIndex = -1
	};

	private readonly IPanelPosRange AppropriatePos = new PanelPosRange
	{
		RowStartIndex = -1,
		RowEndIndex = -1,
		ColStartIndex = -1,
		ColEndIndex = -1
	};

	protected DockyardInteractPanelModel PanelModel;

	public DockyardInteractPanel(DockyardInteractPanelModel panelModel)
	{
		PanelModel = panelModel;
		PanelModel.InitPanel(this);
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILayoutBase));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void InitOther()
	{
		AttachItem = GetItem(2);
	}

	[AsyncStateMachine(typeof(_003CInitLayout_003Ed__11))]
	private UniTask InitLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLayout_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLayout_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitInteractItemBlock_003Ed__12))]
	private UniTask InitInteractItemBlock(int itemId, IntArray dataList, float gridWidth)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CInitInteractItemBlock_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj.dataList = dataList;
		obj.gridWidth = gridWidth;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitInteractItemBlock_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitAllInteractItemBlock_003Ed__13))]
	private UniTask InitAllInteractItemBlock()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAllInteractItemBlock_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAllInteractItemBlock_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetAllInteractItemBlockIncId()
	{
		Dictionary<int, DockyardItemBlockOriginalData> dataMapByInteract = FishingModel.Instance.GetDataMapByInteract(PanelModel.ConfigId);
		if (dataMapByInteract == null)
		{
			return;
		}
		foreach (DockyardItemBlockOriginalData value in dataMapByInteract.Values)
		{
			GetInteractItemBlock(value.ItemId, value.PosY, value.PosX)?.SetItemData(value);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DockyardInteractGrid InitItem()
	{
		return new DockyardInteractGrid(PanelModel);
	}

	private DockyardInteractGrid GetItemGridInLayout(int rowIndex, int colIndex)
	{
		IPanelPos interactPosByPos = PanelModel.GetInteractPosByPos(rowIndex, colIndex);
		if (interactPosByPos == null)
		{
			return null;
		}
		return Layout.GetLayoutItemByKey(interactPosByPos);
	}

	private DockyardInteractItemBlock GetInteractItemBlock(int itemId, int rowIndex, int colIndex)
	{
		foreach (DockyardInteractItemBlock item in InteractItemBlockSet)
		{
			if (item.ItemId == itemId && item.StartPos.ColIndex == colIndex && item.StartPos.RowIndex == rowIndex)
			{
				return item;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ItemId", itemId);
		buffer[1] = ("RowIndex", rowIndex);
		buffer[2] = ("ColIndex", colIndex);
		instance.Error((ELogModule)256, (ELogAuthor)10, "查找不到对应的InteractItemBlock", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	private void ResetBackpackGridShowType(IPanelPosRange rangePos)
	{
		int num = ((rangePos.RowStartIndex >= 0) ? rangePos.RowStartIndex : 0);
		int num2 = ((rangePos.RowEndIndex < 3 && rangePos.RowEndIndex >= 0) ? rangePos.RowEndIndex : 2);
		int num3 = ((rangePos.ColStartIndex >= 0) ? rangePos.ColStartIndex : 0);
		int num4 = ((rangePos.ColEndIndex < 6 && rangePos.ColEndIndex >= 0) ? rangePos.ColEndIndex : 5);
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				GetItemGridInLayout(i, j)?.ResetPreviewBg();
			}
		}
	}

	private void ChangeBackpackGridShowType(DockyardItemBlock itemBlock, IPanelPosRange rangePos)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Invalid comparison between I4 and Unknown
		InteractGridSet.Clear();
		int num = Math.Max(rangePos.RowStartIndex, 0);
		int num2 = Math.Min(rangePos.RowEndIndex, 2);
		int num3 = Math.Max(rangePos.ColStartIndex, 0);
		int num4 = Math.Min(rangePos.ColEndIndex, 5);
		int itemId = itemBlock.GetItemId();
		bool flag = itemBlock.IsPartOutOfRange(rangePos, 3, 6);
		bool flag2 = itemBlock.IsOutOfRange(rangePos, 3, 6);
		PanelModel.IsAllMatch = !flag && !flag2;
		PanelModel.IsOverlapAnother = !flag && !flag2;
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				if (!itemBlock.IsValidGridPos(i, j))
				{
					continue;
				}
				DockyardInteractGrid itemGridInLayout = GetItemGridInLayout(i, j);
				if (itemGridInLayout != null)
				{
					InteractGridSet.Add(itemGridInLayout);
					if (itemGridInLayout.GetTargetItemId() != itemId)
					{
						PanelModel.IsAllMatch = false;
					}
					if (!itemGridInLayout.IsFinishInteract)
					{
						PanelModel.IsOverlapAnother = false;
					}
				}
			}
		}
		if (PanelModel.IsAllMatch)
		{
			DockyardInteractItemBlock interactItemBlock = GetInteractItemBlock(itemId, rangePos.RowStartIndex, rangePos.ColStartIndex);
			if (interactItemBlock != null)
			{
				PanelModel.IsAllMatch = interactItemBlock.RotateType == (int)itemBlock.GetData().Rotate;
				PanelModel.MatchPos.RowIndex = rangePos.RowStartIndex + interactItemBlock.ValidStartPos.RowIndex;
				PanelModel.MatchPos.ColIndex = rangePos.ColStartIndex + interactItemBlock.ValidStartPos.ColIndex;
			}
		}
		PanelModel.IsOverlapAnother &= PanelModel.IsAllMatch;
		foreach (DockyardInteractGrid item in InteractGridSet)
		{
			item.RefreshBgSprite(PanelModel.IsAllMatch);
		}
	}

	private void TryHandleRotateFail()
	{
		if (PanelModel.IsOutOfRange)
		{
			PanelModel.InSelectItemBlock.ResetToAppropriatePos(3, 6, AttachItem);
			RefreshAllBackpackGridState();
		}
	}

	private void RefreshBackpackGridState(DockyardItemBlock itemBlock)
	{
		IPanelPosRange leftTopPosRangeByPanel = itemBlock.GetLeftTopPosRangeByPanel(AttachItem);
		ChangeBackpackGridShowType(itemBlock, leftTopPosRangeByPanel);
	}

	public void InitAppropriatePos(DockyardItemBlockOriginalData itemData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		List<List<int>> list = DockyardPanelUtil.RotateOriginalPosData(itemData.PosDoublyList, itemData.Rotate);
		AppropriatePos.RowStartIndex = itemData.PosY;
		AppropriatePos.RowEndIndex = itemData.PosY + list.Count - 1;
		AppropriatePos.ColStartIndex = itemData.PosX;
		AppropriatePos.ColEndIndex = itemData.PosX + list[0].Count - 1;
	}

	public void RefreshAllBackpackGridState(bool checkRangeChange = true)
	{
		IPanelPosRange leftTopPosRangeByPanel = PanelModel.InSelectItemBlock.GetLeftTopPosRangeByPanel(AttachItem);
		if (!PanelModel.InSelectItemBlock.IsRangeChange(LastLeftTopPos, leftTopPosRangeByPanel) & checkRangeChange)
		{
			DockyardPanelUtil.DeepCopyItemRangePos(LastLeftTopPos, leftTopPosRangeByPanel);
			return;
		}
		bool flag = PanelModel.InSelectItemBlock.IsOutOfRange(leftTopPosRangeByPanel, 3, 6);
		if (PanelModel.IsOutOfRange & flag)
		{
			DockyardPanelUtil.DeepCopyItemRangePos(LastLeftTopPos, leftTopPosRangeByPanel);
			return;
		}
		PanelModel.IsOutOfRange = flag;
		ResetBackpackGridShowType(LastLeftTopPos);
		ChangeBackpackGridShowType(PanelModel.InSelectItemBlock, leftTopPosRangeByPanel);
		DockyardPanelUtil.DeepCopyItemRangePos(LastLeftTopPos, leftTopPosRangeByPanel);
	}

	public void HandleDragSuccess()
	{
		DockyardPanelUtil.DeepCopyItemRangePos(AppropriatePos, LastLeftTopPos);
		PanelModel.InSelectItemBlock.AdsorbToAppropriatePosByAttachItem(AppropriatePos.RowStartIndex, AppropriatePos.ColStartIndex, AttachItem);
		PanelModel.BackpackPanelModel.Panel.SetButtonsState(isInSelectState: true);
	}

	public void HandleDragFail()
	{
		PanelModel.InSelectItemBlock.AdsorbToAppropriatePosByAttachItem(AppropriatePos.RowStartIndex, AppropriatePos.ColStartIndex, AttachItem);
		RefreshAllBackpackGridState(checkRangeChange: false);
		PanelModel.BackpackPanelModel.Panel.SetButtonsState(isInSelectState: true);
		PanelModel.BackpackPanelModel?.RefreshPanel(checkRangeChange: false);
	}

	public void RotateClick()
	{
		PanelModel.InSelectItemBlock.RotateBlock();
		RefreshAllBackpackGridState(checkRangeChange: false);
		TryHandleRotateFail();
		PanelModel.BackpackPanelModel?.RefreshPanel(checkRangeChange: false);
	}

	public void DisableInteractItemBlock(DockyardItemBlockOriginalData itemData, IPanelPos startPos)
	{
		GetInteractItemBlock(itemData.ItemId, startPos.RowIndex, startPos.ColIndex)?.SetItemData(null);
	}

	public void EnableInteractItemBlock(DockyardItemBlockOriginalData itemData)
	{
		GetInteractItemBlock(itemData.ItemId, LastLeftTopPos.RowStartIndex, LastLeftTopPos.ColStartIndex)?.SetItemData(itemData);
	}

	public void HandleOverlapConfirm()
	{
		RefreshBackpackGridState(PanelModel.InSelectItemBlock);
		PanelModel.ChangeShowItemData();
	}

	public void HandleFinishConfirm()
	{
		RefreshBackpackGridState(PanelModel.InSelectItemBlock);
		PanelModel.ChangeShowItemData();
		PanelModel.BackpackPanelModel?.Panel.DestroySelectItemBlock();
	}

	public IPanelPos GetLeftTopPanelPos(int itemId)
	{
		if (GetInteractItemBlock(itemId, LastLeftTopPos.RowStartIndex, LastLeftTopPos.ColStartIndex) == null)
		{
			Log.Instance.Error((ELogModule)256, (ELogAuthor)10, "查找不到对应的InteractItemBlock", new ReadOnlySpan<(string, object)>(("ItemId", (object)itemId)));
			return new PanelPos
			{
				RowIndex = -1,
				ColIndex = -1
			};
		}
		return new PanelPos
		{
			RowIndex = LastLeftTopPos.RowStartIndex,
			ColIndex = LastLeftTopPos.ColStartIndex
		};
	}

	public void ResetLastBackpackGridShowType()
	{
		ResetBackpackGridShowType(LastLeftTopPos);
	}
}
