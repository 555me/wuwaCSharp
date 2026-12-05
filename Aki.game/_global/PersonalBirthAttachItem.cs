using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.Personal;
using UnrealEngine;

public class PersonalBirthAttachItem(AActor? uiItem = null) : AutoAttachItem<int>(uiItem)
{
	private FVector Scale = new FVector(0f, 0f, 0f);

	private int? Num = 0;

	private Action<int>? OnSelectedCallback;

	private EBirthDateType DateType;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnBeforeDestroy()
	{
		Num = null;
	}

	protected override void OnRefreshItem(int data)
	{
		Num = data;
		GetText(0).SetText(PersonalConfig.Instance.GetBirthLocalText(data, DateType), true);
	}

	protected override void OnMoveItem()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		float currentMovePercentage = GetCurrentMovePercentage();
		double num = MathUtils.Instance.Lerp(1.0, 0.5, (double)currentMovePercentage);
		Scale.X = 1f;
		Scale.Y = 1f;
		Scale.Z = 1f;
		RootItem.SetUIItemScale(Scale);
		((UUIItem)GetText(0)).SetAlpha((float)num);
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

	protected override void OnUnSelect()
	{
	}

	public void SetDateType(EBirthDateType dateType)
	{
		DateType = dateType;
	}
}
