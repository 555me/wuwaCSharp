using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISplineMoveTargetType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMoveTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMoveTargetType.Entity;
			}
			return (ESplineMoveTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISplineMoveTargetType GetRootAsISplineMoveTargetType(ByteBuffer _bb)
	{
		return GetRootAsISplineMoveTargetType(_bb, default);
	}

	public static ISplineMoveTargetType GetRootAsISplineMoveTargetType(ByteBuffer _bb, ISplineMoveTargetType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISplineMoveTargetType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISplineMoveTargetType> CreateISplineMoveTargetType(FlatBufferBuilder builder, ESplineMoveTargetType Type = ESplineMoveTargetType.Entity)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISplineMoveTargetType(builder);
	}

	public static void StartISplineMoveTargetType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMoveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISplineMoveTargetType> EndISplineMoveTargetType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISplineMoveTargetType>(builder.EndTable());
	}

	public ISplineMoveTargetTypeT UnPack()
	{
		ISplineMoveTargetTypeT splineMoveTargetTypeT = new ISplineMoveTargetTypeT();
		UnPackTo(splineMoveTargetTypeT);
		return splineMoveTargetTypeT;
	}

	public void UnPackTo(ISplineMoveTargetTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISplineMoveTargetType> Pack(FlatBufferBuilder builder, ISplineMoveTargetTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISplineMoveTargetType(builder, _o.Type);
	}
}
