using System;
using System.Collections.Generic;

public class CommonExchangeViewData
{
	public int MaxExchangeTime;

	public int OwnSrcItemNum;

	public CommonExchangeData? ExchangeData;

	public int StartSliderValue;

	public List<int> ShowCurrencyList = new List<int>();

	public Func<int, int, int> GetConsumeCount = (int itemId, int exchangeCount) => 0;

	public Func<int, int, int> GetConsumeTotalCount = (int consumeCount, int exchangeTime) => 0;

	public Func<int, int, int> GetGainCount = (int itemId, int exchangeCount) => 0;

	public void CreateData(CommonExchangeData exchangeData, int maxEx = 0, int ownNum = 0)
	{
		MaxExchangeTime = maxEx;
		OwnSrcItemNum = ownNum;
		ExchangeData = exchangeData;
	}
}
