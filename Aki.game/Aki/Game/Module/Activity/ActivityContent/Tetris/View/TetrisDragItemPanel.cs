using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisDragItemPanel : UiPanelBase
{
	private static class EComponents
	{
		public const int GridItem = 0;

		public const int List = 1;

		public const int PnlHotkey = 2;
	}

	private class RotationInfo(FVector2D[] startingOffsets, float startingHotkeyAnchorOffsetX, float endingHotkeyAnchorOffsetX, bool isInTouch, FVector2D startingCentreOffset, FVector2D endingCentreOffset, float timeElapsed = 0f)
	{
		public readonly FVector2D[] StartingOffsets = startingOffsets;

		public readonly float StartingHotkeyAnchorOffsetX = startingHotkeyAnchorOffsetX;

		public readonly float EndingHotkeyAnchorOffsetX = endingHotkeyAnchorOffsetX;

		public readonly bool IsInTouch = isInTouch;

		public readonly FVector2D StartingCentreOffset = startingCentreOffset;

		public readonly FVector2D EndingCentreOffset = endingCentreOffset;

		public float TimeElapsed = timeElapsed;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateShape_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem itemTemplate;

		public UUIItem list;

		public TetrisDragItemPanel _003C_003E4__this;

		private TetrisBoardGridPanel _003Cshape_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisDragItemPanel tetrisDragItemPanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					UUIItem val = LguiUtil.Instance.CopyItem(itemTemplate, (USceneComponent?)(object)list);
					((UActorComponent)val).SetActive(true, false);
					_003Cshape_003E5__2 = new TetrisBoardGridPanel();
					UniTask val2 = _003Cshape_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner(), val);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateShape_003Ed__18>(ref val3, ref this);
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
				tetrisDragItemPanel.ListItems.Add(_003Cshape_003E5__2);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisDragItemPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisDragItemPanel tetrisDragItemPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = tetrisDragItemPanel.GetItem(0);
					tetrisDragItemPanel.GridWidth = item.GetWidth();
					tetrisDragItemPanel.GridHeight = item.GetHeight();
					UUIItem item2 = tetrisDragItemPanel.GetItem(1);
					int shapeMaxCellCount = ActivityTetrisConfig.GetShapeMaxCellCount();
					shapeMaxCellCount = ((shapeMaxCellCount > 0) ? shapeMaxCellCount : 25);
					tetrisDragItemPanel.ListItems.Capacity = shapeMaxCellCount;
					List<UniTask> list = new List<UniTask>(shapeMaxCellCount);
					for (int i = 0; i < shapeMaxCellCount; i++)
					{
						list.Add(tetrisDragItemPanel.CreateShape(item, item2));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				List<TetrisBoardGridPanel>.Enumerator enumerator = tetrisDragItemPanel.ListItems.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.SetUiActive(visibility: false);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				tetrisDragItemPanel.CurrentGridItemCount = 0;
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

	private readonly List<TetrisBoardGridPanel> ListItems = new List<TetrisBoardGridPanel>();

	private float GridWidth;

	private float GridHeight;

	private int CurrentGridItemCount;

	private LevelSequencePlayer? ViewSequencePlayer;

	private float RotationLength;

	private RotationInfo? CurrentRotationInfo;

	public Action? OnRotationFinished;

	public bool IsRotating => CurrentRotationInfo != null;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
		Nullable setting = ActivityTetrisConfig.Instance.GetSetting("RotationLength");
		if (setting.HasValue)
		{
			TetrisSetting valueOrDefault = setting.GetValueOrDefault();
			float rotationLength = valueOrDefault.RotationLength;
			RotationLength = rotationLength;
		}
	}

	protected override void OnBeforeDestroy()
	{
		StopRotation();
		OnRotationFinished = null;
		ListItems.Clear();
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}

	private void SetNumberOfGridItems(int count)
	{
		if (CurrentGridItemCount < count)
		{
			for (int i = CurrentGridItemCount; i < count; i++)
			{
				ListItems[i].SetUiActive(visibility: true);
			}
			CurrentGridItemCount = count;
		}
		else if (CurrentGridItemCount > count)
		{
			for (int j = count; j < CurrentGridItemCount; j++)
			{
				ListItems[j].SetUiActive(visibility: false);
			}
			CurrentGridItemCount = count;
		}
	}

	public void RefreshView(BlockInstance? data)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if ((object)data == null)
		{
			return;
		}
		SetNumberOfGridItems(data.Offsets.Length);
		int boundRectWidth = data.BoundRectWidth;
		int boundRectHeight = data.BoundRectHeight;
		for (int i = 0; i < data.Offsets.Length; i++)
		{
			TetrisBoardGridPanel tetrisBoardGridPanel = ListItems[i];
			UUIItem rootItem = tetrisBoardGridPanel.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAnchorOffset(TetrisUtils.GetRotatedAnchorOffset(data.Offsets[i], boundRectWidth, boundRectHeight, GridWidth, GridHeight, data.Rotation));
				var (gemType, bombType) = data.GetCellAttachmentTypes(i);
				tetrisBoardGridPanel.Refresh(new TetrisCellData
				{
					Type = ECellType.Normal,
					ColorId = data.ColorId,
					GemType = gemType,
					BombType = bombType
				});
			}
		}
		UUIItem item = GetItem(2);
		if (item != null)
		{
			item.SetAnchorOffsetX(TetrisUtils.GetRotateHotkeyAnchorOffsetX(boundRectWidth, boundRectHeight, GridWidth, data.Rotation));
		}
		ViewSequencePlayer.PlayLevelSequenceByName("Pick");
	}

	[AsyncStateMachine(typeof(_003CCreateShape_003Ed__18))]
	private UniTask CreateShape(UUIItem itemTemplate, UUIItem list)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateShape_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemTemplate = itemTemplate;
		obj.list = list;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateShape_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetHotkeyVisible(bool visible)
	{
		UUIItem item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	public void StartRotation(BlockInstance? data)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if ((object)data == null)
		{
			return;
		}
		if (RotationLength <= 0f)
		{
			RefreshView(data);
			OnRotationFinished?.Invoke();
			return;
		}
		ETetrisRotation previousRotation = data.PreviousRotation;
		FVector2D[] array = new FVector2D[data.Offsets.Length];
		SetNumberOfGridItems(data.Offsets.Length);
		int boundRectWidth = data.BoundRectWidth;
		int boundRectHeight = data.BoundRectHeight;
		for (int i = 0; i < data.Offsets.Length; i++)
		{
			TetrisBoardGridPanel tetrisBoardGridPanel = ListItems[i];
			UUIItem rootItem = tetrisBoardGridPanel.GetRootItem();
			if (rootItem != null)
			{
				array[i] = TetrisUtils.GetRotatedAnchorOffset(data.Offsets[i], boundRectWidth, boundRectHeight, GridWidth, GridHeight, previousRotation);
				rootItem.SetAnchorOffset(array[i]);
				var (gemType, bombType) = data.GetCellAttachmentTypes(i);
				tetrisBoardGridPanel.Refresh(new TetrisCellData
				{
					Type = ECellType.Normal,
					ColorId = data.ColorId,
					GemType = gemType,
					BombType = bombType
				});
			}
		}
		bool isInTouch = Info.Instance.IsInTouch();
		CurrentRotationInfo = new RotationInfo(array, TetrisUtils.GetRotateHotkeyAnchorOffsetX(boundRectWidth, boundRectHeight, GridWidth, previousRotation), TetrisUtils.GetRotateHotkeyAnchorOffsetX(boundRectWidth, boundRectHeight, GridWidth, data.Rotation), isInTouch, TetrisUtils.GetRotateCentreOffset(boundRectWidth, boundRectHeight, GridWidth, GridHeight, previousRotation), TetrisUtils.GetRotateCentreOffset(boundRectWidth, boundRectHeight, GridWidth, GridHeight, data.Rotation));
	}

	public void StopRotation()
	{
		CurrentRotationInfo = null;
	}

	public void HandleRotation(float delta, FVector2D currentDragPosition)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		RotationInfo currentRotationInfo = CurrentRotationInfo;
		if (currentRotationInfo == null)
		{
			return;
		}
		currentRotationInfo.TimeElapsed += delta;
		bool flag = currentRotationInfo.TimeElapsed < RotationLength;
		float num;
		if (flag)
		{
			num = currentRotationInfo.TimeElapsed / RotationLength;
			num = ((num < 0.5f) ? (MathF.Pow(num * 2f, 4f) * 0.5f) : ((1f - MathF.Pow(2f - num * 2f, 4f)) * 0.5f + 0.5f));
		}
		else
		{
			num = 1f;
		}
		for (int i = 0; i < currentRotationInfo.StartingOffsets.Length; i++)
		{
			UUIItem rootItem = ListItems[i].GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAnchorOffset(TetrisUtils.RotatePosition(currentRotationInfo.StartingOffsets[i], num));
			}
		}
		UUIItem item = GetItem(2);
		if (item != null)
		{
			float anchorOffsetX = FMath.Lerp<float>(CurrentRotationInfo.StartingHotkeyAnchorOffsetX, CurrentRotationInfo.EndingHotkeyAnchorOffsetX, num);
			item.SetAnchorOffsetX(anchorOffsetX);
		}
		if (CurrentRotationInfo.IsInTouch && !currentDragPosition.ContainsNaN())
		{
			UUIItem rootItem2 = GetRootItem();
			if (rootItem2 != null)
			{
				float num2 = FMath.Lerp<float>(CurrentRotationInfo.StartingCentreOffset.X, CurrentRotationInfo.EndingCentreOffset.X, num);
				float num3 = FMath.Lerp<float>(CurrentRotationInfo.StartingCentreOffset.Y, CurrentRotationInfo.EndingCentreOffset.Y, num);
				FVector2D anchorOffset = new FVector2D(currentDragPosition.X + num2, currentDragPosition.Y + num3);
				rootItem2.SetAnchorOffset(anchorOffset);
			}
		}
		if (!flag)
		{
			CurrentRotationInfo = null;
			OnRotationFinished?.Invoke();
		}
	}
}
