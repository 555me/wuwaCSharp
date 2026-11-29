using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.VillageInfr;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class VillageInfrTreeMarkItem : ConfigMarkItem
{
	public override string IconPath
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			MapMark value;
			if (!IsLocked)
			{
				value = MarkConfig.Value;
				return value.UnlockMarkPic;
			}
			value = MarkConfig.Value;
			return value.LockMarkPic;
		}
		set
		{
		}
	}

	public VillageInfrTreeMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override VillageInfrTreeMarkItemView CreateView()
	{
		return new VillageInfrTreeMarkItemView(this);
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.VillageInfrTreeMarkItemView;
	}

	protected override bool IsGamePlayFinishRaw()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		Nullable treeConfigByMarkId = VillageInfrConfig.Instance.GetTreeConfigByMarkId(MarkId);
		VillageInfrModel instance = VillageInfrModel.Instance;
		InfrV2TreeBuild value = treeConfigByMarkId.Value;
		IVillageInfrTreeData? treeData = instance.GetTreeData(value.Id);
		if (treeData == null)
		{
			return false;
		}
		return (int)treeData.Status == 2;
	}
}
