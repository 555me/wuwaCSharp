using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayTasks.GameplayTaskOwnerInterface")]
public interface IGameplayTaskOwnerInterface : IUnrealNativeInterface, IUnrealInterface, IUnrealObject
{
	const string __ObjectPath = "/Script/GameplayTasks.GameplayTaskOwnerInterface";

	int InterfaceOffset();
}
