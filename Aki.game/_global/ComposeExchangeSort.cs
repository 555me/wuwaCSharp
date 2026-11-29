using CSharpScript.Game.Module.Manufacture.Compose;

public class ComposeExchangeSort : CommonSort<EComposeExchangeSortWayType>
{
	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IExchangeData exchangeData))
		{
			return 0;
		}
		if (!(b is IExchangeData exchangeData2))
		{
			return 0;
		}
		if (exchangeData2.IsUnlock != exchangeData.IsUnlock)
		{
			int num = exchangeData2.IsUnlock - exchangeData.IsUnlock;
			if (!isAscending)
			{
				return -num;
			}
			return num;
		}
		if (exchangeData.Quality != exchangeData2.Quality)
		{
			return (exchangeData2.Quality - exchangeData.Quality) * ((!isAscending) ? 1 : (-1));
		}
		return exchangeData.ConfigId - exchangeData2.ConfigId;
	}

	private int SortMake(object a, object b, bool isAscending, object[]? param = null)
	{
		if (!(a is IExchangeData exchangeData))
		{
			return 0;
		}
		if (!(b is IExchangeData exchangeData2))
		{
			return 0;
		}
		if (exchangeData2.IsUnlock != exchangeData.IsUnlock)
		{
			int num = exchangeData2.IsUnlock - exchangeData.IsUnlock;
			if (!isAscending)
			{
				return -num;
			}
			return num;
		}
		int num2 = ((!ComposeModel.Instance.CheckCanExchange(exchangeData.ConfigId)) ? 1 : 0);
		int num3 = ((!ComposeModel.Instance.CheckCanExchange(exchangeData2.ConfigId)) ? 1 : 0);
		if (num2 != num3)
		{
			return num2 - num3;
		}
		return 0;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EComposeExchangeSortWayType.Quality, SortQuality);
		SortMap.Add(EComposeExchangeSortWayType.Make, SortMake);
	}
}
