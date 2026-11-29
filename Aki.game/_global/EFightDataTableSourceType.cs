using System;

[Flags]
public enum EFightDataTableSourceType
{
	Self = 1,
	Common = 2,
	Extra = 4,
	All = Self | Common | Extra
}
