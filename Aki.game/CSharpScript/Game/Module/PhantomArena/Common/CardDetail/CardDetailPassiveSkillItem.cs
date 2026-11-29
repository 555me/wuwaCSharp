using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailPassiveSkillItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int DescText = 0;

		public const int ConditionItem = 1;

		public const int ConditionText = 2;

		public const int ProgressText = 3;

		public const int ProgressIcon = 4;

		public const int TitleText = 5;

		public const int EffectCountItem = 6;

		public const int EffectCountText = 7;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText))
		};
	}

	private void RefreshCondition(ICardDetailConditionOutData outData)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (outData == null || StringUtils.IsBlank(outData.ConditionDesc))
		{
			GetItem(1).SetUIActive(false);
			return;
		}
		GetItem(1).SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), outData.ConditionDesc, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { outData.CurrentProgress, outData.MaxProgress }));
		UUIText text = GetText(5);
		if (!StringUtils.IsBlank(outData.Title))
		{
			LguiUtil.Instance.SetLocalTextNew(text, outData.Title);
		}
		bool valueOrDefault = outData.TitleChangeColor == true;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(valueOrDefault, ref val);
	}

	private void RefreshProgress(ICardDetailConditionOutData outData)
	{
		UUIText text = GetText(3);
		if (outData == null || outData.MaxProgress == 0)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		if (!StringUtils.IsBlank(outData.Icon))
		{
			SetSpriteByPath(outData.Icon, GetSprite(4), setSize: true);
		}
		string textStringId = ((outData.CurrentProgress >= outData.MaxProgress) ? "PhantomBattle_1163" : "PhantomBattle_1162");
		LguiUtil.Instance.SetLocalTextNew(text, textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { outData.CurrentProgress, outData.MaxProgress }));
	}

	private void RefreshInData(ICardDetailConditionInData data)
	{
		if (data != null)
		{
			GetItem(1).SetUIActive(false);
			((UUIItem)GetSprite(4)).SetUIActive(false);
			((UUIItem)GetText(3)).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), data.TextArg.TextKey, data.TextArg.Params);
		}
	}

	private void RefreshOutData(ICardDetailConditionOutData outData)
	{
		RefreshCondition(outData);
		RefreshProgress(outData);
	}

	private void RefreshEffectCount(ICardDetailEffectCountData effectCountData)
	{
		GetItem(6).SetUIActive(effectCountData != null);
		if (effectCountData != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "PhantomBattle_1161", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { effectCountData.CurrentEffectCount, effectCountData.TotalEffectCount }));
		}
	}

	public void Refresh(ICardDetailPassiveSkillData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Desc, data.Params.ToArray());
		RefreshOutData(data.FieldData?.OutData);
		RefreshInData(data.FieldData?.InData);
		RefreshEffectCount(data.EffectCountData);
	}
}
