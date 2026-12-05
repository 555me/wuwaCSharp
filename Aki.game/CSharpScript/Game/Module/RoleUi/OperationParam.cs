namespace CSharpScript.Game.Module.RoleUi;

internal class OperationParam
{
	public EOperationType OperationType;

	public object? Param;

	public OperationParam(EOperationType operationType, object? param = null)
	{
		OperationType = operationType;
		Param = param;
	}
}
