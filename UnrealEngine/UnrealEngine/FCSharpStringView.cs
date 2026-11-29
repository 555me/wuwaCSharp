namespace UnrealEngine;

public unsafe struct FCSharpStringView(char* ptr, int strLength)
{
	public unsafe char* str = ptr;

	public int Length = strLength;

	public unsafe override readonly string ToString()
	{
		return new string(str, 0, Length);
	}
}
