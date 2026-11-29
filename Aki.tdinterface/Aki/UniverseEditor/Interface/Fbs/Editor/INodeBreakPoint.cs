using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct INodeBreakPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Before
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

	public bool After
	{
		get
		{
			int num = __p.__offset(6);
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

	public static INodeBreakPoint GetRootAsINodeBreakPoint(ByteBuffer _bb)
	{
		return GetRootAsINodeBreakPoint(_bb, default);
	}

	public static INodeBreakPoint GetRootAsINodeBreakPoint(ByteBuffer _bb, INodeBreakPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INodeBreakPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INodeBreakPoint> CreateINodeBreakPoint(FlatBufferBuilder builder, bool Before = false, bool After = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddAfter(builder, After);
		AddBefore(builder, Before);
		return EndINodeBreakPoint(builder);
	}

	public static void StartINodeBreakPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddBefore(FlatBufferBuilder builder, bool before)
	{
		builder.AddBool(0, before, false);
	}

	public static void AddAfter(FlatBufferBuilder builder, bool after)
	{
		builder.AddBool(1, after, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<INodeBreakPoint> EndINodeBreakPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INodeBreakPoint>(builder.EndTable());
	}

	public INodeBreakPointT UnPack()
	{
		INodeBreakPointT nodeBreakPointT = new INodeBreakPointT();
		UnPackTo(nodeBreakPointT);
		return nodeBreakPointT;
	}

	public void UnPackTo(INodeBreakPointT _o)
	{
		_o.Before = Before;
		_o.After = After;
		_o.NullMask = NullMask;
	}

	public static Offset<INodeBreakPoint> Pack(FlatBufferBuilder builder, INodeBreakPointT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINodeBreakPoint(builder, _o.Before, _o.After, _o.NullMask);
	}
}
