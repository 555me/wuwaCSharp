using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class GreatSwordChallengeMarkItem : ConfigMarkItem
{
	public GreatSwordChallengeMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.GreatSwordChallengeMarkItemView;
	}

	protected override GreatSwordChallengeMarkItemView CreateView()
	{
		return new GreatSwordChallengeMarkItemView(this);
	}

	protected override void InitIcon()
	{
		UpdateIconPath();
	}

	public override void UpdateIconPath()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable markConfig = MarkConfig;
		object obj;
		if (!markConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MapMark valueOrDefault = markConfig.GetValueOrDefault();
			obj = valueOrDefault.UnlockMarkPic;
		}
		if (obj == null)
		{
			obj = "";
		}
		IconPath = (string)obj;
	}
}
