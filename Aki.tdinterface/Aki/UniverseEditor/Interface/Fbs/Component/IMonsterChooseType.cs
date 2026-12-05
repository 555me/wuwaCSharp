using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterChooseType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMonsterChooseType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMonsterChooseType.RandomPoolChoose;
			}
			return (EMonsterChooseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterChooseType GetRootAsIMonsterChooseType(ByteBuffer _bb)
	{
		return GetRootAsIMonsterChooseType(_bb, default);
	}

	public static IMonsterChooseType GetRootAsIMonsterChooseType(ByteBuffer _bb, IMonsterChooseType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterChooseType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterChooseType> CreateIMonsterChooseType(FlatBufferBuilder builder, EMonsterChooseType Type = EMonsterChooseType.RandomPoolChoose)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMonsterChooseType(builder);
	}

	public static void StartIMonsterChooseType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMonsterChooseType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMonsterChooseType> EndIMonsterChooseType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterChooseType>(builder.EndTable());
	}

	public IMonsterChooseTypeT UnPack()
	{
		IMonsterChooseTypeT monsterChooseTypeT = new IMonsterChooseTypeT();
		UnPackTo(monsterChooseTypeT);
		return monsterChooseTypeT;
	}

	public void UnPackTo(IMonsterChooseTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMonsterChooseType> Pack(FlatBufferBuilder builder, IMonsterChooseTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterChooseType(builder, _o.Type);
	}
}
