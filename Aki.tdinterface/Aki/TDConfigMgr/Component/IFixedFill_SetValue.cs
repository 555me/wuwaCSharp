using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IFixedFill_SetValue
{
	public EFillType Type;

	public int? ModelId;

	public IPieceIndex Centre;

	public IJigsawConfig Config;
}
