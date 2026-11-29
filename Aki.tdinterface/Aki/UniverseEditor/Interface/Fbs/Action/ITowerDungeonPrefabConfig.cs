using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITowerDungeonPrefabConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECreatePrefabType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECreatePrefabType.PrefabId;
			}
			return (ECreatePrefabType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Index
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

	public static ITowerDungeonPrefabConfig GetRootAsITowerDungeonPrefabConfig(ByteBuffer _bb)
	{
		return GetRootAsITowerDungeonPrefabConfig(_bb, default);
	}

	public static ITowerDungeonPrefabConfig GetRootAsITowerDungeonPrefabConfig(ByteBuffer _bb, ITowerDungeonPrefabConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITowerDungeonPrefabConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITowerDungeonPrefabConfig> CreateITowerDungeonPrefabConfig(FlatBufferBuilder builder, ECreatePrefabType Type = ECreatePrefabType.PrefabId, int Index = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIndex(builder, Index);
		AddType(builder, Type);
		return EndITowerDungeonPrefabConfig(builder);
	}

	public static void StartITowerDungeonPrefabConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECreatePrefabType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIndex(FlatBufferBuilder builder, int index)
	{
		builder.AddInt(1, index, 0);
	}

	public static Offset<ITowerDungeonPrefabConfig> EndITowerDungeonPrefabConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITowerDungeonPrefabConfig>(builder.EndTable());
	}

	public ITowerDungeonPrefabConfigT UnPack()
	{
		ITowerDungeonPrefabConfigT towerDungeonPrefabConfigT = new ITowerDungeonPrefabConfigT();
		UnPackTo(towerDungeonPrefabConfigT);
		return towerDungeonPrefabConfigT;
	}

	public void UnPackTo(ITowerDungeonPrefabConfigT _o)
	{
		_o.Type = Type;
		_o.Index = Index;
	}

	public static Offset<ITowerDungeonPrefabConfig> Pack(FlatBufferBuilder builder, ITowerDungeonPrefabConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITowerDungeonPrefabConfig(builder, _o.Type, _o.Index);
	}
}
