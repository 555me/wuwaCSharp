using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Base;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapQuickNavigateComponent : MapComponent
{
	public override EMapComponent ComponentType => EMapComponent.WorldMapQuickNavigate;

	public WorldMapQuickNavigateComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent)
		: base(parent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override void OnEnable()
	{
		EventSystem.Instance.Add(EEventName.WorldMapNavigate, (Delegate)new Action<NavigateMark>(EventWorldMapNavigate));
	}

	protected override void OnDisable()
	{
		EventSystem.Instance.Remove(EEventName.WorldMapNavigate, (Delegate)new Action<NavigateMark>(EventWorldMapNavigate));
	}

	private void EventWorldMapNavigate(NavigateMark navigate)
	{
		NavigateTo(navigate.MarkId, navigate.MarkType, navigate.Focal == true, navigate.FocusTween ?? true, navigate.NeedTempShow == true);
	}

	public bool NavigateTo(int markId, EMarkType markType, bool focal = false, bool focusTween = true, bool needTempShow = false)
	{
		WorldMapChangeMapDiffParams navigateMarkIsNeedChangeMap = GetNavigateMarkIsNeedChangeMap(markId, markType);
		if (navigateMarkIsNeedChangeMap.MapId.HasValue)
		{
			EventSystem.Instance.Emit(EEventName.ChangeWorldMap, new WorldMapChangeMapParams
			{
				MarkId = markId,
				MarkType = markType,
				MapId = navigateMarkIsNeedChangeMap.MapId.Value,
				Focal = focal,
				FocusTween = focusTween,
				Gravity = navigateMarkIsNeedChangeMap.Gravity,
				NeedTempShow = needTempShow
			});
			return true;
		}
		EventSystem.Instance.Emit(EEventName.WorldMapFocalMarkItem, markId, markType, focal, focusTween, (bool?)needTempShow);
		return false;
	}

	public WorldMapChangeMapDiffParams GetNavigateMarkIsNeedChangeMap(int markId, EMarkType markType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		BaseMap map = (Parent.AsT3 as WorldMapUiEntity).Map;
		MarkItem markItem = map.GetMarkItem(markType, markId);
		MapModel instance = MapModel.Instance;
		int dungeonMapConfigId = instance.GetDungeonMapConfigId(markItem?.MapId ?? instance.GetMarkMapConfigId(markId, markType));
		EMapGravityDirection value = markItem?.Gravity ?? instance.GetMarkMapGravity(markId, markType);
		int? num = ((dungeonMapConfigId != map.MapId) ? new int?(dungeonMapConfigId) : ((int?)null));
		value = WorldMapModel.Instance.GetFinalWorldMapGravity(num ?? map.MapId, value);
		EMapGravityDirection? eMapGravityDirection = ((value != map.MapGravity) ? new EMapGravityDirection?(value) : ((EMapGravityDirection?)null));
		if (eMapGravityDirection.HasValue)
		{
			return new WorldMapChangeMapDiffParams
			{
				MapId = (num ?? map.MapId),
				Gravity = eMapGravityDirection.Value
			};
		}
		return new WorldMapChangeMapDiffParams
		{
			MapId = num
		};
	}
}
