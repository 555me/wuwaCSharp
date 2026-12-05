using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFixedFillT
{
	public EFillType Type { get; set; }

	public int ModelId { get; set; }

	public IPieceIndexT Centre { get; set; }

	public IJigsawConfigT Config { get; set; }

	public byte NullMask { get; set; }

	public IFixedFillT()
	{
		Type = EFillType.Fixed;
		ModelId = 0;
		Centre = null;
		Config = null;
		NullMask = 0;
	}
}
