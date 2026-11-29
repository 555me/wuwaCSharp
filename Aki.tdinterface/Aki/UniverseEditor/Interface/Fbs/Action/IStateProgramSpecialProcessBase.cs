using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStateProgramSpecialProcessBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStateProgramSpecialProcessBase GetRootAsIStateProgramSpecialProcessBase(ByteBuffer _bb)
	{
		return GetRootAsIStateProgramSpecialProcessBase(_bb, default);
	}

	public static IStateProgramSpecialProcessBase GetRootAsIStateProgramSpecialProcessBase(ByteBuffer _bb, IStateProgramSpecialProcessBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateProgramSpecialProcessBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStateProgramSpecialProcessBase> CreateIStateProgramSpecialProcessBase(FlatBufferBuilder builder, ELogicProgramSpecialProcess Type = ELogicProgramSpecialProcess.ChangeTeamOptimization)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIStateProgramSpecialProcessBase(builder);
	}

	public static void StartIStateProgramSpecialProcessBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELogicProgramSpecialProcess type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IStateProgramSpecialProcessBase> EndIStateProgramSpecialProcessBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStateProgramSpecialProcessBase>(builder.EndTable());
	}

	public IStateProgramSpecialProcessBaseT UnPack()
	{
		IStateProgramSpecialProcessBaseT stateProgramSpecialProcessBaseT = new IStateProgramSpecialProcessBaseT();
		UnPackTo(stateProgramSpecialProcessBaseT);
		return stateProgramSpecialProcessBaseT;
	}

	public void UnPackTo(IStateProgramSpecialProcessBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IStateProgramSpecialProcessBase> Pack(FlatBufferBuilder builder, IStateProgramSpecialProcessBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStateProgramSpecialProcessBase(builder, _o.Type);
	}
}
