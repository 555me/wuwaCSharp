using System;

namespace CSharpScript.Game.Ui;

[Flags]
public enum ELayerType
{
	HUD = 1,
	Normal = 2,
	Plot = 4,
	ScreenEffect = 8,
	NormalMask = 0x10,
	BattleFloat = 0x20,
	Pop = 0x40,
	Float = 0x80,
	Guide = 0x100,
	Loading = 0x200,
	MovieBlack = 0x400,
	NetWork = 0x800,
	CG = 0x1000,
	Mask = 0x2000,
	WaterMask = 0x4000,
	Pool = 0x8000,
	Debug = 0x10000
}
