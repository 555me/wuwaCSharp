using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckVillageInfrTreeBuildState : IFlatbufferObject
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

	public int Id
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

	public static ICheckVillageInfrTreeBuildState GetRootAsICheckVillageInfrTreeBuildState(ByteBuffer _bb)
	{
		return GetRootAsICheckVillageInfrTreeBuildState(_bb, default);
	}

	public static ICheckVillageInfrTreeBuildState GetRootAsICheckVillageInfrTreeBuildState(ByteBuffer _bb, ICheckVillageInfrTreeBuildState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckVillageInfrTreeBuildState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckVillageInfrTreeBuildState> CreateICheckVillageInfrTreeBuildState(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int Id = 0, bool IsBuilt = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddId(builder, Id);
		AddIsBuilt(builder, IsBuilt);
		AddType(builder, Type);
		return EndICheckVillageInfrTreeBuildState(builder);
	}

	public static void StartICheckVillageInfrTreeBuildState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddIsBuilt(FlatBufferBuilder builder, bool isBuilt)
	{
		builder.AddBool(2, isBuilt, false);
	}

	public static Offset<ICheckVillageInfrTreeBuildState> EndICheckVillageInfrTreeBuildState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckVillageInfrTreeBuildState>(builder.EndTable());
	}

	public ICheckVillageInfrTreeBuildStateT UnPack()
	{
		ICheckVillageInfrTreeBuildStateT checkVillageInfrTreeBuildStateT = new ICheckVillageInfrTreeBuildStateT();
		UnPackTo(checkVillageInfrTreeBuildStateT);
		return checkVillageInfrTreeBuildStateT;
	}

	public void UnPackTo(ICheckVillageInfrTreeBuildStateT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.IsBuilt = IsBuilt;
	}

	public static Offset<ICheckVillageInfrTreeBuildState> Pack(FlatBufferBuilder builder, ICheckVillageInfrTreeBuildStateT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckVillageInfrTreeBuildState(builder, _o.Type, _o.Id, _o.IsBuilt);
	}
}
