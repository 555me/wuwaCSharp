using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMapConfig : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool ExpandAreaTerminal => __p.bb.Get(__p.bb_pos) != 0;

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public IMapConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMapConfig> CreateIMapConfig(FlatBufferBuilder builder, bool ExpandAreaTerminal)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 1);
		builder.PutBool(ExpandAreaTerminal);
		return new Offset<IMapConfig>(builder.Offset);
	}

	public IMapConfigT UnPack()
	{
		IMapConfigT mapConfigT = new IMapConfigT();
		UnPackTo(mapConfigT);
		return mapConfigT;
	}

	public void UnPackTo(IMapConfigT _o)
	{
		_o.ExpandAreaTerminal = ExpandAreaTerminal;
	}

	public static Offset<IMapConfig> Pack(FlatBufferBuilder builder, IMapConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMapConfig(builder, _o.ExpandAreaTerminal);
	}
}
