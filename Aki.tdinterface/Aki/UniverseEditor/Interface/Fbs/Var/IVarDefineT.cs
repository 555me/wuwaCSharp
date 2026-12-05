namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVarDefineT
{
	public string Name { get; set; }

	public EVar Type { get; set; }

	public TVarValueUnion Value { get; set; }

	public EVarAccess Access { get; set; }

	public bool IsIgnoreOnRollBack { get; set; }

	public bool IsClient { get; set; }

	public TVarValidateConfigUnion ValidateConfig { get; set; }

	public bool IsClientEditable { get; set; }

	public byte NullMask { get; set; }

	public IVarDefineT()
	{
		Name = null;
		Type = EVar.Boolean;
		Value = null;
		Access = EVarAccess.Private;
		IsIgnoreOnRollBack = false;
		IsClient = false;
		ValidateConfig = null;
		IsClientEditable = false;
		NullMask = 0;
	}
}
