using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDungeonHasSaveConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DungeonId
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

	public bool IsHasSaveConfig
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

	public static ICheckDungeonHasSaveConfig GetRootAsICheckDungeonHasSaveConfig(ByteBuffer _bb)
	{
		return GetRootAsICheckDungeonHasSaveConfig(_bb, default);
	}

	public static ICheckDungeonHasSaveConfig GetRootAsICheckDungeonHasSaveConfig(ByteBuffer _bb, ICheckDungeonHasSaveConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDungeonHasSaveConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDungeonHasSaveConfig> CreateICheckDungeonHasSaveConfig(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int DungeonId = 0, bool IsHasSaveConfig = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDungeonId(builder, DungeonId);
		AddIsHasSaveConfig(builder, IsHasSaveConfig);
		AddType(builder, Type);
		return EndICheckDungeonHasSaveConfig(builder);
	}

	public static void StartICheckDungeonHasSaveConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(1, dungeonId, 0);
	}

	public static void AddIsHasSaveConfig(FlatBufferBuilder builder, bool isHasSaveConfig)
	{
		builder.AddBool(2, isHasSaveConfig, false);
	}

	public static Offset<ICheckDungeonHasSaveConfig> EndICheckDungeonHasSaveConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDungeonHasSaveConfig>(builder.EndTable());
	}

	public ICheckDungeonHasSaveConfigT UnPack()
	{
		ICheckDungeonHasSaveConfigT checkDungeonHasSaveConfigT = new ICheckDungeonHasSaveConfigT();
		UnPackTo(checkDungeonHasSaveConfigT);
		return checkDungeonHasSaveConfigT;
	}

	public void UnPackTo(ICheckDungeonHasSaveConfigT _o)
	{
		_o.Type = Type;
		_o.DungeonId = DungeonId;
		_o.IsHasSaveConfig = IsHasSaveConfig;
	}

	public static Offset<ICheckDungeonHasSaveConfig> Pack(FlatBufferBuilder builder, ICheckDungeonHasSaveConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDungeonHasSaveConfig(builder, _o.Type, _o.DungeonId, _o.IsHasSaveConfig);
	}
}
