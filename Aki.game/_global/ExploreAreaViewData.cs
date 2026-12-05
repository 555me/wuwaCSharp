public class ExploreAreaViewData
{
	public int CountryId { get; private set; }

	public int AreaId { get; private set; }

	public string NameId { get; private set; } = "";

	public bool IsCountry { get; private set; }

	public bool IsLock { get; private set; } = true;

	public float Progress { get; private set; }

	public void RefreshCountry(int countryId, string nameId, bool isLock)
	{
		CountryId = countryId;
		AreaId = 0;
		NameId = nameId;
		IsLock = isLock;
		Progress = 0f;
		IsCountry = true;
	}

	public void RefreshArea(int areaId, string nameId, float progress)
	{
		CountryId = 0;
		AreaId = areaId;
		NameId = nameId;
		IsLock = false;
		Progress = progress;
		IsCountry = false;
	}
}
