namespace Aki.UniverseEditor.Interface.Fbs.Command;

public enum EGameCommand : byte
{
	RpcReq,
	ResetRpc,
	SelectEntity,
	GetPlayerInfo,
	GetBehaviorTreeRunningActions,
	ExecGm,
	RequireSelectedEntity,
	DevPkgHeartBeat,
	ExecEdUseCaseTest,
	ExecPkgUseCaseTest,
	EnableGameCommandServiceLog
}
