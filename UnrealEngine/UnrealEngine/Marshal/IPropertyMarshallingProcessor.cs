namespace UnrealEngine.Marshal;

internal interface IPropertyMarshallingProcessor<T>
{
	static abstract int Size { get; }

	unsafe static abstract void Write(byte* buffer, ref int offset, in T value);

	unsafe static abstract T? Read(byte* buffer, ref int offset);
}
