using System;

[Flags]
public enum EExecutedFlag
{
	None = 0,
	Create = 1,
	InitData = 2,
	Init = 4,
	Start = 8,
	Activate = 0x10,
	PostActivate = 0x20,
	End = 0x40,
	Clear = 0x80
}
