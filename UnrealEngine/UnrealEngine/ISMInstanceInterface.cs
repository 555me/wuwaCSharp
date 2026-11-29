using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.SMInstanceInterface")]
public interface ISMInstanceInterface : IUnrealNativeInterface, IUnrealInterface, IUnrealObject
{
	const string __ObjectPath = "/Script/SMSystem.SMInstanceInterface";

	int InterfaceOffset();
}
