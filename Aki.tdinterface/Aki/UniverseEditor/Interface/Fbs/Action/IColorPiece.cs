using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IColorPiece : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPieceColorType Color => (EPieceColorType)__p.bb.Get(__p.bb_pos);

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public IColorPiece __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IColorPiece> CreateIColorPiece(FlatBufferBuilder builder, EPieceColorType Color)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 1);
		builder.PutByte((byte)Color);
		return new Offset<IColorPiece>(builder.Offset);
	}

	public IColorPieceT UnPack()
	{
		IColorPieceT colorPieceT = new IColorPieceT();
		UnPackTo(colorPieceT);
		return colorPieceT;
	}

	public void UnPackTo(IColorPieceT _o)
	{
		_o.Color = Color;
	}

	public static Offset<IColorPiece> Pack(FlatBufferBuilder builder, IColorPieceT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIColorPiece(builder, _o.Color);
	}
}
