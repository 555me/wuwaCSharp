using CSharpScript.Game.Module.Map.Mark;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;

public class MarkVerticalPointerComponent : MarkPanelBase
{
	private EVerticalPointerType PointerType;

	protected override void OnBeforeShow()
	{
		UpdatePointerType();
	}

	public void SetPointerType(EVerticalPointerType type)
	{
		PointerType = type;
		if (IsShowOrShowing)
		{
			UpdatePointerType();
		}
	}

	private void UpdatePointerType()
	{
		switch (PointerType)
		{
		case EVerticalPointerType.None:
			HideSelf();
			break;
		case EVerticalPointerType.Up:
			ShowUp();
			break;
		case EVerticalPointerType.Down:
			ShowDown();
			break;
		}
	}

	public void ShowUp()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			FRotator val = new FRotator(0f, 0f, 0f);
			rootItem2.SetUIRelativeRotation(ref val);
		}
	}

	public void ShowDown()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			FRotator val = new FRotator(0f, 0f, 180f);
			rootItem2.SetUIRelativeRotation(ref val);
		}
	}

	public void HideSelf()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
	}
}
