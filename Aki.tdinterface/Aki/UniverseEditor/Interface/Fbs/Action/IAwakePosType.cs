using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAwakePosType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAwakePosType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAwakePosType.TransformVar;
			}
			return (EAwakePosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAwakePosType GetRootAsIAwakePosType(ByteBuffer _bb)
	{
		return GetRootAsIAwakePosType(_bb, default);
	}

	public static IAwakePosType GetRootAsIAwakePosType(ByteBuffer _bb, IAwakePosType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAwakePosType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAwakePosType> CreateIAwakePosType(FlatBufferBuilder builder, EAwakePosType Type = EAwakePosType.TransformVar)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAwakePosType(builder);
	}

	public static void StartIAwakePosType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAwakePosType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAwakePosType> EndIAwakePosType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAwakePosType>(builder.EndTable());
	}

	public IAwakePosTypeT UnPack()
	{
		IAwakePosTypeT awakePosTypeT = new IAwakePosTypeT();
		UnPackTo(awakePosTypeT);
		return awakePosTypeT;
	}

	public void UnPackTo(IAwakePosTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAwakePosType> Pack(FlatBufferBuilder builder, IAwakePosTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAwakePosType(builder, _o.Type);
	}
}
