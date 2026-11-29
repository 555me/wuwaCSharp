using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangePhantom : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangePhantom GetRootAsIChangePhantom(ByteBuffer _bb)
	{
		return GetRootAsIChangePhantom(_bb, default);
	}

	public static IChangePhantom GetRootAsIChangePhantom(ByteBuffer _bb, IChangePhantom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangePhantom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangePhantom> CreateIChangePhantom(FlatBufferBuilder builder, int Id = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddId(builder, Id);
		return EndIChangePhantom(builder);
	}

	public static void StartIChangePhantom(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static Offset<IChangePhantom> EndIChangePhantom(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangePhantom>(builder.EndTable());
	}

	public IChangePhantomT UnPack()
	{
		IChangePhantomT changePhantomT = new IChangePhantomT();
		UnPackTo(changePhantomT);
		return changePhantomT;
	}

	public void UnPackTo(IChangePhantomT _o)
	{
		_o.Id = Id;
	}

	public static Offset<IChangePhantom> Pack(FlatBufferBuilder builder, IChangePhantomT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangePhantom(builder, _o.Id);
	}
}
