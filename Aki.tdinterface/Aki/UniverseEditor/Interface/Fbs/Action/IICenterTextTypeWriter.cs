using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IICenterTextTypeWriter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECenterTextShowAnim Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECenterTextShowAnim.ShowAll;
			}
			return (ECenterTextShowAnim)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TextCountPerSecond
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IICenterTextTypeWriter GetRootAsIICenterTextTypeWriter(ByteBuffer _bb)
	{
		return GetRootAsIICenterTextTypeWriter(_bb, default);
	}

	public static IICenterTextTypeWriter GetRootAsIICenterTextTypeWriter(ByteBuffer _bb, IICenterTextTypeWriter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IICenterTextTypeWriter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IICenterTextTypeWriter> CreateIICenterTextTypeWriter(FlatBufferBuilder builder, ECenterTextShowAnim Type = ECenterTextShowAnim.ShowAll, int TextCountPerSecond = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTextCountPerSecond(builder, TextCountPerSecond);
		AddType(builder, Type);
		return EndIICenterTextTypeWriter(builder);
	}

	public static void StartIICenterTextTypeWriter(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECenterTextShowAnim type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTextCountPerSecond(FlatBufferBuilder builder, int textCountPerSecond)
	{
		builder.AddInt(1, textCountPerSecond, 0);
	}

	public static Offset<IICenterTextTypeWriter> EndIICenterTextTypeWriter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IICenterTextTypeWriter>(builder.EndTable());
	}

	public IICenterTextTypeWriterT UnPack()
	{
		IICenterTextTypeWriterT iICenterTextTypeWriterT = new IICenterTextTypeWriterT();
		UnPackTo(iICenterTextTypeWriterT);
		return iICenterTextTypeWriterT;
	}

	public void UnPackTo(IICenterTextTypeWriterT _o)
	{
		_o.Type = Type;
		_o.TextCountPerSecond = TextCountPerSecond;
	}

	public static Offset<IICenterTextTypeWriter> Pack(FlatBufferBuilder builder, IICenterTextTypeWriterT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIICenterTextTypeWriter(builder, _o.Type, _o.TextCountPerSecond);
	}
}
