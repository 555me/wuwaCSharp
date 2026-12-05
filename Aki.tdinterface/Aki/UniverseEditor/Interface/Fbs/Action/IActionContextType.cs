using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActionContextType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TActionContextType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TActionContextType.commonBt;
			}
			return (TActionContextType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActionContextType GetRootAsIActionContextType(ByteBuffer _bb)
	{
		return GetRootAsIActionContextType(_bb, default);
	}

	public static IActionContextType GetRootAsIActionContextType(ByteBuffer _bb, IActionContextType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActionContextType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActionContextType> CreateIActionContextType(FlatBufferBuilder builder, TActionContextType Type = TActionContextType.commonBt)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIActionContextType(builder);
	}

	public static void StartIActionContextType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, TActionContextType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IActionContextType> EndIActionContextType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActionContextType>(builder.EndTable());
	}

	public IActionContextTypeT UnPack()
	{
		IActionContextTypeT actionContextTypeT = new IActionContextTypeT();
		UnPackTo(actionContextTypeT);
		return actionContextTypeT;
	}

	public void UnPackTo(IActionContextTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IActionContextType> Pack(FlatBufferBuilder builder, IActionContextTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActionContextType(builder, _o.Type);
	}
}
