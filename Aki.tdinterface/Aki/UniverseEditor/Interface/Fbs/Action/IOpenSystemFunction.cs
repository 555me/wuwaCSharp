using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenSystemFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FunctionId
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

	public static IOpenSystemFunction GetRootAsIOpenSystemFunction(ByteBuffer _bb)
	{
		return GetRootAsIOpenSystemFunction(_bb, default);
	}

	public static IOpenSystemFunction GetRootAsIOpenSystemFunction(ByteBuffer _bb, IOpenSystemFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenSystemFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOpenSystemFunction> CreateIOpenSystemFunction(FlatBufferBuilder builder, int FunctionId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddFunctionId(builder, FunctionId);
		return EndIOpenSystemFunction(builder);
	}

	public static void StartIOpenSystemFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddFunctionId(FlatBufferBuilder builder, int functionId)
	{
		builder.AddInt(0, functionId, 0);
	}

	public static Offset<IOpenSystemFunction> EndIOpenSystemFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenSystemFunction>(builder.EndTable());
	}

	public IOpenSystemFunctionT UnPack()
	{
		IOpenSystemFunctionT openSystemFunctionT = new IOpenSystemFunctionT();
		UnPackTo(openSystemFunctionT);
		return openSystemFunctionT;
	}

	public void UnPackTo(IOpenSystemFunctionT _o)
	{
		_o.FunctionId = FunctionId;
	}

	public static Offset<IOpenSystemFunction> Pack(FlatBufferBuilder builder, IOpenSystemFunctionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOpenSystemFunction(builder, _o.FunctionId);
	}
}
