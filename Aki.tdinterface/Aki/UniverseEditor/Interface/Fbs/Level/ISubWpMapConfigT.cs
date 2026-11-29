namespace Aki.UniverseEditor.Interface.Fbs.Level;

public class ISubWpMapConfigT
{
	public int Id { get; set; }

	public string Name { get; set; }

	public string ContentPath { get; set; }

	public bool IsTest { get; set; }

	public ISubWpMapConfigT()
	{
		Id = 0;
		Name = null;
		ContentPath = null;
		IsTest = false;
	}
}
