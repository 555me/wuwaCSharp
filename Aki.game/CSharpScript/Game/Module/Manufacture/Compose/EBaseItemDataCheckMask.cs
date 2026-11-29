namespace CSharpScript.Game.Module.Manufacture.Compose;

public enum EBaseItemDataCheckMask : byte
{
	Unlock = 1,
	LimitCount = 2,
	CoinEnough = 4,
	ComposeMaterialEnough = 8,
	ExchangeMaterialEnough = 16,
	All = byte.MaxValue
}
