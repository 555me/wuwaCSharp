namespace CSharpScript.Game.Module.WorldMap;

public interface IWorldMapItemVisibleControlInterface
{
	EWorldMapShowMode ShowMode { get; set; }

	void SetWorldMapSelfShow(EWorldMapShowMode showMode);

	void RefreshWorldMapSelfShow(EWorldMapShowMode showMode);
}
