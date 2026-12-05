namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInitStateBirthT
{
	public EInitStateType Type { get; set; }

	public string BirthTag { get; set; }

	public IInitStateBirthT()
	{
		Type = EInitStateType.Birth;
		BirthTag = null;
	}
}
