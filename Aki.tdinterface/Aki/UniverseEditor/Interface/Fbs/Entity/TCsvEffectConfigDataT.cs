namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class TCsvEffectConfigDataT
{
	public int Id { get; set; }

	public IEffectConfigBase_UnionUnion Data { get; set; }

	public TCsvEffectConfigDataT()
	{
		Id = 0;
		Data = null;
	}
}
