using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.FunctionalTest;

public class ITestSuiteT
{
	public string Id { get; set; }

	public string Name { get; set; }

	public List<ITestCaseT> Cases { get; set; }

	public ITestSuiteT()
	{
		Id = null;
		Name = null;
		Cases = null;
	}
}
