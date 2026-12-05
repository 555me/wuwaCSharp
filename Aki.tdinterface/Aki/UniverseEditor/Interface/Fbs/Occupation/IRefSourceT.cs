namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IRefSourceT
{
	public ERefSourceType Type { get; set; }

	public IRefSourceT()
	{
		Type = ERefSourceType.AwakeEntity;
	}
}
