using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class EnrichmentCollectProductItem : ServerMarkItem
{
	public override EMarkType MarkType => EMarkType.EnrichmentCollectProduct;

	public EnrichmentCollectProductItem(DynamicMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
		: base(markPointInfo, parent, mapType, markScale)
	{
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.EnrichmentCollectProductItemView;
	}

	protected override CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView CreateView()
	{
		return new EnrichmentCollectProductItemView(this);
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		DynamicMarkCreateInfo serverMarkInfo = ServerMarkInfo;
		SetTrackData(serverMarkInfo.TrackTarget);
		int configId = 6;
		SetConfigId(configId);
		UpdateVisibleRelativeState();
	}

	public void SetConfigId(int configId)
	{
		OnSetConfigId(configId);
	}

	public void OnSetConfigId(int configId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MapConfig.Instance.GetConfigMark(configId).Value;
		OnAfterSetConfigId(new MarkItemData
		{
			ShowRange = value.ShowRange(),
			MarkPic = value.UnlockMarkPic,
			ShowPriority = value.ShowPriority,
			Scale = value.Scale,
			CornerScale = value.CornerScale
		});
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}
}
