using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckRoadBuildState : IFlatbufferObject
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

	public int RoadId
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

	public static ICheckRoadBuildState GetRootAsICheckRoadBuildState(ByteBuffer _bb)
	{
		return GetRootAsICheckRoadBuildState(_bb, default);
	}

	public static ICheckRoadBuildState GetRootAsICheckRoadBuildState(ByteBuffer _bb, ICheckRoadBuildState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckRoadBuildState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckRoadBuildState> CreateICheckRoadBuildState(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int RoadId = 0, bool IsBuilt = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRoadId(builder, RoadId);
		AddIsBuilt(builder, IsBuilt);
		AddType(builder, Type);
		return EndICheckRoadBuildState(builder);
	}

	public static void StartICheckRoadBuildState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRoadId(FlatBufferBuilder builder, int roadId)
	{
		builder.AddInt(1, roadId, 0);
	}

	public static void AddIsBuilt(FlatBufferBuilder builder, bool isBuilt)
	{
		builder.AddBool(2, isBuilt, false);
	}

	public static Offset<ICheckRoadBuildState> EndICheckRoadBuildState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckRoadBuildState>(builder.EndTable());
	}

	public ICheckRoadBuildStateT UnPack()
	{
		ICheckRoadBuildStateT checkRoadBuildStateT = new ICheckRoadBuildStateT();
		UnPackTo(checkRoadBuildStateT);
		return checkRoadBuildStateT;
	}

	public void UnPackTo(ICheckRoadBuildStateT _o)
	{
		_o.Type = Type;
		_o.RoadId = RoadId;
		_o.IsBuilt = IsBuilt;
	}

	public static Offset<ICheckRoadBuildState> Pack(FlatBufferBuilder builder, ICheckRoadBuildStateT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckRoadBuildState(builder, _o.Type, _o.RoadId, _o.IsBuilt);
	}
}
