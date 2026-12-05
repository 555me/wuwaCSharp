using System.Collections.Generic;
using Aki.Config;

public interface IGeographyHandBookItemData
{
	GeographyTabType TabType { get; set; }

	GeographyType Type { get; set; }

	List<GeographyHandBook> HandBookList { get; set; }
}
