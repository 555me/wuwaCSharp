using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IOpenFunc : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int FuncId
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

	public static IOpenFunc GetRootAsIOpenFunc(ByteBuffer _bb)
	{
		return GetRootAsIOpenFunc(_bb, default);
	}

	public static IOpenFunc GetRootAsIOpenFunc(ByteBuffer _bb, IOpenFunc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenFunc __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOpenFunc> CreateIOpenFunc(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int FuncId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFuncId(builder, FuncId);
		AddType(builder, Type);
		return EndIOpenFunc(builder);
	}

	public static void StartIOpenFunc(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFuncId(FlatBufferBuilder builder, int funcId)
	{
		builder.AddInt(1, funcId, 0);
	}

	public static Offset<IOpenFunc> EndIOpenFunc(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenFunc>(builder.EndTable());
	}

	public IOpenFuncT UnPack()
	{
		IOpenFuncT openFuncT = new IOpenFuncT();
		UnPackTo(openFuncT);
		return openFuncT;
	}

	public void UnPackTo(IOpenFuncT _o)
	{
		_o.Type = Type;
		_o.FuncId = FuncId;
	}

	public static Offset<IOpenFunc> Pack(FlatBufferBuilder builder, IOpenFuncT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOpenFunc(builder, _o.Type, _o.FuncId);
	}
}
