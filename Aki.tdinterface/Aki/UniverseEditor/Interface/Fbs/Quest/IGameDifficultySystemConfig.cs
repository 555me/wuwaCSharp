using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IGameDifficultySystemConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableSystemType.GradingSystem;
			}
			return (EEnableSystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGameDifficultySystemConfig GetRootAsIGameDifficultySystemConfig(ByteBuffer _bb)
	{
		return GetRootAsIGameDifficultySystemConfig(_bb, default);
	}

	public static IGameDifficultySystemConfig GetRootAsIGameDifficultySystemConfig(ByteBuffer _bb, IGameDifficultySystemConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameDifficultySystemConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGameDifficultySystemConfig> CreateIGameDifficultySystemConfig(FlatBufferBuilder builder, EEnableSystemType Type = EEnableSystemType.GradingSystem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGameDifficultySystemConfig(builder);
	}

	public static void StartIGameDifficultySystemConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGameDifficultySystemConfig> EndIGameDifficultySystemConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGameDifficultySystemConfig>(builder.EndTable());
	}

	public IGameDifficultySystemConfigT UnPack()
	{
		IGameDifficultySystemConfigT gameDifficultySystemConfigT = new IGameDifficultySystemConfigT();
		UnPackTo(gameDifficultySystemConfigT);
		return gameDifficultySystemConfigT;
	}

	public void UnPackTo(IGameDifficultySystemConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGameDifficultySystemConfig> Pack(FlatBufferBuilder builder, IGameDifficultySystemConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGameDifficultySystemConfig(builder, _o.Type);
	}
}
