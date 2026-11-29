using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.FunctionalTest;

public class ITestSuiteCollectionT
{
	public string Id { get; set; }

	public int LevelId { get; set; }

	public List<ITestSuiteT> Suites { get; set; }

	public ITestSuiteCollectionT()
	{
		Id = null;
		LevelId = 0;
		Suites = null;
	}
}
