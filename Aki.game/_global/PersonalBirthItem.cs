using System;
using System.Collections.Generic;
using UnrealEngine;

public class PersonalBirthItem(AActor uiActor) : AutoAttachExhibitionItemAbstract(uiActor)
{
	public List<int>? Dates;

	private FVector Scale = new FVector(0f, 0f, 0f);

	private int? Num;

	private Action<int>? OnSelectedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnBeforeDestroy()
	{
		Num = null;
	}

	public void RefreshItem()
	{
		Num = Dates[GetShowItemIndex()];
		GetText(0).SetText(Num.ToString(), true);
	}

	public override void SetData(object dates)
	{
		Dates = (List<int>)dates;
	}

	public override void OnMoveItem(float vector)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		float height = GetAttachItem().ExhibitionView.ItemActor.GetHeight();
		float num = Math.Abs(GetRootItem().GetAnchorOffsetY()) / (height / 2f);
		double num2 = MathUtils.Instance.Lerp(1.0, 0.5, (double)num);
		Scale.X = 1f;
		Scale.Y = 1f;
		Scale.Z = 1f;
		RootItem.SetUIItemScale(Scale);
		((UUIItem)GetText(0)).SetAlpha((float)num2);
	}

	public void BindOnSelected(Action<int> onSelected)
	{
		OnSelectedCallback = onSelected;
	}

	public override void OnSelect()
	{
		if (OnSelectedCallback != null)
		{
			OnSelectedCallback(Num.Value);
		}
	}
}
