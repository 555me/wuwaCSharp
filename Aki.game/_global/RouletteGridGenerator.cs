public static class RouletteGridGenerator
{
	public static RouletteGridBase GetGenerator(ERouletteGridType gridType)
	{
		return gridType switch
		{
			ERouletteGridType.Explore => (RouletteGridBase)new RouletteGridExplore(), 
			ERouletteGridType.Function => new RouletteGridFunction(), 
			ERouletteGridType.EquipItem => new RouletteGridEquipItem(), 
			ERouletteGridType.Stunt => new RouletteGridStunt(), 
			_ => new RouletteGridExplore(), 
		};
	}
}
