using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class AreaMarkItemView : ConfigMarkItemView
{
	private const int LEVEL_TWO_SIZE = 48;

	private const int LEVEL_TREE_SIZE = 36;

	public AreaMarkItemView(AreaMarkItem holder)
		: base(holder)
	{
	}

	protected override void OnViewRefresh()
	{
		SetNameText();
	}

	public void SetNameText()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigAreaByDeliveryMarkId.GetConfig(Holder.MarkId, true);
		if (!config.HasValue)
		{
			MarkItemNameHandle.SetVisible(active: false);
			return;
		}
		ExploreProgressModel instance = ExploreProgressModel.Instance;
		Area value = config.Value;
		ExploreAreaData exploreAreaData = instance.GetExploreAreaData(value.AreaId);
		MapMark value2 = ((AreaMarkItem)Holder).MarkConfig.Value;
		string markTitle = value2.MarkTitle;
		int value3 = 36;
		string text = "";
		string text2 = "SmallAreaName";
		IReadOnlyList<int> readOnlyList = ConfigCommonParamById.GetIntArrayConfig("MapAreaMarkDisableExploreDungeonList") ?? Array.Empty<int>();
		int[] array = new int[readOnlyList.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = readOnlyList[i];
		}
		value = config.Value;
		if (value.Level == 2)
		{
			value = config.Value;
			if (!value.IsDisableInExplore && Array.IndexOf(array, CreatureModel.Instance.GetInstanceId()) < 0 && WorldMapModel.Instance.AreaMarkProgressVisible)
			{
				string text3 = exploreAreaData?.GetProgress().ToString() ?? "0";
				text = ((exploreAreaData == null || !exploreAreaData.IsReachMaxProgress) ? (text3 + "%") : ("<color=#ffd12f>" + text3 + "%</color>"));
				value3 = 48;
				text2 = "BigAreaName";
			}
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(text2, (string)null);
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(markTitle, (string)null);
		MarkItemNameHandle.SetName(new MarkItemParam
		{
			Txt = StringUtils.Format(localTextNew, new string[2] { localTextNew2, text }),
			FontSize = value3
		});
		MarkItemNameHandle.SetVisible(active: true);
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}
}
