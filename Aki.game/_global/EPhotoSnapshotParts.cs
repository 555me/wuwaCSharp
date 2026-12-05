using System;

[Flags]
public enum EPhotoSnapshotParts
{
	None = 0,
	Lens = 1,
	Options = 2,
	Template = 4,
	ModePrivate = Lens | Options | Template,
	All = ModePrivate
}
