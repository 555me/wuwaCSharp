using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardInteractItemBlock : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Texture = 0;

		public const int RealTexture = 1;

		public const int DraggableItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTexture_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardInteractItemBlock _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardInteractItemBlock dockyardInteractItemBlock = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUITexture texture = dockyardInteractItemBlock.GetTexture(0);
					UUITexture texture2 = dockyardInteractItemBlock.GetTexture(1);
					dockyardInteractItemBlock.InitTextureTransform(texture);
					dockyardInteractItemBlock.InitTextureTransform(texture2);
					Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(dockyardInteractItemBlock.ItemId);
					UniTask[] array = new UniTask[2];
					FishingItem value = fishingItemConfig.Value;
					array[0] = dockyardInteractItemBlock.SetTextureAsync(value.Pic, texture);
					value = fishingItemConfig.Value;
					array[1] = dockyardInteractItemBlock.SetTextureAsync(value.Pic, texture2);
					UniTask val = UniTask.WhenAll(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTexture_003Ed__16>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardInteractItemBlock _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardInteractItemBlock dockyardInteractItemBlock = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dockyardInteractItemBlock.InitDrag();
					dockyardInteractItemBlock.InitValidData();
					dockyardInteractItemBlock.InitTargetId();
					dockyardInteractItemBlock.InitRootItemTransform();
					UniTask val = dockyardInteractItemBlock.InitTexture();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val2, ref this);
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
				dockyardInteractItemBlock.InitOther();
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

	private List<List<int>> ValidDoublyList = new List<List<int>>();

	public readonly IPanelPos ValidStartPos = new PanelPos
	{
		RowIndex = -1,
		ColIndex = -1
	};

	private DockyardInteractPanelModel ParentModel;

	public DockyardItemBlockOriginalData ItemData;

	private readonly IPanelPos ShapeLength = new PanelPos
	{
		RowIndex = -1,
		ColIndex = -1
	};

	public int ItemId;

	public IPanelPos StartPos;

	public readonly int RotateType;

	protected float GridWidth;

	public DockyardInteractItemBlock(int itemId, IPanelPos startPos, int rotateType, float gridWidth)
	{
		ItemId = itemId;
		StartPos = startPos;
		RotateType = rotateType;
		GridWidth = gridWidth;
	}

	protected override void OnRegisterComponent()
	{
		ParentModel = OpenParam as DockyardInteractPanelModel;
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIDraggableComponent));
		ComponentRegisterInfos = list;
	}

	private void InitDrag()
	{
		UUIDraggableComponent? draggable = GetDraggable(2);
		draggable.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
		draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
	}

	private void OnPointerUp(ULGUIPointerEventData eventData)
	{
		if (ItemData != null)
		{
			ParentModel?.DragClick(ItemData, StartPos);
		}
	}

	private void OnDragBegin(ULGUIPointerEventData eventData)
	{
		if (ItemData != null)
		{
			ParentModel?.DragBegin(ItemData, StartPos);
		}
	}

	private void InitValidData()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(ItemId);
		FishingConfig instance = FishingConfig.Instance;
		FishingItem value = fishingItemConfig.Value;
		FishingGridItemShape fishingShapeConfig = instance.GetFishingShapeConfig(value.Shap);
		IntArray[] array = fishingShapeConfig.FillState();
		ShapeLength.RowIndex = array.Length;
		ShapeLength.ColIndex = array[0].ArrayIntLength;
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < array[i].ArrayIntLength; j++)
			{
				if (array[i].ArrayInt(j) == 1)
				{
					num = ((num == -1) ? i : Math.Min(num, i));
					num2 = ((num2 == -1) ? i : Math.Max(num2, i));
					num3 = ((num3 == -1) ? j : Math.Min(num3, j));
					num4 = ((num4 == -1) ? j : Math.Max(num4, j));
				}
			}
		}
		ValidStartPos.ColIndex = num3;
		ValidStartPos.RowIndex = num;
		for (int k = 0; k < num2 - num + 1; k++)
		{
			ValidDoublyList.Add(new List<int>());
			for (int l = 0; l < num4 - num3 + 1; l++)
			{
				int item = array[k + num].ArrayInt(l + num3);
				ValidDoublyList[k].Add(item);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitTexture_003Ed__16))]
	private UniTask InitTexture()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTexture_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTexture_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitTargetId()
	{
		List<List<int>> list = DockyardPanelUtil.RotateOriginalPosData(ValidDoublyList, (FishingItemRotate)RotateType);
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < list[i].Count; j++)
			{
				if (list[i][j] == 1)
				{
					IPanelPos interactPosByPos = ParentModel.GetInteractPosByPos(i + StartPos.RowIndex, j + StartPos.ColIndex);
					ParentModel.GetInteractGridData(interactPosByPos).SetTargetId(ItemId);
				}
			}
		}
	}

	private void RefreshFinish()
	{
		List<List<int>> list = new List<List<int>>();
		if (ItemData != null)
		{
			list = DockyardPanelUtil.RotateOriginalPosData(ItemData.ValidDoublyList, (FishingItemRotate)RotateType);
		}
		List<List<int>> list2 = DockyardPanelUtil.RotateOriginalPosData(ValidDoublyList, (FishingItemRotate)RotateType);
		for (int i = 0; i < list2.Count; i++)
		{
			for (int j = 0; j < list2[i].Count; j++)
			{
				IPanelPos interactPosByPos = ParentModel.GetInteractPosByPos(i + StartPos.RowIndex, j + StartPos.ColIndex);
				DockyardInteractGridData interactGridData = ParentModel.GetInteractGridData(interactPosByPos);
				if (list.Count > 0)
				{
					int num = list[i][j];
					interactGridData.IsFinish = num == 1;
				}
				else
				{
					interactGridData.IsFinish = false;
				}
			}
		}
	}

	private void InitTextureTransform(UUITexture texture)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		float width = (float)ValidDoublyList[0].Count * GridWidth;
		((UUIItem)texture).SetWidth(width);
		float height = (float)ValidDoublyList.Count * GridWidth;
		((UUIItem)texture).SetHeight(height);
		Vector2D val = DockyardPanelUtil.CalculateOriginalPivot(ShapeLength.RowIndex, ShapeLength.ColIndex);
		if (texture != null)
		{
			((UUIItem)texture).SetPivot(val.ToUeVector2D(false));
		}
		int num = RotateType * -90;
		FRotator val2 = new FRotator(0f, (float)num, 0f);
		((UUIItem)texture).SetUIRelativeRotation(ref val2);
	}

	private void InitRootItemTransform()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)(ValidStartPos.ColIndex + StartPos.ColIndex) * GridWidth;
		float num2 = (float)(ValidStartPos.RowIndex + StartPos.RowIndex) * GridWidth;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(new FVector2D(num, 0f - num2));
		}
	}

	private void InitOther()
	{
		ChangeTextureActive(realTextureActive: false);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ChangeTextureActive(bool realTextureActive)
	{
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(realTextureActive);
		}
		UUITexture? texture2 = GetTexture(0);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!realTextureActive);
		}
	}

	public void SetItemData(DockyardItemBlockOriginalData itemData)
	{
		ItemData = itemData;
		RefreshFinish();
		ChangeTextureActive(itemData != null);
	}

	public bool CheckIsTarget(int itemId, int rowIndex, int colIndex, int rotateType)
	{
		if (ItemId != itemId)
		{
			return false;
		}
		if (rowIndex != StartPos.RowIndex)
		{
			return false;
		}
		if (colIndex != StartPos.ColIndex)
		{
			return false;
		}
		if (rotateType != RotateType)
		{
			return false;
		}
		return true;
	}
}
