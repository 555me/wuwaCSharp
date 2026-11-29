using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisShapePanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateItemTemplate_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisGridPanel itemView;

		public UUIItem item;

		public TetrisShapePanel _003C_003E4__this;

		public long refreshVersion;

		public CellInstance data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisShapePanel tetrisShapePanel = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = itemView.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner(), item);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItemTemplate_003Ed__7>(ref val2, ref this);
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
					if (!itemView.IsDestroyOrDestroying && !itemView.WaitToDestroy)
					{
						if (tetrisShapePanel.IsDestroyOrDestroying || tetrisShapePanel.WaitToDestroy || tetrisShapePanel.PoolManager == null)
						{
							goto IL_00dd;
						}
						UUIItem? rootItem = itemView.GetRootItem();
						if (rootItem == null || !((UnrealObject)rootItem).IsValid())
						{
							goto IL_00dd;
						}
						if (refreshVersion != tetrisShapePanel.RefreshVersion)
						{
							tetrisShapePanel.PoolManager.ReturnGrid(itemView);
						}
						else
						{
							itemView.Refresh(data);
							itemView.SetUiActive(visibility: true);
							tetrisShapePanel.ListItems.Add(itemView);
						}
					}
					goto end_IL_0011;
					IL_00dd:
					itemView.Destroy();
					end_IL_0011:;
				}
				catch (Exception ex)
				{
					if (!itemView.IsDestroyOrDestroying && !itemView.WaitToDestroy)
					{
						itemView.Destroy();
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("componentId", tetrisShapePanel.ComponentId);
					buffer[1] = ("refreshVersion", refreshVersion);
					buffer[2] = ("error", ex.ToString());
					instance.Error((ELogModule)6, (ELogAuthor)100, "TetrisShapePanel 创建手牌格子失败", (ReadOnlySpan<(string, object)>)buffer);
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

	private readonly List<TetrisGridPanel> ListItems = new List<TetrisGridPanel>();

	private IGridPoolManager? PoolManager;

	private long RefreshVersion;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void SetPoolManager(IGridPoolManager manager)
	{
		PoolManager = manager;
	}

	public void RefreshView(BlockInstance? data)
	{
		if (IsDestroyOrDestroying || WaitToDestroy)
		{
			return;
		}
		ClearItems();
		if (data == null)
		{
			return;
		}
		UUIItem item = GetItem(0);
		UUIItem item2 = GetItem(1);
		int boundRectWidth = data.BoundRectWidth;
		int boundRectHeight = data.BoundRectHeight;
		int num = int.MaxValue;
		int num2 = int.MinValue;
		int num3 = int.MaxValue;
		int num4 = int.MinValue;
		(int, int)[] offsets = data.Offsets;
		for (int i = 0; i < offsets.Length; i++)
		{
			(int, int) rotatedOffset = TetrisUtils.GetRotatedOffset(offsets[i], boundRectWidth, boundRectHeight, data.Rotation);
			if (rotatedOffset.Item1 < num)
			{
				(num, _) = rotatedOffset;
			}
			if (rotatedOffset.Item1 > num2)
			{
				(num2, _) = rotatedOffset;
			}
			if (rotatedOffset.Item2 < num3)
			{
				num3 = rotatedOffset.Item2;
			}
			if (rotatedOffset.Item2 > num4)
			{
				num4 = rotatedOffset.Item2;
			}
		}
		int num5 = num4 - num3 + 1;
		int num6 = num2 - num + 1;
		float num7 = (float)(5 - num5) / 2f - (float)num3;
		float num8 = (float)(5 - num6) / 2f - (float)num;
		for (int j = 0; j < data.Offsets.Length; j++)
		{
			(int, int) rotatedOffset2 = TetrisUtils.GetRotatedOffset(data.Offsets[j], boundRectWidth, boundRectHeight, data.Rotation);
			(EGemType GemType, EBombType BombType) cellAttachmentTypes = data.GetCellAttachmentTypes(j);
			EGemType item3 = cellAttachmentTypes.GemType;
			EBombType item4 = cellAttachmentTypes.BombType;
			CellInstance data2 = new CellInstance
			{
				ColorId = data.ColorId,
				GemType = item3,
				BombType = item4
			};
			(float, float) offset = ((float)rotatedOffset2.Item1 + num8, (float)rotatedOffset2.Item2 + num7);
			CreateShape(item, item2, offset, data2);
		}
	}

	private void CreateShape(UUIItem itemTemplate, UUIItem list, (float Row, float Column) offset, CellInstance data)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		float width = itemTemplate.GetWidth();
		float height = itemTemplate.GetHeight();
		(TetrisGridPanel Grid, bool IsNew) grid = PoolManager.GetGrid(list);
		TetrisGridPanel item = grid.Grid;
		bool item2 = grid.IsNew;
		UUIItem val = null;
		val = ((!item2) ? item.GetRootItem() : LguiUtil.Instance.CopyItem(itemTemplate, (USceneComponent?)(object)list));
		float anchorOffsetX = width / 2f + offset.Column * width;
		val.SetAnchorOffsetX(anchorOffsetX);
		float anchorOffsetY = 0f - height / 2f - offset.Row * height;
		val.SetAnchorOffsetY(anchorOffsetY);
		if (item2)
		{
			UniTaskExtensions.Forget(CreateItemTemplate(val, item, data, RefreshVersion));
			return;
		}
		ListItems.Add(item);
		item.SetUiActive(visibility: true);
		item.Refresh(data);
	}

	[AsyncStateMachine(typeof(_003CCreateItemTemplate_003Ed__7))]
	private UniTask CreateItemTemplate(UUIItem item, TetrisGridPanel itemView, CellInstance data, long refreshVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemTemplate_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.itemView = itemView;
		obj.data = data;
		obj.refreshVersion = refreshVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemTemplate_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public List<TetrisGridPanel> GetAllListItems()
	{
		return ListItems;
	}

	public void ClearItems()
	{
		RefreshVersion++;
		foreach (TetrisGridPanel listItem in ListItems)
		{
			PoolManager.ReturnGrid(listItem);
		}
		ListItems.Clear();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		ClearItems();
		PoolManager = null;
	}
}
