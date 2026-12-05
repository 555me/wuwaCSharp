using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckEntity Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckEntity.OnlinePlayer;
			}
			return (ECheckEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckEntityType GetRootAsICheckEntityType(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityType(_bb, default);
	}

	public static ICheckEntityType GetRootAsICheckEntityType(ByteBuffer _bb, ICheckEntityType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckEntityType> CreateICheckEntityType(FlatBufferBuilder builder, ECheckEntity Type = ECheckEntity.OnlinePlayer)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckEntityType(builder);
	}

	public static void StartICheckEntityType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckEntity type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckEntityType> EndICheckEntityType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEntityType>(builder.EndTable());
	}

	public ICheckEntityTypeT UnPack()
	{
		ICheckEntityTypeT checkEntityTypeT = new ICheckEntityTypeT();
		UnPackTo(checkEntityTypeT);
		return checkEntityTypeT;
	}

	public void UnPackTo(ICheckEntityTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckEntityType> Pack(FlatBufferBuilder builder, ICheckEntityTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckEntityType(builder, _o.Type);
	}
}
