using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.FunctionalTest;

public class ITestCaseT
{
	public string Id { get; set; }

	public string Name { get; set; }

	public string Author { get; set; }

	public string Desc { get; set; }

	public List<string> Steps { get; set; }

	public string Result { get; set; }

	public int EntityId { get; set; }

	public ITestCaseT()
	{
		Id = null;
		Name = null;
		Author = null;
		Desc = null;
		Steps = null;
		Result = null;
		EntityId = 0;
	}
}
