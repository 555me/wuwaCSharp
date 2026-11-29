using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IFollowShooterAbilityType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowShooterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowShooterType.JellyFish;
			}
			return (EFollowShooterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowShooterAbilityType GetRootAsIFollowShooterAbilityType(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterAbilityType(_bb, default);
	}

	public static IFollowShooterAbilityType GetRootAsIFollowShooterAbilityType(ByteBuffer _bb, IFollowShooterAbilityType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterAbilityType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowShooterAbilityType> CreateIFollowShooterAbilityType(FlatBufferBuilder builder, EFollowShooterType Type = EFollowShooterType.JellyFish)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFollowShooterAbilityType(builder);
	}

	public static void StartIFollowShooterAbilityType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowShooterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFollowShooterAbilityType> EndIFollowShooterAbilityType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterAbilityType>(builder.EndTable());
	}

	public IFollowShooterAbilityTypeT UnPack()
	{
		IFollowShooterAbilityTypeT followShooterAbilityTypeT = new IFollowShooterAbilityTypeT();
		UnPackTo(followShooterAbilityTypeT);
		return followShooterAbilityTypeT;
	}

	public void UnPackTo(IFollowShooterAbilityTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFollowShooterAbilityType> Pack(FlatBufferBuilder builder, IFollowShooterAbilityTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFollowShooterAbilityType(builder, _o.Type);
	}
}
