namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IAreaFunctionT
{
	public int Id { get; set; }

	public string Desc { get; set; }

	public IAirCurrentDataT Data { get; set; }

	public IAreaFunctionT()
	{
		Id = 0;
		Desc = null;
		Data = null;
	}
}
