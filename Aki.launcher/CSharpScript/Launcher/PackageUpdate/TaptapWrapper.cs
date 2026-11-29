using System.Runtime.CompilerServices;
using CSharpScript.Launcher.BaseConfig;
using UnrealEngine;

namespace CSharpScript.Launcher.PackageUpdate;

public class TaptapWrapper
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Init()
	{
		string publicValue = BaseConfigController.Instance.GetPublicValue("TaptapClientId");
		string publicValue2 = BaseConfigController.Instance.GetPublicValue("TaptapClientToken");
		UTapUpdateStaticLibrary.Init(publicValue, publicValue2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void UpdateGame()
	{
		UTapUpdateStaticLibrary.UpdateGame((FUpdateGameCancelHandle)null);
	}
}
