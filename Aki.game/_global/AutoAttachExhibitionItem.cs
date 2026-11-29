using UnrealEngine;

public class AutoAttachExhibitionItem
{
	protected bool SelectState;

	protected EAutoAttachExhibitionViewDirection? CurrentDirection;

	protected int Index;

	public Number InitGap = Number.op_Implicit(0);

	protected int ShowItemNum;

	protected int DataLength;

	protected bool DragState;

	protected readonly UUIItem Actor;

	protected readonly Number FullSizeX;

	protected readonly Number FullSizeY;

	public AutoAttachExhibitionView? ExhibitionView;

	private AutoAttachExhibitionItemAbstract? ViewItem;

	public int ShowItemIndex;

	public AutoAttachExhibitionItem(AActor actor, int index, int showNum)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		Actor = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
		FullSizeX = Number.op_Implicit(Actor.GetWidth());
		FullSizeY = Number.op_Implicit(Actor.GetHeight());
		Index = index;
		ShowItemNum = showNum;
	}

	public void SetViewItem(AutoAttachExhibitionItemAbstract view)
	{
		ViewItem = view;
		ViewItem.SetAttachItem(this);
	}

	public void SetActive(bool state)
	{
		Actor.SetUIActive(state);
	}

	public void Init(AutoAttachExhibitionView exhibitionView)
	{
		ExhibitionView = exhibitionView;
		CurrentDirection = exhibitionView.Direction;
		DataLength = exhibitionView.GetDataLength();
		OnInit();
		SelectState = false;
		OnUnSelect();
	}

	public void ForceUnSelectItem()
	{
		SelectState = false;
		OnUnSelect();
	}

	protected virtual void OnInit()
	{
	}

	public void OnControllerDragStart()
	{
		DragState = true;
	}

	public void MoveItem(Number offset)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		OnMoveItem(offset);
		ViewItem.OnMoveItem(Number.op_Implicit(offset));
	}

	protected virtual void OnMoveItem(Number vectorX)
	{
	}

	protected void OnMoveFromRightToLeft()
	{
		ViewItem.OnChangeDirection(1);
	}

	protected void OnMoveFromLeftToRight()
	{
		ViewItem.OnChangeDirection(-1);
	}

	protected void OnMoveFromDownToUp()
	{
		ViewItem.OnChangeDirection(1);
	}

	protected void OnMoveFromUpToDown()
	{
		ViewItem.OnChangeDirection(-1);
	}

	public void RefreshItem()
	{
		ViewItem.SetShowItemIndex(ShowItemIndex);
		ViewItem.RefreshItem(ShowItemIndex);
	}

	public void SetData(object param)
	{
		ViewItem.SetData(param);
	}

	public void OnControllerDragEnd()
	{
		DragState = false;
	}

	public Number GetItemPositionX()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return Number.op_Implicit(Actor.GetAnchorOffsetX());
	}

	public Number GetItemPositionY()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return Number.op_Implicit(Actor.GetAnchorOffsetY());
	}

	public bool GetSelectState()
	{
		return SelectState;
	}

	public void Select()
	{
		if (!SelectState)
		{
			SelectState = true;
			ExhibitionView.SelectedIndex = ShowItemIndex;
			OnSelect();
		}
	}

	protected virtual void OnSelect()
	{
		ViewItem.OnSelect();
	}

	public void UnSelect()
	{
		if (SelectState)
		{
			SelectState = false;
			OnUnSelect();
		}
	}

	protected virtual void OnUnSelect()
	{
		ViewItem.OnUnSelect();
	}

	public void Clear()
	{
		ViewItem.Clear();
	}
}
