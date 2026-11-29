using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

namespace CSharpScript.Game.Module.Skin.Role.Item;

public class RoleSkinItem : AutoAttachItem<RoleSkinData>, IStaticVariableResetter
{
	private enum EComponent
	{
		Button,
		QualityTextureBg,
		RoleTexture,
		QualityTexture,
		WeaponRootItem,
		WeaponTexture,
		WearItem,
		LockItem,
		MaskLeft,
		MaskRight,
		WeaponQualityTexture,
		TextureMask,
		TextureRoleSelect,
		EffectBItem,
		EffectAItem,
		NewItem
	}

	public Action<int>? ButtonFunction;

	public static UCurveFloat? OffsetCurve;

	public static UCurveFloat? ScaleCurve;

	public static UCurveFloat? AlphaCurve;

	private const float INDEXQUARTER = 0.25f;

	private const float INDEXHALF = 0.5f;

	private const float INDEXTHREEQUARTER = 0.75f;

	private const int MAXHIERARCHYINDEX = 2;

	private const int MINHIERARCHYINDEX = 1;

	static RoleSkinItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		OffsetCurve = null;
		ScaleCurve = null;
		AlphaCurve = null;
	}

	public static void ResetStaticDefaultValue()
	{
		OffsetCurve = null;
		ScaleCurve = null;
		AlphaCurve = null;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(9, typeof(UUITexture)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnSelectedItem)) };
	}

	protected override void OnRefreshItem(RoleSkinData data)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		SetTextureByPath(data.GetBuyPreviewRoleQualityBgPath(), GetTexture(1));
		SetTextureByPath(data.GetBuyPreviewRoleCardPath(), GetTexture(2));
		bool flag = data.GetSuitWeaponSkinId() > 0;
		if (flag)
		{
			string suitWeaponPreviewTexturePath = data.GetSuitWeaponPreviewTexturePath();
			SetTextureByPath(suitWeaponPreviewTexturePath, GetTexture(5));
			((UUIItem)GetTexture(5)).SetUIActive(true);
			string suitWeaponQualityBgPath = data.GetSuitWeaponQualityBgPath();
			SetTextureByPath(suitWeaponQualityBgPath, GetTexture(4));
			GetItem(4).SetUIActive(true);
			RoleSkin roleSkinConfig = data.GetRoleSkinConfig();
			FColor color = FColor.FromHex(roleSkinConfig.SuitWeaponSkinColor);
			((UUIItem)GetTexture(10)).SetColor(color);
		}
		else
		{
			((UUIItem)GetTexture(5)).SetUIActive(false);
			GetItem(4).SetUIActive(false);
		}
		GetItem(15).SetUIActive(data.GetHasNewFlag());
		GetItem(6).SetUIActive(data.IsWear());
		GetItem(7).SetUIActive(data.IsLocked());
		RefreshEffectItem(flag);
	}

	private void RefreshEffectItem(bool hasSuit)
	{
		GetItem(14).SetUIActive(hasSuit);
		GetItem(13).SetUIActive(hasSuit);
	}

	public override void OnSelect()
	{
		OnSelectedItem();
		GetItem(12).SetUIActive(true);
		GetItem(11).SetUIActive(false);
		GetItem(15).SetUIActive(false);
	}

	protected override void OnUnSelect()
	{
		GetItem(12).SetUIActive(false);
		GetItem(11).SetUIActive(true);
	}

	private void OnSelectedItem()
	{
		ButtonFunction?.Invoke(CurrentShowItemIndex);
	}

	protected override void OnMoveItem()
	{
		float currentMovePercentage = GetCurrentMovePercentage();
		RefreshScaleByCurve(currentMovePercentage);
		RefreshAlphaByCurve(currentMovePercentage);
		RefreshOffset(currentMovePercentage);
		RefreshHierarchyIndex(currentMovePercentage);
	}

	private void RefreshScaleByCurve(float percentage)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		float floatValue = ScaleCurve.GetFloatValue(percentage);
		FVector uIItemScale = new FVector(floatValue, floatValue, floatValue);
		RootItem.SetUIItemScale(uIItemScale);
	}

	private void RefreshAlphaByCurve(float percentage)
	{
		float floatValue = AlphaCurve.GetFloatValue(percentage);
		RootItem.SetUIItemAlpha(floatValue);
	}

	private void RefreshOffset(float percentage)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		float floatValue = OffsetCurve.GetFloatValue(percentage);
		if (percentage > 0.5f)
		{
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetAnchorOffsetX(-1f * floatValue);
			}
		}
		else
		{
			UUIButtonComponent? button2 = GetButton(0);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetAnchorOffsetX(floatValue);
			}
		}
	}

	private void RefreshHierarchyIndex(float percentage)
	{
		int num = 2;
		if (percentage <= 0.25f)
		{
			num = 1;
		}
		else if (percentage >= 0.75f)
		{
			num = 1;
		}
		if (RootItem.GetHierarchyIndex() != num)
		{
			RootItem.SetHierarchyIndex(num);
		}
	}

	public RoleSkinItem()
		: base((AActor?)null)
	{
	}
}
