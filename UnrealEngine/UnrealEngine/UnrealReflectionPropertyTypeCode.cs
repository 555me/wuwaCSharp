using System;

namespace UnrealEngine;

[Flags]
public enum UnrealReflectionPropertyTypeCode : ulong
{
	Unusable = 0uL,
	Bool = 1uL,
	Sbyte = 2uL,
	Byte = 4uL,
	Short = 8uL,
	UShort = 0x10uL,
	Int = 0x20uL,
	UInt = 0x40uL,
	Long = 0x80uL,
	ULong = 0x100uL,
	Float = 0x200uL,
	Double = 0x400uL,
	Numeric = Sbyte | Byte | Short | UShort | Int | UInt | Long | ULong | Float | Double,
	String = 0x800uL,
	Name = 0x1000uL,
	Text = 0x2000uL,
	Array = 0x4000uL,
	Set = 0x8000uL,
	Map = 0x10000uL,
	Container = Array | Set | Map,
	Class = 0x20000uL,
	SoftClass = 0x40000uL,
	WeakObject = 0x80000uL,
	SoftObject = 0x100000uL,
	LazyObject = 0x200000uL,
	FieldPath = 0x400000uL,
	Interface = 0x800000uL,
	Delegate = 0x1000000uL,
	MulticastInlineDelegate = 0x2000000uL,
	MulticastSparseDelegate = 0x4000000uL,
	MulticastDelegate = MulticastInlineDelegate | MulticastSparseDelegate,
	Delegates = MulticastDelegate | Delegate,
	UnrealBlittableStruct = 0x8000000uL,
	UnrealScriptStructProxy = 0x10000000uL,
	UnrealProxyObject = Delegates | Text | UnrealScriptStructProxy,
	CSharpBlittableTypes = Numeric | Bool,
	BlittableTypes = CSharpBlittableTypes | UnrealBlittableStruct,
	UnrealObject = 0x20000000uL,
	EnumAsByte = 0x40000000uL,
	Subclass = 0x80000000uL
}
