using System.Runtime.CompilerServices;

namespace CSharpScript.Core.Model;

public class FKuroJsModelCSharpInterface
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern bool ContainsActivateAiSenseObjects(int AiPerceptionDataHandle, byte SenseTarget, void* AiSenseObjectData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void AddActivateAiSenseObjects(int AiPerceptionDataHandle, byte SenseTarget, void* AiSenseObjectData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void RemoveActivateAiSenseObjects(int AiPerceptionDataHandle, byte SenseTarget, void* AiSenseObjectData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetAiPerceptionDataMap(int AiPerceptionDataHandle, ref nint OutEntitiesInSense, ref nint OutEntitiesToAdd, ref nint OutEntitiesRemoveTime, ref nint OutEntitiesNotSense);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetEntitySenseType(int AiPerceptionDataHandle, int EntityId, ref byte OutSenseType);
}
