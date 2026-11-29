namespace System.Reflection.Metadata;

public static class AssemblyExtensions
{
	[CLSCompliant(false)]
	public unsafe static bool TryGetRawMetadata(this Assembly assembly, out byte* blob, out int length)
	{
		ArgumentNullException.ThrowIfNull(assembly, "assembly");
		blob = null;
		length = 0;
		return false;
	}
}
