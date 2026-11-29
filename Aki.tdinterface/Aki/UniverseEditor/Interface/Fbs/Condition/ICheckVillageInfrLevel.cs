using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckVillageInfrLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Level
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

	public static ICheckVillageInfrLevel GetRootAsICheckVillageInfrLevel(ByteBuffer _bb)
	{
		return GetRootAsICheckVillageInfrLevel(_bb, default);
	}

	public static ICheckVillageInfrLevel GetRootAsICheckVillageInfrLevel(ByteBuffer _bb, ICheckVillageInfrLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckVillageInfrLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckVillageInfrLevel> CreateICheckVillageInfrLevel(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int Level = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevel(builder, Level);
		AddType(builder, Type);
		return EndICheckVillageInfrLevel(builder);
	}

	public static void StartICheckVillageInfrLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevel(FlatBufferBuilder builder, int level)
	{
		builder.AddInt(1, level, 0);
	}

	public static Offset<ICheckVillageInfrLevel> EndICheckVillageInfrLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckVillageInfrLevel>(builder.EndTable());
	}

	public ICheckVillageInfrLevelT UnPack()
	{
		ICheckVillageInfrLevelT checkVillageInfrLevelT = new ICheckVillageInfrLevelT();
		UnPackTo(checkVillageInfrLevelT);
		return checkVillageInfrLevelT;
	}

	public void UnPackTo(ICheckVillageInfrLevelT _o)
	{
		_o.Type = Type;
		_o.Level = Level;
	}

	public static Offset<ICheckVillageInfrLevel> Pack(FlatBufferBuilder builder, ICheckVillageInfrLevelT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckVillageInfrLevel(builder, _o.Type, _o.Level);
	}
}
