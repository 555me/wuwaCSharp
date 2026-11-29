using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpwanMonsterMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnMonsterConstraint Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnMonsterConstraint.CharacterForwardAnnularSector;
			}
			return (ESpawnMonsterConstraint)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpwanMonsterMode GetRootAsISpwanMonsterMode(ByteBuffer _bb)
	{
		return GetRootAsISpwanMonsterMode(_bb, default);
	}

	public static ISpwanMonsterMode GetRootAsISpwanMonsterMode(ByteBuffer _bb, ISpwanMonsterMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpwanMonsterMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpwanMonsterMode> CreateISpwanMonsterMode(FlatBufferBuilder builder, ESpawnMonsterConstraint Type = ESpawnMonsterConstraint.CharacterForwardAnnularSector)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISpwanMonsterMode(builder);
	}

	public static void StartISpwanMonsterMode(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnMonsterConstraint type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISpwanMonsterMode> EndISpwanMonsterMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpwanMonsterMode>(builder.EndTable());
	}

	public ISpwanMonsterModeT UnPack()
	{
		ISpwanMonsterModeT spwanMonsterModeT = new ISpwanMonsterModeT();
		UnPackTo(spwanMonsterModeT);
		return spwanMonsterModeT;
	}

	public void UnPackTo(ISpwanMonsterModeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISpwanMonsterMode> Pack(FlatBufferBuilder builder, ISpwanMonsterModeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpwanMonsterMode(builder, _o.Type);
	}
}
