using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata;

public static class MetadataUpdater
{
	private static readonly Lazy<string> s_ApplyUpdateCapabilities = new Lazy<string>(InitializeApplyUpdateCapabilities);

	public static bool IsSupported { get; } = ApplyUpdateEnabled(0) != 0;

	public unsafe static void ApplyUpdate(Assembly assembly, ReadOnlySpan<byte> metadataDelta, ReadOnlySpan<byte> ilDelta, ReadOnlySpan<byte> pdbDelta)
	{
		RuntimeAssembly obj = assembly as RuntimeAssembly;
		if ((object)obj == null)
		{
			ArgumentNullException.ThrowIfNull(assembly, "assembly");
			throw new ArgumentException(SR.Argument_MustBeRuntimeAssembly);
		}
		if (obj == typeof(AssemblyExtensions).Assembly)
		{
			throw new InvalidOperationException(SR.InvalidOperation_AssemblyNotEditable);
		}
		nint underlyingNativeHandle = obj.GetUnderlyingNativeHandle();
		fixed (byte* dmeta_bytes = metadataDelta)
		{
			fixed (byte* dil_bytes = ilDelta)
			{
				fixed (byte* dpdb_bytes = pdbDelta)
				{
					ApplyUpdate_internal(underlyingNativeHandle, dmeta_bytes, metadataDelta.Length, dil_bytes, ilDelta.Length, dpdb_bytes, pdbDelta.Length);
				}
			}
		}
	}

	internal static string GetCapabilities()
	{
		return s_ApplyUpdateCapabilities.Value;
	}

	private static string InitializeApplyUpdateCapabilities()
	{
		string applyUpdateCapabilities = GetApplyUpdateCapabilities();
		if (ApplyUpdateEnabled(1) == 0)
		{
			return string.Empty;
		}
		return applyUpdateCapabilities;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int ApplyUpdateEnabled(int justComponentCheck);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string GetApplyUpdateCapabilities();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void ApplyUpdate_internal(nint base_assm, byte* dmeta_bytes, int dmeta_length, byte* dil_bytes, int dil_length, byte* dpdb_bytes, int dpdb_length);
}
