using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IAllPlayerType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckTargetType.AllPlayer;
			}
			return (ECheckTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAllPlayerType GetRootAsIAllPlayerType(ByteBuffer _bb)
	{
		return GetRootAsIAllPlayerType(_bb, default);
	}

	public static IAllPlayerType GetRootAsIAllPlayerType(ByteBuffer _bb, IAllPlayerType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAllPlayerType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAllPlayerType> CreateIAllPlayerType(FlatBufferBuilder builder, ECheckTargetType Type = ECheckTargetType.AllPlayer)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAllPlayerType(builder);
	}

	public static void StartIAllPlayerType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAllPlayerType> EndIAllPlayerType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAllPlayerType>(builder.EndTable());
	}

	public IAllPlayerTypeT UnPack()
	{
		IAllPlayerTypeT allPlayerTypeT = new IAllPlayerTypeT();
		UnPackTo(allPlayerTypeT);
		return allPlayerTypeT;
	}

	public void UnPackTo(IAllPlayerTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAllPlayerType> Pack(FlatBufferBuilder builder, IAllPlayerTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAllPlayerType(builder, _o.Type);
	}
}
