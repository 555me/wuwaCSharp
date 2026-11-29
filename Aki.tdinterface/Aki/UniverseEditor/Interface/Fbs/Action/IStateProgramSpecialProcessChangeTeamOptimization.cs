using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStateProgramSpecialProcessChangeTeamOptimization : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELogicProgramSpecialProcess Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELogicProgramSpecialProcess.ChangeTeamOptimization;
			}
			return (ELogicProgramSpecialProcess)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsOpenBlackScreen
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStateProgramSpecialProcessChangeTeamOptimization GetRootAsIStateProgramSpecialProcessChangeTeamOptimization(ByteBuffer _bb)
	{
		return GetRootAsIStateProgramSpecialProcessChangeTeamOptimization(_bb, default);
	}

	public static IStateProgramSpecialProcessChangeTeamOptimization GetRootAsIStateProgramSpecialProcessChangeTeamOptimization(ByteBuffer _bb, IStateProgramSpecialProcessChangeTeamOptimization obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateProgramSpecialProcessChangeTeamOptimization __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStateProgramSpecialProcessChangeTeamOptimization> CreateIStateProgramSpecialProcessChangeTeamOptimization(FlatBufferBuilder builder, ELogicProgramSpecialProcess Type = ELogicProgramSpecialProcess.ChangeTeamOptimization, bool IsOpenBlackScreen = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddIsOpenBlackScreen(builder, IsOpenBlackScreen);
		AddType(builder, Type);
		return EndIStateProgramSpecialProcessChangeTeamOptimization(builder);
	}

	public static void StartIStateProgramSpecialProcessChangeTeamOptimization(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELogicProgramSpecialProcess type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsOpenBlackScreen(FlatBufferBuilder builder, bool isOpenBlackScreen)
	{
		builder.AddBool(1, isOpenBlackScreen, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IStateProgramSpecialProcessChangeTeamOptimization> EndIStateProgramSpecialProcessChangeTeamOptimization(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStateProgramSpecialProcessChangeTeamOptimization>(builder.EndTable());
	}

	public IStateProgramSpecialProcessChangeTeamOptimizationT UnPack()
	{
		IStateProgramSpecialProcessChangeTeamOptimizationT stateProgramSpecialProcessChangeTeamOptimizationT = new IStateProgramSpecialProcessChangeTeamOptimizationT();
		UnPackTo(stateProgramSpecialProcessChangeTeamOptimizationT);
		return stateProgramSpecialProcessChangeTeamOptimizationT;
	}

	public void UnPackTo(IStateProgramSpecialProcessChangeTeamOptimizationT _o)
	{
		_o.Type = Type;
		_o.IsOpenBlackScreen = IsOpenBlackScreen;
		_o.NullMask = NullMask;
	}

	public static Offset<IStateProgramSpecialProcessChangeTeamOptimization> Pack(FlatBufferBuilder builder, IStateProgramSpecialProcessChangeTeamOptimizationT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStateProgramSpecialProcessChangeTeamOptimization(builder, _o.Type, _o.IsOpenBlackScreen, _o.NullMask);
	}
}
