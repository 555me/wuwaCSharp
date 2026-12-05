using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IAutomaticRewardParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayRewardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayRewardType.None;
			}
			return (ELevelPlayRewardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RewardId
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

	public int FirstRewardId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IAutomaticRewardParam GetRootAsIAutomaticRewardParam(ByteBuffer _bb)
	{
		return GetRootAsIAutomaticRewardParam(_bb, default);
	}

	public static IAutomaticRewardParam GetRootAsIAutomaticRewardParam(ByteBuffer _bb, IAutomaticRewardParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAutomaticRewardParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAutomaticRewardParam> CreateIAutomaticRewardParam(FlatBufferBuilder builder, ELevelPlayRewardType Type = ELevelPlayRewardType.None, int RewardId = 0, int FirstRewardId = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFirstRewardId(builder, FirstRewardId);
		AddRewardId(builder, RewardId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIAutomaticRewardParam(builder);
	}

	public static void StartIAutomaticRewardParam(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRewardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRewardId(FlatBufferBuilder builder, int rewardId)
	{
		builder.AddInt(1, rewardId, 0);
	}

	public static void AddFirstRewardId(FlatBufferBuilder builder, int firstRewardId)
	{
		builder.AddInt(2, firstRewardId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IAutomaticRewardParam> EndIAutomaticRewardParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAutomaticRewardParam>(builder.EndTable());
	}

	public IAutomaticRewardParamT UnPack()
	{
		IAutomaticRewardParamT automaticRewardParamT = new IAutomaticRewardParamT();
		UnPackTo(automaticRewardParamT);
		return automaticRewardParamT;
	}

	public void UnPackTo(IAutomaticRewardParamT _o)
	{
		_o.Type = Type;
		_o.RewardId = RewardId;
		_o.FirstRewardId = FirstRewardId;
		_o.NullMask = NullMask;
	}

	public static Offset<IAutomaticRewardParam> Pack(FlatBufferBuilder builder, IAutomaticRewardParamT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAutomaticRewardParam(builder, _o.Type, _o.RewardId, _o.FirstRewardId, _o.NullMask);
	}
}
