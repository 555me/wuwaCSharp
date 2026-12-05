namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TComponentDataT
{
	public string Key { get; set; }

	public IComponentBase_UnionUnion Value { get; set; }

	public TComponentDataT()
	{
		Key = null;
		Value = null;
	}
}
