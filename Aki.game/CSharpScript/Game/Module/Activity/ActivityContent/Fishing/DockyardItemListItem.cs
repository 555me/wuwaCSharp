using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardItemListItem : GridProxyAbstract<DockyardItemBlockOriginalData>
{
	private class EComponentDefine
	{
		public const int DraggableItem = 0;

		public const int CupIcon = 1;

		public const int TxtPrice = 2;

		public const int NewItem = 3;

		public const int FirstLayoutItem = 4;

		public const int SecondLayoutItem = 5;

		public const int ThirdLayoutItem = 6;

		public const int Texture = 7;

		public const int DelegateItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitListLayout_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem layoutItem;

		public DockyardItemListItem _003C_003E4__this;

		public int tag;

		private ListLayout _003ClistLayout_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemListItem dockyardItemListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003ClistLayout_003E5__2 = new ListLayout();
					UniTask val = _003ClistLayout_003E5__2.CreateThenShowByActorAsync(((UActorComponent)layoutItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitListLayout_003Ed__14>(ref val2, ref this);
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
				dockyardItemListItem.ListLayoutMap.Add(tag, _003ClistLayout_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClistLayout_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClistLayout_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemListItem dockyardItemListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dockyardItemListItem.InitDrag();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						dockyardItemListItem.InitListLayout(3, dockyardItemListItem.GetItem(4)),
						dockyardItemListItem.InitListLayout(4, dockyardItemListItem.GetItem(5)),
						dockyardItemListItem.InitListLayout(5, dockyardItemListItem.GetItem(6))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
	private struct _003CRefreshTexture_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemListItem _003C_003E4__this;

		public int itemId;

		private UUITexture _003Ctexture_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemListItem dockyardItemListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Ctexture_003E5__2 = dockyardItemListItem.GetTexture(7);
					((UUIItem)_003Ctexture_003E5__2).SetWidth(dockyardItemListItem.TempLayout.Width);
					((UUIItem)_003Ctexture_003E5__2).SetHeight(dockyardItemListItem.TempLayout.Height);
					((UUIItem)_003Ctexture_003E5__2).SetUIActive(false);
					Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(itemId);
					FishingItem value = fishingItemConfig.Value;
					UniTask val = dockyardItemListItem.SetTextureAsync(value.Pic, _003Ctexture_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTexture_003Ed__21>(ref val2, ref this);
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
				((UUIItem)_003Ctexture_003E5__2).SetUIActive(true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctexture_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctexture_003E5__2 = null;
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

	private const int MOVE_DISTANCE = 50;

	protected DockyardItemBlockOriginalData ItemData;

	protected DockyardItemListPanelModel ParentModel;

	protected Dictionary<int, ListLayout> ListLayoutMap = new Dictionary<int, ListLayout>();

	private UUIItem TempLayout;

	private double MoveDistance;

	private readonly Vector LastPosition = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector CurrentPosition = Vector.Create(0.0, 0.0, 0.0);

	private bool IsCanDrag;

	private UUIExtendToggle ExtendToggle;

	public bool NeedInteract = true;

	protected override void OnRegisterComponent()
	{
		ParentModel = OpenParam as DockyardItemListPanelModel;
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void InitDrag()
	{
		ExtendToggle = GetExtendToggle(0);
		if (!NeedInteract)
		{
			((UUISelectableComponent)ExtendToggle).SetSelfInteractive(false);
			((UUISelectableComponent)ExtendToggle).SetCanClickWhenDisable(false);
			return;
		}
		ExtendToggle.OnPointDownCallBack.Bind((Action<EToggleState>)OnPointerDown);
		ExtendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		ExtendToggle.OnStateChange.Add((Action<EToggleState>)OnPointerClick);
		ExtendToggle.OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnDragBegin);
		ExtendToggle.OnPointerDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnDrag);
	}

	[AsyncStateMachine(typeof(_003CInitListLayout_003Ed__14))]
	private UniTask InitListLayout(int tag, UUIItem layoutItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitListLayout_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tag = tag;
		obj.layoutItem = layoutItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitListLayout_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDelegateItem(int itemId)
	{
		bool uIActive = FishingQuestModel.Instance.IsUnDeliverableByItemId(itemId);
		GetItem(8).SetUIActive(uIActive);
	}

	private void SetToggleState(bool isActive)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isActive ? 1 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.FishingBackpackDeliverableRefresh, (Action)RefreshCurrentDelegateItem);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.FishingBackpackDeliverableRefresh, (Action)RefreshCurrentDelegateItem);
	}

	private void HideListLayout()
	{
		foreach (ListLayout value in ListLayoutMap.Values)
		{
			value.GetRootItem().SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTexture_003Ed__21))]
	private UniTask RefreshTexture(int itemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTexture_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTexture_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowListLayout(List<List<int>> dataDoublyList, int qualityId)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		int count = dataDoublyList[0].Count;
		Log.Instance.Info((ELogModule)256, (ELogAuthor)10, "列表格子显示长度", new ReadOnlySpan<(string, object)>(("tag", (object)count)));
		int key = Math.Max(count, 3);
		ListLayout listLayout = ListLayoutMap[key];
		TempLayout = listLayout.GetRootItem();
		TempLayout.SetUIActive(true);
		listLayout.RefreshAsync(dataDoublyList, qualityId);
	}

	private void RefreshCup(int cup, int itemId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FishingItem value = FishingConfig.Instance.GetFishingItemConfig(itemId).Value;
		bool flag = value.Type == 1;
		UUITexture texture = GetTexture(1);
		string texturePathByCup = DockyardPanelUtil.GetTexturePathByCup(cup);
		bool flag2 = !StringUtils.IsBlank(texturePathByCup) & flag;
		((UUIItem)texture).SetUIActive(flag2);
		if (flag2)
		{
			SetTextureByPath(texturePathByCup, texture);
		}
	}

	private void RefreshPrice(int price)
	{
		GetText(2).SetText(price.ToString(), true);
	}

	private void OnPointerClick(EToggleState state)
	{
		ParentModel?.DragClick(ItemData);
	}

	private void OnPointerDown(EToggleState state)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		if (pointerEventData != null)
		{
			MoveDistance = 0.0;
			Vector lastPosition = LastPosition;
			FVector pointerPosition = pointerEventData.pointerPosition;
			FVectorDouble val = FVectorDouble.op_Implicit(ref pointerPosition);
			lastPosition.DeepCopy(ref val);
			IsCanDrag = true;
		}
	}

	private bool CanExecuteChange()
	{
		if (ParentModel != null)
		{
			return ParentModel.InSelectedBlockId != ItemData.IncId;
		}
		return true;
	}

	private bool OnDragBegin(ULGUIPointerEventData eventData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Vector currentPosition = CurrentPosition;
		FVector pointerPosition = eventData.pointerPosition;
		FVectorDouble val = FVectorDouble.op_Implicit(ref pointerPosition);
		currentPosition.DeepCopy(ref val);
		double angleByVector2D = MathUtils.Instance.GetAngleByVector2D((IVector)(object)CurrentPosition.SubtractionEqual(LastPosition));
		if (Math.Abs(angleByVector2D) < 45.0 || Math.Abs(angleByVector2D) > 135.0)
		{
			return false;
		}
		IsCanDrag = false;
		return true;
	}

	private void RefreshCurrentDelegateItem()
	{
		if (ItemData != null)
		{
			RefreshDelegateItem(ItemData.ItemId);
		}
	}

	private bool OnDrag(ULGUIPointerEventData eventData)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsCanDrag)
		{
			return true;
		}
		Vector currentPosition = CurrentPosition;
		FVector pointerPosition = eventData.pointerPosition;
		FVectorDouble val = FVectorDouble.op_Implicit(ref pointerPosition);
		currentPosition.DeepCopy(ref val);
		double num = CurrentPosition.X - LastPosition.X;
		MoveDistance += num;
		LastPosition.DeepCopy(CurrentPosition);
		if (Math.Abs(MoveDistance) > 50.0)
		{
			ParentModel?.DragBegin(ItemData);
			IsCanDrag = false;
		}
		return true;
	}

	public override void Refresh(DockyardItemBlockOriginalData data, bool isSelected, int gridIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		HideListLayout();
		ItemData = data;
		RefreshRedDot();
		RefreshPrice(data.Price);
		RefreshCup(data.Cup, data.ItemId);
		ShowListLayout(data.ValidDoublyList, data.Quality);
		RefreshTexture(data.ItemId);
		RefreshDelegateItem(data.ItemId);
		RefreshToggleState();
	}

	public void RefreshRedDot()
	{
		bool flag = DockyardModel.Instance.CheckListItemReadFlag(ItemData.ItemId);
		GetItem(3).SetUIActive(!flag);
	}

	public void RefreshToggleState()
	{
		if (ParentModel != null)
		{
			bool toggleState = ParentModel.InSelectedBlockId == ItemData.IncId;
			SetToggleState(toggleState);
		}
		else
		{
			SetToggleState(isActive: false);
		}
	}

	public override object GetKey(DockyardItemBlockOriginalData data, int displayIndex)
	{
		return ItemData;
	}
}
