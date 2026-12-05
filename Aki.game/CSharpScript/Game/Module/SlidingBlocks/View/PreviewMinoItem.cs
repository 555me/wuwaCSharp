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

namespace CSharpScript.Game.Module.SlidingBlocks.View;

public class PreviewMinoItem : UiPanelBase
{
	private class CoordOffset
	{
		public required double X { get; set; }

		public required double Y { get; set; }
	}

	private enum EViewComponent
	{
		Sprite
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEndShow_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PreviewMinoItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreviewMinoItem previewMinoItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					previewMinoItem.IsUse = false;
					val = previewMinoItem.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEndShow_003Ed__6>(ref val, ref this);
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
	private struct _003CStartShow_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PreviewMinoItem _003C_003E4__this;

		public string styleName;

		public SlidingBlocksDefine.ETetrominoBorad tetrominoType;

		public double x;

		public double y;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PreviewMinoItem previewMinoItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					previewMinoItem.IsUse = true;
					Nullable config = ConfigTetrisStyleConfigByName.GetConfig(styleName, true);
					if (config.HasValue)
					{
						TetrisStyleConfig value = config.Value;
						previewMinoItem.SetSpriteByPath(value.ImagePath, previewMinoItem.GetSprite(0), setSize: false);
					}
					float width = previewMinoItem.RootItem.GetWidth();
					CoordOffset coordOffset = previewMinoItem.GetCoordOffset(tetrominoType);
					double num2 = x + coordOffset.X;
					double num3 = y + coordOffset.Y;
					double num4 = num2 * (double)width;
					double num5 = (0.0 - num3) * (double)width;
					UUIItem? rootItem = previewMinoItem.RootItem;
					if (rootItem != null)
					{
						rootItem.SetAnchorOffsetX((float)num4);
					}
					UUIItem? rootItem2 = previewMinoItem.RootItem;
					if (rootItem2 != null)
					{
						rootItem2.SetAnchorOffsetY((float)num5);
					}
					val = previewMinoItem.ShowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartShow_003Ed__5>(ref val, ref this);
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

	public bool IsUse;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetWidth(RootItem.GetWidth());
		}
		UUISprite? sprite2 = GetSprite(0);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetHeight(RootItem.GetHeight());
		}
	}

	[AsyncStateMachine(typeof(_003CStartShow_003Ed__5))]
	public UniTask StartShow(SlidingBlocksDefine.ETetrominoBorad tetrominoType, string styleName, double x, double y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CStartShow_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tetrominoType = tetrominoType;
		obj.styleName = styleName;
		obj.x = x;
		obj.y = y;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartShow_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEndShow_003Ed__6))]
	public UniTask EndShow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEndShow_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndShow_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CoordOffset GetCoordOffset(SlidingBlocksDefine.ETetrominoBorad boardType)
	{
		CoordOffset coordOffset = new CoordOffset
		{
			X = 0.0,
			Y = 0.0
		};
		switch (boardType)
		{
		case SlidingBlocksDefine.ETetrominoBorad.二乘二:
			coordOffset.X = 1.5;
			coordOffset.Y = 1.5;
			break;
		case SlidingBlocksDefine.ETetrominoBorad.三乘三:
			coordOffset.X = 1.0;
			coordOffset.Y = 1.0;
			break;
		case SlidingBlocksDefine.ETetrominoBorad.四乘四:
			coordOffset.X = 0.5;
			coordOffset.Y = 0.5;
			break;
		}
		return coordOffset;
	}
}
