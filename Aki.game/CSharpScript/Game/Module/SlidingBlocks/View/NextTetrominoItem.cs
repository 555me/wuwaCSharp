using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks.View;

public class NextTetrominoItem : UiPanelBase
{
	private enum EViewComponent
	{
		GridNode,
		GridItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddMinoItem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NextTetrominoItem _003C_003E4__this;

		public string styleName;

		public double x;

		public double y;

		private PreviewMinoItem _003CpreviewMinoItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NextTetrominoItem nextTetrominoItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0185;
					}
					_003CpreviewMinoItem_003E5__2 = nextTetrominoItem.PreviewMinoItems.Find((PreviewMinoItem value) => value.IsUse);
					if (_003CpreviewMinoItem_003E5__2 != null)
					{
						goto IL_00fb;
					}
					_003CpreviewMinoItem_003E5__2 = new PreviewMinoItem();
					UUIItem item = nextTetrominoItem.GetItem(1);
					UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item.GetParentAsUIItem());
					val3 = _003CpreviewMinoItem_003E5__2.CreateByActorAsync(((UActorComponent)val2).GetOwner());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddMinoItem_003Ed__8>(ref val, ref this);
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
				nextTetrominoItem.PreviewMinoItems.Add(_003CpreviewMinoItem_003E5__2);
				goto IL_00fb;
				IL_00fb:
				if (nextTetrominoItem.CurShowTetrominoBoard.HasValue)
				{
					val3 = _003CpreviewMinoItem_003E5__2.StartShow(nextTetrominoItem.CurShowTetrominoBoard.Value, styleName, x, y);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddMinoItem_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0185;
				}
				goto end_IL_000e;
				IL_0185:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpreviewMinoItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpreviewMinoItem_003E5__2 = null;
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
	private struct _003CChangePreviewTetromino_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NextTetrominoItem _003C_003E4__this;

		public ITetrominoConfig nextTetromino;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NextTetrominoItem CS_0024_003C_003E8__locals2 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<PreviewMinoItem>.Enumerator enumerator = CS_0024_003C_003E8__locals2.PreviewMinoItems.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PreviewMinoItem current = enumerator.Current;
							list.Add(current.EndShow());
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangePreviewTetromino_003Ed__7>(ref val2, ref this);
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
				SlidingBlocksUtil.FillMinoMapByGridConfig(nextTetromino.Board.Grids, nextTetromino.Board.BoardSize.X, (string styleName, double x, double y) =>
				{
					//IL_0004: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals2.AddMinoItem(styleName, x, y));
				});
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NextTetrominoItem _003C_003E4__this;

		private PreviewMinoItem _003CpreviewMinoItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NextTetrominoItem nextTetrominoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = nextTetrominoItem.GetItem(1);
					_003CpreviewMinoItem_003E5__2 = new PreviewMinoItem();
					UniTask val = _003CpreviewMinoItem_003E5__2.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				nextTetrominoItem.PreviewMinoItems.Add(_003CpreviewMinoItem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpreviewMinoItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpreviewMinoItem_003E5__2 = null;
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

	private SlidingBlocksDefine.ETetrominoType? CurShowTetromino;

	private SlidingBlocksDefine.ETetrominoBorad? CurShowTetrominoBoard;

	private readonly List<PreviewMinoItem> PreviewMinoItems = new List<PreviewMinoItem>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnTick(float delta)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		SlidingBlocksGameData gameData = SlidingBlocksModel.Instance.GameData;
		if (gameData.CurSpawnTetrominoList != null && gameData.CurSpawnTetrominoListIndex < gameData.CurSpawnTetrominoList.Count)
		{
			ITetrominoConfig tetrominoConfig = gameData.CurSpawnTetrominoList[gameData.CurSpawnTetrominoListIndex];
			if (CurShowTetromino != tetrominoConfig.Type)
			{
				CurShowTetromino = tetrominoConfig.Type;
				CurShowTetrominoBoard = (SlidingBlocksDefine.ETetrominoBorad)tetrominoConfig.Board.BoardSize.X;
				UniTaskExtensions.Forget(ChangePreviewTetromino(tetrominoConfig));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CChangePreviewTetromino_003Ed__7))]
	private UniTask ChangePreviewTetromino(ITetrominoConfig nextTetromino)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChangePreviewTetromino_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.nextTetromino = nextTetromino;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangePreviewTetromino_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddMinoItem_003Ed__8))]
	private UniTask AddMinoItem(string styleName, double x, double y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CAddMinoItem_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.styleName = styleName;
		obj.x = x;
		obj.y = y;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddMinoItem_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
