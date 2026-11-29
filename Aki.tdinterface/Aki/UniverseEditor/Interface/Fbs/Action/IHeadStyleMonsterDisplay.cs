using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHeadStyleMonsterDisplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHeadStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHeadStyle.Normal;
			}
			return (EHeadStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MonsterDisplayId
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

	public static IHeadStyleMonsterDisplay GetRootAsIHeadStyleMonsterDisplay(ByteBuffer _bb)
	{
		return GetRootAsIHeadStyleMonsterDisplay(_bb, default);
	}

	public static IHeadStyleMonsterDisplay GetRootAsIHeadStyleMonsterDisplay(ByteBuffer _bb, IHeadStyleMonsterDisplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHeadStyleMonsterDisplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHeadStyleMonsterDisplay> CreateIHeadStyleMonsterDisplay(FlatBufferBuilder builder, EHeadStyle Type = EHeadStyle.Normal, int MonsterDisplayId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMonsterDisplayId(builder, MonsterDisplayId);
		AddType(builder, Type);
		return EndIHeadStyleMonsterDisplay(builder);
	}

	public static void StartIHeadStyleMonsterDisplay(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EHeadStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMonsterDisplayId(FlatBufferBuilder builder, int monsterDisplayId)
	{
		builder.AddInt(1, monsterDisplayId, 0);
	}

	public static Offset<IHeadStyleMonsterDisplay> EndIHeadStyleMonsterDisplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHeadStyleMonsterDisplay>(builder.EndTable());
	}

	public IHeadStyleMonsterDisplayT UnPack()
	{
		IHeadStyleMonsterDisplayT headStyleMonsterDisplayT = new IHeadStyleMonsterDisplayT();
		UnPackTo(headStyleMonsterDisplayT);
		return headStyleMonsterDisplayT;
	}

	public void UnPackTo(IHeadStyleMonsterDisplayT _o)
	{
		_o.Type = Type;
		_o.MonsterDisplayId = MonsterDisplayId;
	}

	public static Offset<IHeadStyleMonsterDisplay> Pack(FlatBufferBuilder builder, IHeadStyleMonsterDisplayT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHeadStyleMonsterDisplay(builder, _o.Type, _o.MonsterDisplayId);
	}
}
