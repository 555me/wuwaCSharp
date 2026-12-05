using System;

public class CommonIntensifyPropExpData
{
	public int CurrentLevel;

	public int CurrentMaxLevel;

	public int CurrentExp;

	public Func<int, int>? MaxExpFunction;

	public Func<ISelectedData, int>? GetItemExpFunction;
}
