namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IWriteLetterT
{
	public ESimpleGameplayType Type { get; set; }

	public int Id { get; set; }

	public IWriteLetterT()
	{
		Type = ESimpleGameplayType.Cipher;
		Id = 0;
	}
}
