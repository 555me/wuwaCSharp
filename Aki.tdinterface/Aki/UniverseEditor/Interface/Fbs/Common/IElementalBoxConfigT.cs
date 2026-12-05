namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IElementalBoxConfigT
{
	public int Id { get; set; }

	public string Desc { get; set; }

	public EElementalType ElementalType { get; set; }

	public int Priority { get; set; }

	public string InitState { get; set; }

	public string CustomBoxPrefab { get; set; }

	public IElementalBoxConfigT()
	{
		Id = 0;
		Desc = null;
		ElementalType = EElementalType.Fire;
		Priority = 0;
		InitState = null;
		CustomBoxPrefab = null;
	}
}
