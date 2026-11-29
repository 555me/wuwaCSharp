namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class Record_Int_EActionStateT
{
	public int Key { get; set; }

	public EActionState Value { get; set; }

	public Record_Int_EActionStateT()
	{
		Key = 0;
		Value = EActionState.Inactive;
	}
}
