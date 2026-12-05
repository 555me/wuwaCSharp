namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TCsvGiantAnimDataT
{
	public int Id { get; set; }

	public IGiantAnimDataType_UnionUnion Data { get; set; }

	public TCsvGiantAnimDataT()
	{
		Id = 0;
		Data = null;
	}
}
