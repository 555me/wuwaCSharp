using UnrealEngine;

public class MeshStreamTask
{
	public int Id;

	public MeshStreamTaskContext? Context;

	public int SteamingHandleId = -1;

	public EMeshStreamTaskState TaskState;

	public FOnStreamedMeshesCompBundleAllMips_ScriptDelegate? MeshStreamFinishDelegate;
}
