using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ITrapDefenseMonsterGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public static ITrapDefenseMonsterGroup GetRootAsITrapDefenseMonsterGroup(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseMonsterGroup(_bb, default);
	}

	public static ITrapDefenseMonsterGroup GetRootAsITrapDefenseMonsterGroup(ByteBuffer _bb, ITrapDefenseMonsterGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseMonsterGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrapDefenseMonsterGroup> CreateITrapDefenseMonsterGroup(FlatBufferBuilder builder, int Id = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddId(builder, Id);
		return EndITrapDefenseMonsterGroup(builder);
	}

	public static void StartITrapDefenseMonsterGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static Offset<ITrapDefenseMonsterGroup> EndITrapDefenseMonsterGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseMonsterGroup>(builder.EndTable());
	}

	public ITrapDefenseMonsterGroupT UnPack()
	{
		ITrapDefenseMonsterGroupT trapDefenseMonsterGroupT = new ITrapDefenseMonsterGroupT();
		UnPackTo(trapDefenseMonsterGroupT);
		return trapDefenseMonsterGroupT;
	}

	public void UnPackTo(ITrapDefenseMonsterGroupT _o)
	{
		_o.Id = Id;
	}

	public static Offset<ITrapDefenseMonsterGroup> Pack(FlatBufferBuilder builder, ITrapDefenseMonsterGroupT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrapDefenseMonsterGroup(builder, _o.Id);
	}
}
