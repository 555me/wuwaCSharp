using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.Item;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeCircleItem : AutoAttachItem<IBaseItemData>
{
	private class EComponentDefine
	{
		public const int LineSprite = 0;

		public const int Toggle = 1;

		public const int QualitySprite = 2;

		public const int ItemTexture = 3;

		public const int LockItem = 4;

		public const int NumberText = 5;
	}

	public Action<IBaseItemData?, EComposeListType, bool?>? ButtonFunction;

	public Func<bool>? CheckToggleCanClick;

	private IBaseItemData? CurrentData;

	public UCurveFloat? ItemCurve;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(SelectedItem));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)CheckCanClick);
		}
	}

	protected override void OnMoveItem()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		float currentMovePercentage = GetCurrentMovePercentage();
		float floatValue = ItemCurve.GetFloatValue(currentMovePercentage);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIItemScale(new FVector(floatValue, floatValue, 1f));
		}
	}

	protected override void OnRefreshItem(IBaseItemData? data)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		if (data == null)
		{
			return;
		}
		int? num;
		if (data.MainType != EComposeListType.Exchange)
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
			if (!synthesisFormulaById.HasValue)
			{
				num = null;
			}
			else
			{
				SynthesisFormula valueOrDefault = synthesisFormulaById.GetValueOrDefault();
				num = valueOrDefault.ItemId;
			}
		}
		else
		{
			num = data.ConfigId;
		}
		int? num2 = num;
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(num2.Value);
		LguiUtil.Instance.SetLocalText(GetText(5), "ItemTipsHaveNum", new _003C_003Ez__ReadOnlySingleElementList<object>(commonItemCount));
		Nullable config = ItemConfig.Instance.GetConfig(num2.Value);
		if (!config.HasValue)
		{
			return;
		}
		ItemInfo value = config.Value;
		SetTextureByPath(value.Icon, GetTexture(3));
		ItemConfig instance = ItemConfig.Instance;
		value = config.Value;
		Nullable qualityConfig = instance.GetQualityConfig(value.QualityId);
		if (!qualityConfig.HasValue)
		{
			return;
		}
		QualityInfo value2 = qualityConfig.Value;
		SetSpriteByPath(value2.ComposeQualityBg, GetSprite(2), setSize: false);
		List<IBaseItemData> sameGroupItem = ComposeModel.Instance.GetSameGroupItem(CurrentData);
		if (CurrentData?.ConfigId == sameGroupItem[0].ConfigId)
		{
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		if (data.IsUnlock <= 0)
		{
			GetItem(4).SetUIActive(true);
		}
	}

	public override void OnSelect()
	{
		ButtonFunction?.Invoke(CurrentData, CurrentData.MainType, null);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	private void SelectedItem(EToggleState toggleState)
	{
		ButtonFunction?.Invoke(CurrentData, CurrentData.MainType, true);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	protected override void OnUnSelect()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	private bool CheckCanClick()
	{
		if (CheckToggleCanClick != null)
		{
			return CheckToggleCanClick();
		}
		return true;
	}

	public ComposeCircleItem()
		: base((AActor?)null)
	{
	}
}
