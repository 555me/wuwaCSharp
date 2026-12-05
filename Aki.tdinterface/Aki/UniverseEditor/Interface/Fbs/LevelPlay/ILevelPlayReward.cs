using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayReward : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelPlayReward GetRootAsILevelPlayReward(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayReward(_bb, default);
	}

	public static ILevelPlayReward GetRootAsILevelPlayReward(ByteBuffer _bb, ILevelPlayReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayReward> CreateILevelPlayReward(FlatBufferBuilder builder, ELevelPlayRewardType Type = ELevelPlayRewardType.None)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILevelPlayReward(builder);
	}

	public static void StartILevelPlayReward(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRewardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILevelPlayReward> EndILevelPlayReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayReward>(builder.EndTable());
	}

	public ILevelPlayRewardT UnPack()
	{
		ILevelPlayRewardT levelPlayRewardT = new ILevelPlayRewardT();
		UnPackTo(levelPlayRewardT);
		return levelPlayRewardT;
	}

	public void UnPackTo(ILevelPlayRewardT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILevelPlayReward> Pack(FlatBufferBuilder builder, ILevelPlayRewardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelPlayReward(builder, _o.Type);
	}
}
