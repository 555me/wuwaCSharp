namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCsvCommonBtOverrideDataT
{
	public int Id { get; set; }

	public ICommonBtOverrideT Data { get; set; }

	public TCsvCommonBtOverrideDataT()
	{
		Id = 0;
		Data = null;
	}
}
