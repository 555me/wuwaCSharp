namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterChooseTypeT
{
	public EMonsterChooseType Type { get; set; }

	public IMonsterChooseTypeT()
	{
		Type = EMonsterChooseType.RandomPoolChoose;
	}
}
