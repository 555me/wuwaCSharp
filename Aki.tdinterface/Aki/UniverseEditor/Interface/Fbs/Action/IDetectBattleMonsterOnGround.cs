using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDetectBattleMonsterOnGround : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDetectBattleTagType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDetectBattleTagType.MonsterOnTheGround;
			}
			return (EDetectBattleTagType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDetectBattleMonsterOnGround GetRootAsIDetectBattleMonsterOnGround(ByteBuffer _bb)
	{
		return GetRootAsIDetectBattleMonsterOnGround(_bb, default);
	}

	public static IDetectBattleMonsterOnGround GetRootAsIDetectBattleMonsterOnGround(ByteBuffer _bb, IDetectBattleMonsterOnGround obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDetectBattleMonsterOnGround __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDetectBattleMonsterOnGround> CreateIDetectBattleMonsterOnGround(FlatBufferBuilder builder, EDetectBattleTagType Type = EDetectBattleTagType.MonsterOnTheGround)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDetectBattleMonsterOnGround(builder);
	}

	public static void StartIDetectBattleMonsterOnGround(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDetectBattleTagType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDetectBattleMonsterOnGround> EndIDetectBattleMonsterOnGround(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDetectBattleMonsterOnGround>(builder.EndTable());
	}

	public IDetectBattleMonsterOnGroundT UnPack()
	{
		IDetectBattleMonsterOnGroundT detectBattleMonsterOnGroundT = new IDetectBattleMonsterOnGroundT();
		UnPackTo(detectBattleMonsterOnGroundT);
		return detectBattleMonsterOnGroundT;
	}

	public void UnPackTo(IDetectBattleMonsterOnGroundT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDetectBattleMonsterOnGround> Pack(FlatBufferBuilder builder, IDetectBattleMonsterOnGroundT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDetectBattleMonsterOnGround(builder, _o.Type);
	}
}
