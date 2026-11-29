using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TrapDefenseMarkView : UiPanelBase
{
	public int MarkId;

	private readonly Vector2D CurrentAnchorOffset = Vector2D.Create(0.0, 0.0);

	protected bool NeedUpdatePositionInner;

	public bool NeedUpdatePosition => NeedUpdatePositionInner;

	public TrapDefenseMarkItem? GetMarkData()
	{
		return TrapDefenseModel.Instance.MapData.GetDynamicMarkInfoByMarkId(MarkId);
	}

	public TrapDefenseMarkView(int markId)
	{
		MarkId = markId;
	}

	public virtual void OnTowerDefenseStepUpdate(ETowerDefenseEventProcessStatus status)
	{
	}

	public virtual void UpdatePosition(float scale, Vector2D centerOffset)
	{
		TrapDefenseMarkItem markData = GetMarkData();
		if (markData == null)
		{
			return;
		}
		Vector uiPosition = markData.UiPosition;
		if (!uiPosition.IsZero())
		{
			Vector2D val = Vector2D.Create(uiPosition.X, uiPosition.Y);
			Vector2D val2 = Vector2D.Create();
			val.Multiply((double)scale, val2).Subtraction(centerOffset, val2);
			SetAnchorOffset(val2);
			if (IsShow)
			{
				GetRootItem().SetAlpha(1f);
			}
		}
	}

	public void SetAnchorOffset(Vector2D value, UUIItem[]? relativeItems = null)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (value.Equals(CurrentAnchorOffset, 9.999999747378752E-05))
		{
			return;
		}
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(value.ToUeVector2D(false));
		}
		if (relativeItems != null)
		{
			for (int i = 0; i < relativeItems.Length; i++)
			{
				relativeItems[i].SetAnchorOffset(value.ToUeVector2D(false));
			}
		}
		CurrentAnchorOffset.Set(value.X, value.Y);
	}
}
