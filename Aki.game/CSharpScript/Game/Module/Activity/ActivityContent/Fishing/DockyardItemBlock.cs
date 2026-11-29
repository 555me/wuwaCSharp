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

public class DockyardItemBlock : UiPanelBase
{
	private class EComponentDefine
	{
		public const int SelectItem = 0;

		public const int Layout = 1;

		public const int GridItem = 2;

		public const int Texture = 3;

		public const int TextureMask = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitLayout_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemBlock _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemBlock dockyardItemBlock = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILayoutBase? layoutBase = dockyardItemBlock.GetLayoutBase(1);
					Func<DockyardItemBlockGrid> gridProxyCreateFunction = dockyardItemBlock.InitItem;
					AActor owner = ((UActorComponent)dockyardItemBlock.GetItem(2)).GetOwner();
					dockyardItemBlock.Layout = new GenericLayout<DockyardItemBlockGrid, IPanelPos>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					IEnumerable<IPanelPos> posDataList = dockyardItemBlock.Data.GetPosDataList();
					UniTask val = dockyardItemBlock.Layout.RefreshByDataAsync(new List<IPanelPos>(posDataList));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLayout_003Ed__27>(ref val2, ref this);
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
	private struct _003CInitTexture_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemBlock _003C_003E4__this;

		public UUITexture texture;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemBlock dockyardItemBlock = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					float num2 = (float)dockyardItemBlock.Data.Data.ValidDoublyList[0].Count * dockyardItemBlock.GridWidth;
					((UUIItem)texture).SetWidth(num2);
					float num3 = (float)dockyardItemBlock.Data.Data.ValidDoublyList.Count * dockyardItemBlock.GridWidth;
					((UUIItem)texture).SetHeight(num3);
					float num4 = (float)dockyardItemBlock.Data.Data.ValidStartPos.ColIndex * dockyardItemBlock.GridWidth + num2 / 2f;
					float num5 = (float)dockyardItemBlock.Data.Data.ValidStartPos.RowIndex * dockyardItemBlock.GridWidth + num3 / 2f;
					((UUIItem)texture).SetAnchorOffset(new FVector2D(num4, 0f - num5));
					int itemId = dockyardItemBlock.Data.Data.ItemId;
					Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(itemId);
					FishingItem value = fishingItemConfig.Value;
					UniTask val = dockyardItemBlock.SetTextureAsync(value.Pic, texture);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTexture_003Ed__32>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemBlock _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemBlock dockyardItemBlock = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dockyardItemBlock.InitGridItem();
					dockyardItemBlock.InitSelectItemSize();
					dockyardItemBlock.InitLayoutWidth();
					dockyardItemBlock.InitRootItemPivot();
					dockyardItemBlock.InitOther();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						dockyardItemBlock.InitTexture(dockyardItemBlock.GetTexture(3)),
						dockyardItemBlock.InitTexture(dockyardItemBlock.GetTexture(4)),
						dockyardItemBlock.InitLayout()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val2, ref this);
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
				dockyardItemBlock.SetTextureMaskActive(value: false);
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

	private const float MATERIAL_OFFSET_VALUE = 0.012f;

	protected GenericLayout<DockyardItemBlockGrid, IPanelPos> Layout;

	protected IDockyardGridInterface ParentModel;

	private Vector2D TempLguiCenterPos = Vector2D.Create();

	private Rotator TempRotator = Rotator.Create();

	private Vector2D LastDragPos = Vector2D.Create();

	private Vector2D TempAnchorOffset = Vector2D.Create();

	private Vector TempPointerPosition = Vector.Create();

	private Vector2D ResetAnchorOffset = Vector2D.Create();

	private Vector TempLeftTopWorldPos = Vector.Create();

	private Vector TempPivotWorldPos = Vector.Create();

	private Transform ItemWorldTrans = Transform.Create();

	private Transform TempAttachItemWorldTrans = Transform.Create();

	private Vector TempAttachItemPos = Vector.Create();

	private Vector2D TempOffset = Vector2D.Create();

	private Vector2D TempSize = Vector2D.Create();

	private Vector2D TempLeftTopLocalPos = Vector2D.Create();

	private UUIItem TempPanel;

	private FName MaterialOffsetName = new FName("Offset");

	private UiSequencePlayer SequencePlayer;

	private float GridWidth;

	public float BlockWidth;

	public float BlockHeight;

	protected DockyardItemBlockData Data;

	public DockyardItemBlock(DockyardItemBlockData data)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
	}

	protected override void OnRegisterComponent()
	{
		ParentModel = OpenParam as IDockyardGridInterface;
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CInitLayout_003Ed__27))]
	private UniTask InitLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLayout_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLayout_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitGridItem()
	{
		UUIItem item = GetItem(2);
		GridWidth = item.Width;
	}

	private void InitLayoutWidth()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)GetLayoutBase(1)).RootUIComp;
		List<List<int>> posDoublyList = Data.Data.PosDoublyList;
		int count = posDoublyList[0].Count;
		int count2 = posDoublyList.Count;
		rootUIComp.Get().SetWidth((float)count * GridWidth);
		BlockWidth = GridWidth * (float)count;
		BlockHeight = GridWidth * (float)count2;
	}

	private void InitSelectItemSize()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		List<List<int>> validDoublyList = Data.Data.ValidDoublyList;
		int count = validDoublyList[0].Count;
		int count2 = validDoublyList.Count;
		float num = (float)(count - 1) * GridWidth;
		float num2 = (float)(count2 - 1) * GridWidth;
		item.SetWidth(item.Width + num);
		item.SetHeight(item.Height + num2);
		FVector2D anchorOffset = item.GetAnchorOffset();
		IPanelPos validStartPos = Data.Data.ValidStartPos;
		item.SetAnchorOffset(new FVector2D(anchorOffset.X + (float)validStartPos.ColIndex * GridWidth + num * 1f / 2f, anchorOffset.Y - (float)validStartPos.RowIndex * GridWidth - num2 * 1f / 2f));
	}

	private void InitRootItemPivot()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Vector2D originalPivot = Data.GetOriginalPivot();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetPivot(originalPivot.ToUeVector2D(false));
		}
	}

	[AsyncStateMachine(typeof(_003CInitTexture_003Ed__32))]
	private UniTask InitTexture(UUITexture texture)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTexture_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.texture = texture;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTexture_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitOther()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer = new UiSequencePlayer(RootItem);
		Transform itemWorldTrans = ItemWorldTrans;
		FTransform val = ((USceneComponent)ParentUiItem).K2_GetComponentToWorld();
		itemWorldTrans.FromUeTransform(ref val);
		GetItem(0).SetUIActive(false);
		SetTextureMaterialActive(value: false);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshBlockRotate();
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
	}

	private DockyardItemBlockGrid InitItem()
	{
		return new DockyardItemBlockGrid
		{
			OpenParam = this
		};
	}

	private void RecordLeftTopWorldPos()
	{
		Data.RefreshLeftTopPosInBackpack(TempAnchorOffset, BlockWidth, BlockHeight, GridWidth);
		Vector2D leftTopAnchorOffset = Data.LeftTopAnchorOffset;
		TempLeftTopWorldPos.Set(leftTopAnchorOffset.X, leftTopAnchorOffset.Y, 0.0);
		ItemWorldTrans.TransformPosition(TempLeftTopWorldPos, TempLeftTopWorldPos);
	}

	private void RefreshTempPanelData(UUIItem panel)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (TempPanel != panel)
		{
			Transform tempAttachItemWorldTrans = TempAttachItemWorldTrans;
			FTransform val = ((USceneComponent)panel).K2_GetComponentToWorld();
			tempAttachItemWorldTrans.FromUeTransform(ref val);
			FVector2D pivot = panel.GetPivot();
			TempSize.Set((double)panel.Width, (double)panel.Height);
			TempOffset.Set((double)pivot.X * TempSize.X, (double)(1f - pivot.Y) * TempSize.Y);
			TempPanel = panel;
		}
	}

	private Vector2D GetPivotToTopLeftOffset()
	{
		Vector2D topLeftOffsetByRotate = Data.GetTopLeftOffsetByRotate();
		if (Data.IsInUpOrDown())
		{
			topLeftOffsetByRotate.X *= (double)BlockWidth;
			topLeftOffsetByRotate.Y *= (double)BlockHeight;
		}
		else
		{
			topLeftOffsetByRotate.X *= (double)BlockHeight;
			topLeftOffsetByRotate.Y *= (double)BlockWidth;
		}
		return topLeftOffsetByRotate;
	}

	public void OnPointerDown(ULGUIPointerEventData eventData)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ParentModel.DragBegin(Data.Data.IncId);
		RecordLeftTopWorldPos();
		if (ParentModel.CanDrag(Data.Data.IncId))
		{
			FVector pointerPosition = eventData.pointerPosition;
			LguiUtil.Instance.ConvertPointerPositionToLguiPosition(pointerPosition, LastDragPos);
			ParentModel?.OnItemBlockClick(Data.Data.IncId);
		}
		if (flag)
		{
			PlaySelectSequence("Grab");
		}
	}

	public void OnPointerUp(ULGUIPointerEventData eventData)
	{
		if (ParentModel.DragEnd(Data.Data.IncId))
		{
			PlaySelectSequence("Drop");
		}
	}

	public void OnDragBegin(ULGUIPointerEventData eventData)
	{
		if (ParentModel.DragBegin(Data.Data.IncId))
		{
			PlaySelectSequence("Grab");
		}
		RecordLeftTopWorldPos();
	}

	public void OnDrag(ULGUIPointerEventData eventData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (!ParentModel.CanDrag(Data.Data.IncId))
		{
			return;
		}
		FVector pointerPosition = eventData.pointerPosition;
		Vector2D val = Vector2D.Create();
		LguiUtil.Instance.ConvertPointerPositionToLguiPosition(pointerPosition, val);
		double num = val.X - LastDragPos.X;
		double num2 = val.Y - LastDragPos.Y;
		Vector2D val2 = Vector2D.Create(val.X, val.Y).SubtractionEqual(LastDragPos);
		if (val2.X != 0.0 || val2.Y != 0.0)
		{
			TempAnchorOffset.FromUeVector2D((IVector2D)(object)RootItem.GetAnchorOffset());
			Vector2D tempAnchorOffset = TempAnchorOffset;
			tempAnchorOffset.X += num;
			Vector2D tempAnchorOffset2 = TempAnchorOffset;
			tempAnchorOffset2.Y += num2;
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAnchorOffset(TempAnchorOffset.ToUeVector2D(false));
			}
			LastDragPos.DeepCopy(val);
			RecordLeftTopWorldPos();
		}
	}

	public void OnDragEnd(ULGUIPointerEventData eventData)
	{
		if (ParentModel.DragEnd(Data.Data.IncId))
		{
			PlaySelectSequence("Drop");
		}
	}

	public void SetAnchorOffset(double offsetX, double offsetY)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		TempAnchorOffset.Set(offsetX, offsetY);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(TempAnchorOffset.ToUeVector2D(false));
		}
		ResetAnchorOffset.DeepCopy(TempAnchorOffset);
		RecordLeftTopWorldPos();
	}

	public void SetAnchorOffsetByEventDataPointerPosition(FVector pointerPosition)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(pointerPosition, TempLguiCenterPos);
		TempPointerPosition.Set(TempLguiCenterPos.X, 0.0, TempLguiCenterPos.Y);
		UUIItem? rootItem = RootItem;
		FVector val = TempPointerPosition.ToUeVectorOld();
		rootItem.SetUIWorldLocation(ref val);
		FVector2D anchorOffset = RootItem.GetAnchorOffset();
		TempAnchorOffset.Set((double)anchorOffset.X, (double)anchorOffset.Y);
		ResetAnchorOffset.DeepCopy(TempAnchorOffset);
		RecordLeftTopWorldPos();
	}

	public void InitAnchorOffset(float gridWidth, float gridHeight, int startRowIndex, int startColIndex)
	{
		Vector2D centerPosInBackpack = Data.GetCenterPosInBackpack(startRowIndex, startColIndex);
		SetAnchorOffset((double)gridWidth * centerPosInBackpack.X, (double)gridHeight * centerPosInBackpack.Y * -1.0);
	}

	public void RotateBlock()
	{
		Data.RotateData();
		RefreshBlockRotate();
	}

	private void RefreshBlockRotate()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		float rotateValue = Data.GetRotateValue();
		TempRotator.Yaw = rotateValue;
		UUIItem? rootItem = RootItem;
		FRotator val = TempRotator.ToUeRotator();
		rootItem.SetUIRelativeRotation(ref val);
	}

	private void RefreshGridDragActive(bool value)
	{
		foreach (DockyardItemBlockGrid layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.RefreshDragItemActive(value);
		}
	}

	private void SetTextureMaterialActive(bool value)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (value)
		{
			((UUIBatchGeometryRenderable)GetTexture(3)).SetCustomMaterialScalarParameter(MaterialOffsetName, 0.012f);
		}
		else
		{
			((UUIBatchGeometryRenderable)GetTexture(3)).SetCustomMaterialScalarParameter(MaterialOffsetName, -1f);
		}
	}

	public void PlaySelectSequence(string sequenceName)
	{
		SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
		SequencePlayer.PlaySequencePurely(sequenceName);
	}

	public void SetItemBlockSelectState(bool value)
	{
		GetItem(0).SetUIActive(value);
		RefreshGridDragActive(value);
		SetTextureMaterialActive(value);
	}

	public void SetUiParent(UUIItem parentItem)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (ParentUiItem != parentItem)
		{
			ParentUiItem = parentItem;
			GetOriginalItem().SetUIParent(parentItem, true);
			Transform itemWorldTrans = ItemWorldTrans;
			FTransform val = ((USceneComponent)parentItem).K2_GetComponentToWorld();
			itemWorldTrans.FromUeTransform(ref val);
		}
	}

	public IPanelPosRange GetLeftTopPosRangeByOffset(Vector2D leftTopOffset)
	{
		return Data.GetLeftTopPosRangeByLeftTopPos(leftTopOffset, GridWidth);
	}

	public bool IsValidGridPos(int rowIndex, int colIndex)
	{
		return Data.IsValidGridPos(rowIndex, colIndex);
	}

	public void ResetToAppropriatePos(int panelRowCount, int panelColCount, UUIItem attachItem)
	{
		IPanelPosRange leftTopPosRangeByPanel = GetLeftTopPosRangeByPanel(attachItem);
		int num = 0;
		num = ((leftTopPosRangeByPanel.RowEndIndex < panelRowCount) ? ((leftTopPosRangeByPanel.RowStartIndex >= 0) ? leftTopPosRangeByPanel.RowStartIndex : 0) : (leftTopPosRangeByPanel.RowStartIndex - (leftTopPosRangeByPanel.RowEndIndex - panelRowCount)));
		int num2 = 0;
		num2 = ((leftTopPosRangeByPanel.ColEndIndex < panelColCount) ? ((leftTopPosRangeByPanel.ColStartIndex >= 0) ? leftTopPosRangeByPanel.ColStartIndex : 0) : (leftTopPosRangeByPanel.ColStartIndex - (leftTopPosRangeByPanel.ColEndIndex - panelColCount)));
		AdsorbToAppropriatePosByAttachItem(num, num2, attachItem);
	}

	public void AdsorbToAppropriatePosByAttachItem(int targetRowIndex, int targetColIndex, UUIItem attachItem)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		float num = GridWidth * (float)targetColIndex;
		float num2 = GridWidth * (float)targetRowIndex;
		Vector2D pivotToTopLeftOffset = GetPivotToTopLeftOffset();
		FVector2D pivot = attachItem.GetPivot();
		TempPivotWorldPos.Set((double)(num - pivot.X * attachItem.Width) - pivotToTopLeftOffset.X, (double)(0f - num2 - (1f - pivot.Y) * attachItem.Height) - pivotToTopLeftOffset.Y, 0.0);
		Transform tempAttachItemWorldTrans = TempAttachItemWorldTrans;
		FTransform val = ((USceneComponent)attachItem).K2_GetComponentToWorld();
		tempAttachItemWorldTrans.FromUeTransform(ref val);
		TempAttachItemWorldTrans.TransformPosition(TempPivotWorldPos, TempPivotWorldPos);
		UUIItem? rootItem = RootItem;
		FVector val2 = TempPivotWorldPos.ToUeVectorOld();
		rootItem.SetUIWorldLocation(ref val2);
		FVector2D anchorOffset = RootItem.GetAnchorOffset();
		TempAnchorOffset.Set((double)anchorOffset.X, (double)anchorOffset.Y);
		ResetAnchorOffset.DeepCopy(TempAnchorOffset);
	}

	public int GetUniqueId()
	{
		return Data.Data.IncId;
	}

	public int GetItemId()
	{
		return Data.Data.ItemId;
	}

	public DockyardItemBlockData GetData()
	{
		return Data;
	}

	public void SetHierarchyIndex(int hierarchyIndex)
	{
		RootItem.SetHierarchyIndex(hierarchyIndex);
	}

	public bool IsRangeChange(IPanelPosRange lastLeftTopPos, IPanelPosRange leftTopPos)
	{
		if (lastLeftTopPos.RowStartIndex != leftTopPos.RowStartIndex)
		{
			return true;
		}
		if (lastLeftTopPos.RowEndIndex != leftTopPos.RowEndIndex)
		{
			return true;
		}
		if (lastLeftTopPos.ColStartIndex != leftTopPos.ColStartIndex)
		{
			return true;
		}
		if (lastLeftTopPos.ColEndIndex != leftTopPos.ColEndIndex)
		{
			return true;
		}
		return false;
	}

	public bool IsPartOutOfRange(IPanelPosRange pos, int panelRowCount, int panelColCount)
	{
		if (pos.RowStartIndex >= 0 && pos.RowEndIndex < panelRowCount && pos.ColStartIndex >= 0 && pos.ColEndIndex < panelColCount)
		{
			return false;
		}
		for (int i = pos.RowStartIndex; i <= pos.RowEndIndex; i++)
		{
			for (int j = pos.ColStartIndex; j <= pos.ColEndIndex; j++)
			{
				if ((i < 0 || i >= panelRowCount || j < 0 || j >= panelColCount) && IsValidGridPos(i, j))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsOutOfRange(IPanelPosRange pos, int panelRowCount, int panelColCount)
	{
		if (pos.RowEndIndex < 0 || pos.RowStartIndex >= panelRowCount || pos.ColEndIndex < 0 || pos.ColStartIndex >= panelColCount)
		{
			return true;
		}
		for (int i = pos.RowStartIndex; i <= pos.RowEndIndex; i++)
		{
			for (int j = pos.ColStartIndex; j <= pos.ColEndIndex; j++)
			{
				if (i >= 0 && i < panelRowCount && j >= 0 && j < panelColCount && IsValidGridPos(i, j))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool IsItemBlockInPanel(UUIItem panel)
	{
		RefreshTempPanelData(panel);
		TempAttachItemWorldTrans.InverseTransformPosition(TempLeftTopWorldPos, TempAttachItemPos);
		Vector tempAttachItemPos = TempAttachItemPos;
		tempAttachItemPos.X += TempOffset.X;
		Vector tempAttachItemPos2 = TempAttachItemPos;
		tempAttachItemPos2.Y -= TempOffset.Y;
		if (TempAttachItemPos.X < (double)(0f - BlockWidth) || TempAttachItemPos.X > TempSize.X)
		{
			return false;
		}
		if (TempAttachItemPos.Y < (double)(0f - BlockHeight) || TempAttachItemPos.Y > TempSize.Y)
		{
			return false;
		}
		return true;
	}

	public IPanelPosRange GetLeftTopPosRangeByPanel(UUIItem panel)
	{
		RecordLeftTopWorldPos();
		RefreshTempPanelData(panel);
		TempAttachItemWorldTrans.InverseTransformPosition(TempLeftTopWorldPos, TempAttachItemPos);
		TempLeftTopLocalPos.Set(TempAttachItemPos.X + TempOffset.X, TempAttachItemPos.Y - TempOffset.Y);
		return DockyardPanelUtil.CreateAndDeepCopyItemRangePos(GetLeftTopPosRangeByOffset(TempLeftTopLocalPos));
	}

	public int GetValueByPanelPos(IPanelPos panelPos)
	{
		int rowIndex = panelPos.RowIndex;
		int colIndex = panelPos.ColIndex;
		return Data.Data.PosDoublyList[rowIndex][colIndex];
	}

	public void SetTextureMaskActive(bool value)
	{
		((UUIItem)GetTexture(4)).SetUIActive(value);
	}

	public void RefreshItemBlockData(DockyardItemBlockData itemData)
	{
		Data = itemData;
	}
}
