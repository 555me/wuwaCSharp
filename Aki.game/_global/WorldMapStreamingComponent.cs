using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Map.Base;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Module.WorldMap.ViewComponent.SteamingLoad;

public class WorldMapStreamingComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent) : MapComponent(parent)
{
	private readonly HashSet<IWorldMapStreamingObject> StreamingObjectSet = new HashSet<IWorldMapStreamingObject>();

	private readonly Dictionary<IWorldMapStreamingObject, bool> StreamingStateMap = new Dictionary<IWorldMapStreamingObject, bool>();

	private readonly Vector2D ObjectPositionInMapViewportTemp = Vector2D.Create();

	private readonly Vector2D MapUiPositionCache = Vector2D.Create();

	private readonly Vector2D OutOfViewPortSizeCache = Vector2D.Create();

	private float MapScaleCache = 1f;

	public override EMapComponent ComponentType => EMapComponent.WorldMapStreaming;

	private WorldMapUiEntity? WorldMapUiComponent
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (!(Parent.AsT3 is WorldMapUiEntity result))
			{
				LogError((ELogAuthor)64, "[地图系统]->二级界面组件没有附加到容器下！", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return result;
		}
	}

	protected override void OnUpdate()
	{
		RefreshViewportCache();
		foreach (IWorldMapStreamingObject item in StreamingObjectSet)
		{
			HandleStreamingUpdate(item);
		}
	}

	public void RefreshViewportCache()
	{
		WorldMapUiEntity? worldMapUiComponent = WorldMapUiComponent;
		Vector2D mapUiPosition = worldMapUiComponent.MoveComponent.MapUiPosition;
		Vector2D outOfViewPortSize = worldMapUiComponent.OutOfViewPortSize;
		MapUiPositionCache.Set(mapUiPosition.X, mapUiPosition.Y);
		OutOfViewPortSizeCache.Set(outOfViewPortSize.X, outOfViewPortSize.Y);
		MapScaleCache = WorldMapModel.Instance.MapScale;
	}

	protected override void OnRemove()
	{
		StreamingObjectSet.Clear();
		StreamingStateMap.Clear();
	}

	public void Bind(IWorldMapStreamingObject obj)
	{
		StreamingObjectSet.Add(obj);
	}

	public void Unbind(IWorldMapStreamingObject obj)
	{
		StreamingObjectSet.Remove(obj);
		StreamingStateMap.Remove(obj);
	}

	public void BindAll(IReadOnlyList<IWorldMapStreamingObject> objList)
	{
		foreach (IWorldMapStreamingObject obj in objList)
		{
			Bind(obj);
		}
	}

	public bool HandleStreamingUpdate(IWorldMapStreamingObject obj)
	{
		bool flag = IsInStreamingRange(obj);
		bool? flag2 = (StreamingStateMap.TryGetValue(obj, out var value) ? new bool?(value) : ((bool?)null));
		if (!flag2.HasValue || flag != flag2.Value)
		{
			StreamingStateMap[obj] = flag;
			obj.IsVisible = flag;
			if (flag)
			{
				obj.OnLoad();
			}
			else
			{
				obj.OnUnload();
			}
		}
		return flag;
	}

	public bool IsInStreamingRange(IWorldMapStreamingObject obj)
	{
		if (!obj.IsStreaming)
		{
			return true;
		}
		Vector uiPosition = obj.GetUiPosition();
		ObjectPositionInMapViewportTemp.Set(uiPosition.X * (double)MapScaleCache + MapUiPositionCache.X, uiPosition.Y * (double)MapScaleCache + MapUiPositionCache.Y);
		Vector2D preloadThreshold = obj.GetPreloadThreshold();
		if (Math.Abs(ObjectPositionInMapViewportTemp.X) <= OutOfViewPortSizeCache.X + preloadThreshold.X && Math.Abs(ObjectPositionInMapViewportTemp.Y) <= OutOfViewPortSizeCache.Y + preloadThreshold.Y)
		{
			return true;
		}
		return false;
	}
}
