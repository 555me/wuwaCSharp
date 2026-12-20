using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap.ViewComponent.SteamingLoad;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapTile;

public class MapTileItem : IWorldMapStreamingObject
{
	private readonly IMapTileCreateParam MapTileCreateParam;

	private readonly Vector UiPosition;

	private readonly Vector2D PreloadThreshold;

	private int LoadHandle = -1;

	public static readonly FName HD_TEXTURE_NAME = new FName("HDTexture");

	public static readonly FName HD_SCALAR_NAME = new FName("UseHDPicture");

	public bool IsStreaming { get; set; } = true;

	public bool IsVisible { get; set; }

	public MapTileItem(IMapTileCreateParam param)
	{
		MapTileCreateParam = param;
		UiPosition = Vector.Create(param.AnchorOffset.X, param.AnchorOffset.Y, 0.0);
		UUITextureBase mapTile = param.MapTile;
		PreloadThreshold = Vector2D.Create((double)(((UUIItem)mapTile).GetWidth() * 2f), (double)(((UUIItem)mapTile).GetHeight() * 2f));
	}

	public void OnLoad()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> assetData = MapTileCreateParam.AssetData;
		EMapType mapType = MapTileCreateParam.MapType;
		int x = MapTileCreateParam.TileX;
		int y = MapTileCreateParam.TileY;
		UUITextureBase mapTile = MapTileCreateParam.MapTile;
		FColor fogDefaultColor = MapTileCreateParam.FogDefaultColor;
		int mapId = MapTileCreateParam.MapId;
		if (!string.IsNullOrEmpty(assetData["MapTilePath"]))
		{
			LoadHandle = ResourceSystem.Instance.LoadAsync<UTexture>(assetData["MapTilePath"], (Action<UTexture, string>)OnLoadEnd, 102, "Ui.MapUi");
			if (!Info.Instance.IsPcOrGamepadPlatform() || string.IsNullOrEmpty(assetData["HdMapTilePath"]) || mapType != EMapType.WorldMap)
			{
				return;
			}
			Action<UTexture, string> action = (UTexture? textureObject, string assetPath) =>
			{
				//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
				if (textureObject == null)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
					buffer2[0] = ("MapId", mapId);
					buffer2[1] = ("TileX", x);
					buffer2[2] = ("TileY", y);
					buffer2[3] = ("assetData", assetData);
					instance2.Error((ELogModule)59, (ELogAuthor)87, "[地图系统]->loadHdCallback 高清切块贴图为空", (ReadOnlySpan<(string, object)>)buffer2);
				}
				((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialScalarParameter(HD_SCALAR_NAME, 1f);
				((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialTextureParameter(HD_TEXTURE_NAME, textureObject);
			};
			LoadHandle = ResourceSystem.Instance.LoadAsync<UTexture>(assetData["HdMapTilePath"], action, 102, "Ui.MapUi");
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MapId", mapId);
			buffer[1] = ("TileX", x);
			buffer[2] = ("TileY", y);
			instance.Error((ELogModule)59, (ELogAuthor)64, "[地图系统]->切块贴图为空", (ReadOnlySpan<(string, object)>)buffer);
			mapTile.SetTexture((UTexture)null);
			((UUIItem)mapTile).SetColor(fogDefaultColor);
		}
	}

	public void OnUnload()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUITextureBase mapTile = MapTileCreateParam.MapTile;
		FColor fogDefaultColor = MapTileCreateParam.FogDefaultColor;
		mapTile.SetTexture((UTexture)null);
		((UUIItem)mapTile).SetColor(fogDefaultColor);
	}

	public Vector2D GetPreloadThreshold()
	{
		return PreloadThreshold;
	}

	public Vector GetUiPosition()
	{
		return UiPosition;
	}

	public void ReleaseLoadHandle()
	{
		if (LoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandle);
			LoadHandle = -1;
		}
	}

	private void OnLoadEnd(UTexture textureObject, string assetPath)
	{
		LoadHandle = -1;
		MapTileCreateParam.LoadMapTileCallBack?.Invoke(textureObject);
	}

	static MapTileItem()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
