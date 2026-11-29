using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.BulletContext")]
public interface IBulletContext : IUnrealNativeInterface, IUnrealInterface, IUnrealObject
{
	const string __ObjectPath = "/Script/KuroBulletCore.BulletContext";

	int InterfaceOffset();
}
