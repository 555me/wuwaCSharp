using CSharpScript.Core.Common;
using UnrealEngine.Service;

[ConsoleVariableInt(/*Could not decode attribute arguments.*/)]
public class Formation3DLoadSettings
{
	private static bool EnableOptimization()
	{
		return true;
	}

	private static bool EnableMipRequest()
	{
		return true;
	}

	private static bool EnableParallelResources()
	{
		return true;
	}

	private static bool EnableBackgroundPreload()
	{
		return true;
	}

	public static bool IsOptimizationEnabled()
	{
		return EnableOptimization();
	}

	public static bool IsParallelResourceLoadingEnabled()
	{
		if (IsOptimizationEnabled())
		{
			return EnableParallelResources();
		}
		return false;
	}

	public static bool IsBackgroundPreloadEnabled()
	{
		if (!IsOptimizationEnabled() || !EnableBackgroundPreload() || Info.Instance.IsLowMemoryDevice)
		{
			return false;
		}
		return true;
	}

	public static bool IsMipRequestEnabled()
	{
		if (IsOptimizationEnabled())
		{
			return EnableMipRequest();
		}
		return false;
	}

	public static int? GetMeshStreamingTimeoutMs()
	{
		if (!IsOptimizationEnabled())
		{
			return null;
		}
		int cs_formation3d_meshstream_timeout = Get_cs_formation3d_meshstream_timeout();
		if (cs_formation3d_meshstream_timeout >= 0)
		{
			return cs_formation3d_meshstream_timeout;
		}
		return null;
	}

	public static int Get_cs_formation3d_meshstream_timeout()
	{
		return IConsoleManager.GetConsoleIntVariable("cs.formation3d.meshstream.timeout");
	}

	public static bool Set_cs_formation3d_meshstream_timeout(int Value, EConsoleVariableFlags Flags = (EConsoleVariableFlags)134217728u)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return IConsoleManager.SetConsoleVariable("cs.formation3d.meshstream.timeout", Value, Flags);
	}
}
