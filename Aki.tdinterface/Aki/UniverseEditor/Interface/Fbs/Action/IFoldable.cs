using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFoldable : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool _Folded
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IFoldable GetRootAsIFoldable(ByteBuffer _bb)
	{
		return GetRootAsIFoldable(_bb, default);
	}

	public static IFoldable GetRootAsIFoldable(ByteBuffer _bb, IFoldable obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoldable __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFoldable> CreateIFoldable(FlatBufferBuilder builder, bool _folded = false, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNullMask(builder, NullMask);
		Add_Folded(builder, _folded);
		return EndIFoldable(builder);
	}

	public static void StartIFoldable(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void Add_Folded(FlatBufferBuilder builder, bool _Folded)
	{
		builder.AddBool(0, _Folded, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IFoldable> EndIFoldable(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFoldable>(builder.EndTable());
	}

	public IFoldableT UnPack()
	{
		IFoldableT foldableT = new IFoldableT();
		UnPackTo(foldableT);
		return foldableT;
	}

	public void UnPackTo(IFoldableT _o)
	{
		_o._Folded = _Folded;
		_o.NullMask = NullMask;
	}

	public static Offset<IFoldable> Pack(FlatBufferBuilder builder, IFoldableT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFoldable(builder, _o._Folded, _o.NullMask);
	}
}
