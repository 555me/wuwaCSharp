namespace Aki.UniverseEditor.Interface.Fbs.Level;

public class ILevelConfigT
{
	public int Id { get; set; }

	public string Name { get; set; }

	public string ContentPath { get; set; }

	public bool IsPartition { get; set; }

	public IMainWpPartitionDataT PartitionData { get; set; }

	public bool IsTest { get; set; }

	public ILevelConfigT()
	{
		Id = 0;
		Name = null;
		ContentPath = null;
		IsPartition = false;
		PartitionData = null;
		IsTest = false;
	}
}
