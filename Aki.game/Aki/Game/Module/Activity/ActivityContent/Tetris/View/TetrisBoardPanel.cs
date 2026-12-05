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

public class TetrisBoardPanel : UiPanelBase
{
	private static class EComponents
	{
		public const int GridItem = 0;

		public const int List = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateItemTemplate_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisBoardGridPanel itemView;

		public UUIItem item;

		public TetrisBoardPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisBoardPanel tetrisBoardPanel = _003C_003E4__this;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItemTemplate_003Ed__17>(ref val2, ref this);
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
				tetrisBoardPanel.ListItems[TetrisUtils.GenPosKey(itemView.Row, itemView.Column)] = itemView;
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
	private struct _003CCreateShape_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem itemTemplate;

		public UUIItem list;

		public (int R, int C) offset;

		public TetrisBoardPanel _003C_003E4__this;

		private TetrisBoardGridPanel _003Cshape_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisBoardPanel tetrisBoardPanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					float width = itemTemplate.GetWidth();
					float height = itemTemplate.GetHeight();
					UUIItem val = LguiUtil.Instance.CopyItem(itemTemplate, (USceneComponent?)(object)list);
					float anchorOffsetX = width / 2f + (float)offset.C * width;
					val.SetAnchorOffsetX(anchorOffsetX);
					float anchorOffsetY = 0f - height / 2f - (float)offset.R * height;
					val.SetAnchorOffsetY(anchorOffsetY);
					_003Cshape_003E5__2 = new TetrisBoardGridPanel(offset.R, offset.C);
					UniTask val2 = tetrisBoardPanel.CreateItemTemplate(val, _003Cshape_003E5__2);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateShape_003Ed__16>(ref val3, ref this);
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
				_003Cshape_003E5__2.HideGrid();
				tetrisBoardPanel.ListItems[TetrisUtils.GenPosKey(offset.R, offset.C)] = _003Cshape_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cshape_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cshape_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisBoardPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisBoardPanel tetrisBoardPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = tetrisBoardPanel.GetItem(0);
					UUIItem item2 = tetrisBoardPanel.GetItem(1);
					List<UniTask> list = new List<UniTask>(64);
					for (int i = 0; i < 8; i++)
					{
						for (int j = 0; j < 8; j++)
						{
							list.Add(tetrisBoardPanel.CreateShape(item, item2, (R: i, C: j)));
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private readonly Dictionary<int, TetrisBoardGridPanel> ListItems = new Dictionary<int, TetrisBoardGridPanel>();

	private readonly HashSet<int> DragHighlightedPositions = new HashSet<int>();

	private readonly HashSet<int> RemovingPositions = new HashSet<int>();

	private TetrisBoardData? CurrentBoardData;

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

	public void RefreshView(TetrisBoardData? data, bool isInit, bool isTakeBack = false)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		if (data == null)
		{
			return;
		}
		CurrentBoardData = data;
		TetrisCellData[,] cells = data.Cells;
		bool flag = isInit | isTakeBack;
		if (flag)
		{
			AudioSystem.Instance.PostEvent("play_ui_cube_efx_up");
		}
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				if (!ListItems.TryGetValue(TetrisUtils.GenPosKey(i, j), out TetrisBoardGridPanel itemView))
				{
					continue;
				}
				TetrisCellData tetrisCellData = cells[i, j];
				if (tetrisCellData.IsOccupied)
				{
					itemView.Refresh(tetrisCellData);
					if (flag)
					{
						itemView.HideGrid();
						float num = Math.Abs((float)i - 3.5f) + Math.Abs((float)j - 3.5f);
						TetrisCellData capturedCellData = tetrisCellData;
						TimerSystem.GameplayTimeInstance.Delay(GuardTimerCallback((float _) =>
						{
							itemView.Refresh(capturedCellData);
							itemView.PlayAnim("Start");
						}), 50f * num, (Stat)null, (string)null, true, 1f);
					}
				}
				else
				{
					int item = TetrisUtils.GenPosKey(i, j);
					if (!RemovingPositions.Contains(item))
					{
						itemView.HideGrid();
					}
				}
			}
		}
	}

	public void PlayLoseRefreshAnimation(TetrisBoardData data, Action? onComplete)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		CurrentBoardData = data;
		TetrisCellData[,] cells = data.Cells;
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				if (ListItems.TryGetValue(TetrisUtils.GenPosKey(i, j), out TetrisBoardGridPanel value))
				{
					value.RefreshWithColorId(value.ColorId);
				}
			}
		}
		int num = 0;
		for (int k = 0; k < 8; k++)
		{
			for (int l = 0; l < 8; l++)
			{
				int key = TetrisUtils.GenPosKey(k, l);
				if (ListItems.TryGetValue(key, out TetrisBoardGridPanel itemView))
				{
					int num2 = (k + l + 1) * 25;
					if (num2 > num)
					{
						num = num2;
					}
					TetrisCellData cellData = cells[k, l];
					TimerSystem.GameplayTimeInstance.Delay(GuardTimerCallback((float _) =>
					{
						itemView.RefreshWithColorId(cellData.ColorId);
						itemView.PlayAnim("Start");
					}), (float)num2, (Stat)null, (string)null, true, 1f);
				}
			}
		}
		AudioSystem.Instance.PostEvent("play_ui_cube_efx_stone");
		if (onComplete != null)
		{
			TimerSystem.GameplayTimeInstance.Delay(GuardTimerCallback((float _) =>
			{
				onComplete();
			}), (float)(num + 700), (Stat)null, (string)null, true, 1f);
		}
	}

	public void PlayPlaceAnimation(IReadOnlyList<(int Row, int Column)> positions, Action? onComplete = null)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		foreach (var position in positions)
		{
			int key = TetrisUtils.GenPosKey(position.Row, position.Column);
			if (ListItems.TryGetValue(key, out TetrisBoardGridPanel value))
			{
				value.PlayAnim("Up");
			}
		}
		if (onComplete != null)
		{
			TimerSystem.GameplayTimeInstance.Delay(GuardTimerCallback((float _) =>
			{
				onComplete();
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
	}

	public void PlayRemoveAnimation(TetrisClearInfo clearInfo, Action? onNext = null, Action? onComplete = null)
	{
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected Obj, but got Unknown
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected Obj, but got Unknown
		HashSet<int> hashSet = new HashSet<int>();
		int[] clearedRows = clearInfo.ClearedRows;
		foreach (int item in clearedRows)
		{
			hashSet.Add(item);
		}
		HashSet<int> rowSet = hashSet;
		hashSet = new HashSet<int>();
		clearedRows = clearInfo.ClearedCols;
		foreach (int item in clearedRows)
		{
			hashSet.Add(item);
		}
		HashSet<int> colSet = hashSet;
		int maxDelay = 0;
		(int, int, int)[] clearedPositions = clearInfo.ClearedPositions;
		foreach ((int, int, int) pos in clearedPositions)
		{
			playOne(pos, useRemove2: false);
		}
		clearedPositions = clearInfo.SealChangePositions;
		foreach ((int, int, int) pos2 in clearedPositions)
		{
			playOne(pos2, useRemove2: true);
		}
		clearedPositions = clearInfo.TriggeredBombs;
		for (int i = 0; i < clearedPositions.Length; i++)
		{
			(int, int, int) tuple = clearedPositions[i];
			int key = TetrisUtils.GenPosKey(tuple.Item1, tuple.Item2);
			if (ListItems.TryGetValue(key, out TetrisBoardGridPanel value))
			{
				value.RefreshWithColorId(tuple.Item3, EBombType.Bomb);
				value.PlayAnim("Bomb");
			}
		}
		clearedPositions = clearInfo.TriggeredSuperBombs;
		for (int i = 0; i < clearedPositions.Length; i++)
		{
			(int, int, int) tuple2 = clearedPositions[i];
			int key2 = TetrisUtils.GenPosKey(tuple2.Item1, tuple2.Item2);
			if (ListItems.TryGetValue(key2, out TetrisBoardGridPanel value2))
			{
				value2.RefreshWithColorId(tuple2.Item3, EBombType.SuperBomb);
				value2.PlayAnim("Bomb2");
			}
		}
		if (clearInfo.HasTriggeredBombs)
		{
			if (onNext != null)
			{
				TimerSystem.GameplayTimeInstance.Delay(GuardTimerCallback((float _) =>
				{
					onNext();
				}), 550f, (Stat)null, (string)null, true, 1f);
			}
		}
		else
		{
			onNext?.Invoke();
		}
		if (clearInfo.HasRemoveAnimation)
		{
			if (onComplete != null)
			{
				TimerSystem.GameplayTimeInstance.Delay(GuardTimerCallback((float _) =>
				{
					onComplete();
				}), (float)(maxDelay + 1000), (Stat)null, (string)null, true, 1f);
			}
		}
		else
		{
			onComplete?.Invoke();
		}
		void playOne((int Row, int Column, int ColorId) tuple3, bool useRemove2)
		{
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Expected Obj, but got Unknown
			int num = TetrisUtils.GenPosKey(tuple3.Row, tuple3.Column);
			if (ListItems.TryGetValue(num, out TetrisBoardGridPanel itemView) && Array.IndexOf(clearInfo.TriggeredBombs, tuple3) < 0 && Array.IndexOf(clearInfo.TriggeredSuperBombs, tuple3) < 0)
			{
				itemView.RefreshWithColorId(tuple3.ColorId);
				if (!clearInfo.IsBombExplosion)
				{
					int num2 = 0;
					bool flag = rowSet.Contains(tuple3.Row);
					bool flag2 = colSet.Contains(tuple3.Column);
					if (flag & flag2)
					{
						int val = (tuple3.Column + 1) * 25;
						int val2 = (8 - tuple3.Row) * 25;
						num2 = Math.Min(val, val2);
					}
					else if (flag)
					{
						num2 = (tuple3.Column + 1) * 25;
					}
					else if (flag2)
					{
						num2 = (8 - tuple3.Row) * 25;
					}
					if (num2 > maxDelay)
					{
						maxDelay = num2;
					}
					int capturedPosKey = num;
					var (capturedRow, capturedCol, _) = tuple3;
					RemovingPositions.Add(num);
					TimerSystem.GameplayTimeInstance.Delay(GuardTimerCallback((float _) =>
					{
						itemView.PlayAnim(useRemove2 ? "Remove2" : "Remove");
						if (useRemove2)
						{
							TetrisCellData cellData2 = GetCellData(capturedRow, capturedCol);
							if (cellData2 != null)
							{
								itemView.Refresh(cellData2);
							}
						}
						RemovingPositions.Remove(capturedPosKey);
					}), (float)num2, (Stat)null, (string)null, true, 1f);
				}
				else
				{
					itemView.PlayAnim(useRemove2 ? "Remove2" : "Remove");
					if (useRemove2)
					{
						TetrisCellData cellData = GetCellData(tuple3.Row, tuple3.Column);
						if (cellData != null)
						{
							itemView.Refresh(cellData);
						}
					}
				}
			}
		}
	}

	public void PlayCleanAnimation(bool isReset, Action? onComplete = null)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		float num = 0f;
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				int key = TetrisUtils.GenPosKey(i, j);
				if (!ListItems.TryGetValue(key, out TetrisBoardGridPanel itemView))
				{
					continue;
				}
				float num2 = (i + j + 1) * 25;
				float num3 = num2 + 1000f;
				TetrisCellData cellData = GetCellData(i, j);
				if (cellData == null)
				{
					continue;
				}
				if (cellData.Type == ECellType.Fixed)
				{
					if (!isReset)
					{
						num3 += 500f;
					}
				}
				else
				{
					itemView.HideGrid();
				}
				if (num < num3)
				{
					num = num3;
				}
				Action onCleanAnimationComplete = ((cellData.Type == ECellType.Fixed && !isReset) ? GuardCallback(() =>
				{
					itemView.PlayAnim("Start");
				}) : null);
				TimerSystem.GameplayTimeInstance.Delay(GuardTimerCallback((float _) =>
				{
					itemView.PlayAnim("Clean", onCleanAnimationComplete);
				}), num2, (Stat)null, (string)null, true, 1f);
			}
		}
		if (onComplete != null)
		{
			TimerSystem.GameplayTimeInstance.Delay(GuardTimerCallback((float _) =>
			{
				onComplete();
			}), num, (Stat)null, (string)null, true, 1f);
		}
	}

	public void ShowDragHighlight(List<(int Row, int Column)> positions, int colorId, List<int>? clearAbleRows = null, List<int>? clearAbleCols = null)
	{
		if (clearAbleRows == null)
		{
			clearAbleRows = new List<int>();
		}
		if (clearAbleCols == null)
		{
			clearAbleCols = new List<int>();
		}
		foreach (var position in positions)
		{
			int num = TetrisUtils.GenPosKey(position.Row, position.Column);
			if (ListItems.TryGetValue(num, out TetrisBoardGridPanel value))
			{
				DragHighlightedPositions.Add(num);
				value.ShowDragFrame(colorId);
			}
		}
		HashSet<int> hashSet = new HashSet<int>(clearAbleRows);
		HashSet<int> hashSet2 = new HashSet<int>(clearAbleCols);
		foreach (KeyValuePair<int, TetrisBoardGridPanel> listItem in ListItems)
		{
			TetrisBoardGridPanel value2 = listItem.Value;
			bool flag = hashSet.Contains(value2.Row);
			bool flag2 = hashSet2.Contains(value2.Column);
			value2.SetMaskItemActive(flag | flag2);
		}
	}

	public void ClearDragHighlight()
	{
		foreach (int dragHighlightedPosition in DragHighlightedPositions)
		{
			if (ListItems.TryGetValue(dragHighlightedPosition, out TetrisBoardGridPanel value))
			{
				value.HideDragFrame();
				TetrisCellData cellData = GetCellData(value.Row, value.Column);
				if (cellData != null && cellData.IsOccupied)
				{
					value.Refresh(cellData);
				}
				else
				{
					value.HideGrid();
				}
			}
		}
		DragHighlightedPositions.Clear();
		foreach (KeyValuePair<int, TetrisBoardGridPanel> listItem in ListItems)
		{
			listItem.Value.SetMaskItemActive(active: false);
		}
	}

	private TetrisCellData? GetCellData(int row, int column)
	{
		TetrisBoardData? currentBoardData = CurrentBoardData;
		if (currentBoardData == null)
		{
			return null;
		}
		return currentBoardData.Cells[row, column];
	}

	public TetrisBoardGridPanel? GetGridPanel(int row, int column)
	{
		return ListItems.GetValueOrDefault(TetrisUtils.GenPosKey(row, column));
	}

	[AsyncStateMachine(typeof(_003CCreateShape_003Ed__16))]
	private UniTask CreateShape(UUIItem itemTemplate, UUIItem list, (int R, int C) offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateShape_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemTemplate = itemTemplate;
		obj.list = list;
		obj.offset = offset;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateShape_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateItemTemplate_003Ed__17))]
	private UniTask CreateItemTemplate(UUIItem item, TetrisBoardGridPanel itemView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemTemplate_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.itemView = itemView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemTemplate_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		ListItems.Clear();
	}

	private Action? GuardCallback(Action? callback)
	{
		if (callback == null)
		{
			return null;
		}
		return () =>
		{
			if (!WaitToDestroy && !IsDestroyOrDestroying && !IsPendingDestroy)
			{
				callback();
			}
		};
	}

	private TTimerAction GuardTimerCallback(TTimerAction callback)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		return (float delta) =>
		{
			if (!WaitToDestroy && !IsDestroyOrDestroying && !IsPendingDestroy)
			{
				callback.Invoke(delta);
			}
		};
	}
}
