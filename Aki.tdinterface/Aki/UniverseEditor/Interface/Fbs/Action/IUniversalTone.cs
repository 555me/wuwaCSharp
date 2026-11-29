using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUniversalTone : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int UniversalToneId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TimberId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUniversalTone GetRootAsIUniversalTone(ByteBuffer _bb)
	{
		return GetRootAsIUniversalTone(_bb, default);
	}

	public static IUniversalTone GetRootAsIUniversalTone(ByteBuffer _bb, IUniversalTone obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUniversalTone __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUniversalTone> CreateIUniversalTone(FlatBufferBuilder builder, int UniversalToneId = 0, int TimberId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTimberId(builder, TimberId);
		AddUniversalToneId(builder, UniversalToneId);
		AddNullMask(builder, NullMask);
		return EndIUniversalTone(builder);
	}

	public static void StartIUniversalTone(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddUniversalToneId(FlatBufferBuilder builder, int universalToneId)
	{
		builder.AddInt(0, universalToneId, 0);
	}

	public static void AddTimberId(FlatBufferBuilder builder, int timberId)
	{
		builder.AddInt(1, timberId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IUniversalTone> EndIUniversalTone(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUniversalTone>(builder.EndTable());
	}

	public IUniversalToneT UnPack()
	{
		IUniversalToneT universalToneT = new IUniversalToneT();
		UnPackTo(universalToneT);
		return universalToneT;
	}

	public void UnPackTo(IUniversalToneT _o)
	{
		_o.UniversalToneId = UniversalToneId;
		_o.TimberId = TimberId;
		_o.NullMask = NullMask;
	}

	public static Offset<IUniversalTone> Pack(FlatBufferBuilder builder, IUniversalToneT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUniversalTone(builder, _o.UniversalToneId, _o.TimberId, _o.NullMask);
	}
}
