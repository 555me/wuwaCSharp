using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class CaveHoleMarkItem : ConfigMarkItem
{
	public CaveHoleMarkItem(int markId, MapMark config, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, config, parent, mapType, markScale, (config.InstanceDungeonId != 0) ? ETrackSource.Instance : trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override void OnInitialize()
	{
		UpdateMultiMapFloorSelectedState();
		base.OnInitialize();
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.CaveHoleMarkItemView;
	}

	protected override CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView CreateView()
	{
		return new CaveHoleMarkItemView(this);
	}

	public override bool IsMarkDisabled()
	{
		return false;
	}

	public override bool CheckCanShowView()
	{
		bool flag = base.CheckCanShowView();
		if (IsMultiMap())
		{
			int multiMapId = GetMultiMapId();
			Span<int> connectMultiMapIds = GetConnectMultiMapIds();
			bool flag2 = ConnectGround();
			int? worldMapCurrentMultiMapId = WorldMapModel.Instance.WorldMapCurrentMultiMapId;
			bool flag3 = flag2 || multiMapId == worldMapCurrentMultiMapId || connectMultiMapIds.Contains(worldMapCurrentMultiMapId.GetValueOrDefault());
			return flag & flag3;
		}
		return flag;
	}

	protected override void OnUpdate(Vector playerLocation)
	{
		base.OnUpdate(playerLocation);
		if (MapType == EMapType.MiniMap)
		{
			UpdateMultiMapFloorSelectedState();
		}
	}

	public override bool GetIsSelectThisFloor()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (IsMultiMap())
		{
			int multiMapId = GetMultiMapId();
			MapMark value = MarkConfig.Value;
			int multiMapFloorId = value.MultiMapFloorId;
			if (MapType == EMapType.MiniMap)
			{
				if (InMultiMapArea(multiMapId))
				{
					return true;
				}
				return InMultiMapArea(multiMapFloorId);
			}
			int? worldMapCurrentMultiMapId = WorldMapModel.Instance.WorldMapCurrentMultiMapId;
			if (worldMapCurrentMultiMapId != multiMapId)
			{
				return worldMapCurrentMultiMapId == multiMapFloorId;
			}
			return true;
		}
		return LocateInGround();
	}

	private void UpdateMultiMapFloorSelectedState()
	{
		bool isSelectThisFloor = IsSelectThisFloor;
		IsSelectThisFloor = GetIsSelectThisFloor();
		if (isSelectThisFloor != IsSelectThisFloor)
		{
			UpdateViewIcon();
		}
	}
}
