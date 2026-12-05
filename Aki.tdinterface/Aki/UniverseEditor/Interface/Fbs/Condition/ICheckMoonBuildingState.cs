using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckMoonBuildingState : IFlatbufferObject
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

	public int BuildingId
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

	public bool IsBuilt
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckMoonBuildingState GetRootAsICheckMoonBuildingState(ByteBuffer _bb)
	{
		return GetRootAsICheckMoonBuildingState(_bb, default);
	}

	public static ICheckMoonBuildingState GetRootAsICheckMoonBuildingState(ByteBuffer _bb, ICheckMoonBuildingState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckMoonBuildingState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckMoonBuildingState> CreateICheckMoonBuildingState(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int BuildingId = 0, bool IsBuilt = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBuildingId(builder, BuildingId);
		AddIsBuilt(builder, IsBuilt);
		AddType(builder, Type);
		return EndICheckMoonBuildingState(builder);
	}

	public static void StartICheckMoonBuildingState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBuildingId(FlatBufferBuilder builder, int buildingId)
	{
		builder.AddInt(1, buildingId, 0);
	}

	public static void AddIsBuilt(FlatBufferBuilder builder, bool isBuilt)
	{
		builder.AddBool(2, isBuilt, false);
	}

	public static Offset<ICheckMoonBuildingState> EndICheckMoonBuildingState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckMoonBuildingState>(builder.EndTable());
	}

	public ICheckMoonBuildingStateT UnPack()
	{
		ICheckMoonBuildingStateT checkMoonBuildingStateT = new ICheckMoonBuildingStateT();
		UnPackTo(checkMoonBuildingStateT);
		return checkMoonBuildingStateT;
	}

	public void UnPackTo(ICheckMoonBuildingStateT _o)
	{
		_o.Type = Type;
		_o.BuildingId = BuildingId;
		_o.IsBuilt = IsBuilt;
	}

	public static Offset<ICheckMoonBuildingState> Pack(FlatBufferBuilder builder, ICheckMoonBuildingStateT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckMoonBuildingState(builder, _o.Type, _o.BuildingId, _o.IsBuilt);
	}
}
