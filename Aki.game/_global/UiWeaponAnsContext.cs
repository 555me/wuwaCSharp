using System;
using System.Runtime.CompilerServices;
using UnrealEngine;

public class UiWeaponAnsContext : UiAnsContextBase
{
	public int Index { get; }

	public bool ShowMaterialController { get; }

	public bool HideEffect { get; }

	public Nullable Transform { get; }

	public FName HangSocketName
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public UiWeaponAnsContext(int index, bool showMaterialController, bool hideEffect, Nullable transform, FName hangSocketName)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Index = index;
		ShowMaterialController = showMaterialController;
		HideEffect = hideEffect;
		Transform = transform;
		HangSocketName = hangSocketName;
	}

	public override bool IsEqual(UiAnsContextBase inAnsContext)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (inAnsContext is UiWeaponAnsContext uiWeaponAnsContext)
		{
			if (Index == uiWeaponAnsContext.Index)
			{
				return HangSocketName == uiWeaponAnsContext.HangSocketName;
			}
			return false;
		}
		return false;
	}
}
