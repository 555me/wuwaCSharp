namespace CSharpScript.Game.Module.WorldMap.ViewComponent.SteamingLoad;

public interface IWorldMapStreamingObject
{
	bool IsStreaming { get; set; }

	bool IsVisible { get; set; }

	void OnLoad();

	void OnUnload();

	Vector2D GetPreloadThreshold();

	Vector GetUiPosition();
}
