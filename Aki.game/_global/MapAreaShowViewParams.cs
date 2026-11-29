using System;

public class MapAreaShowViewParams
{
	public int? CountryId;

	public int? AreaId;

	public required Action<int> OnClickArea;
}
