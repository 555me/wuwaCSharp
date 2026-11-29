using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorPhantomExhibitIconItem : LoopScrollSmallItemGrid<SpringManorPhantomDisplayItem>
{
	private int PhantomId;

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		SetSelected(bSelected: false);
	}

	protected override void OnRefresh(SpringManorPhantomDisplayItem data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(SpringManorPhantomDisplayItem data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		PhantomId = data.PhantomId;
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(PhantomId);
		if (phantomItemById.HasValue)
		{
			CalabashConfig instance = CalabashConfig.Instance;
			PhantomItem value = phantomItemById.Value;
			if (instance.GetCalabashDevelopRewardByMonsterId(value.MonsterId).HasValue)
			{
				PhantomSmallItemGrid parameters = new PhantomSmallItemGrid
				{
					Data = data,
					ItemConfigId = data.PhantomId,
					IsQualityHidden = true
				};
				Apply(parameters);
			}
		}
	}
}
