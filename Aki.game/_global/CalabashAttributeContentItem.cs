using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class CalabashAttributeContentItem : GridProxyAbstract<CalabashAttributeContentData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(CalabashAttributeContentData data, bool isSelected, int gridIndex)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (data.Type == ECalabashLevelSubShowType.UpgradeTarget)
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(0), data.StringKey);
			if (data.StringValue != null)
			{
				LguiUtil.Instance.TrySetLocalTextNew(GetText(1), data.StringValue.TextKey, data.StringValue.Params);
			}
		}
		else if (data.Type == ECalabashLevelSubShowType.UpgradeQuality)
		{
			int key = data.Key;
			int value = data.Value;
			Nullable qualityConfig = ItemConfig.Instance.GetQualityConfig(key);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			object textStringId;
			QualityInfo val;
			if (!qualityConfig.HasValue)
			{
				textStringId = null;
			}
			else
			{
				val = qualityConfig.GetValueOrDefault();
				textStringId = val.Name;
			}
			instance.TrySetLocalTextNew(text, (string?)textStringId);
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				val = qualityConfig.Value;
				((UUIItem)text2).SetColor(FColor.FromHex(val.DropColor));
			}
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				text3.SetText(StringUtils.Format("{0}%", new string[1] { value.ToString() }), true);
			}
			UUIText? text4 = GetText(1);
			if (text4 != null)
			{
				val = qualityConfig.Value;
				((UUIItem)text4).SetColor(FColor.FromHex(val.DropColor));
			}
		}
	}
}
