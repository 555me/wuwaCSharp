namespace Aki.UniverseEditor.Interface.Fbs.Command;

public enum EP4ProxyResponseType : byte
{
	GetP4ClientInfo,
	GetFilesState,
	SyncFiles,
	CreatePendingList,
	GetLocalChangedFiles,
	GetDepotFile,
	GetDepotFiles,
	GetFileLogs,
	ResolveByDepot,
	ResolveByLocal,
	Reconcile,
	RevertFiles,
	Submit,
	IsSwarmPass,
	WaitForSwarmPass,
	CreateSwarm,
	IgnoreSwarm,
	CancelSwarm,
	GetSwarmStatus,
	StopServer,
	Echo
}
