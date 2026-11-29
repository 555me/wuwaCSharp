using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowShooterConfig : IFlatbufferObject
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

	public static IFollowShooterConfig GetRootAsIFollowShooterConfig(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterConfig(_bb, default);
	}

	public static IFollowShooterConfig GetRootAsIFollowShooterConfig(ByteBuffer _bb, IFollowShooterConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowShooterConfig> CreateIFollowShooterConfig(FlatBufferBuilder builder, EFollowShooterType Type = EFollowShooterType.JellyFish)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFollowShooterConfig(builder);
	}

	public static void StartIFollowShooterConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowShooterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFollowShooterConfig> EndIFollowShooterConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterConfig>(builder.EndTable());
	}

	public IFollowShooterConfigT UnPack()
	{
		IFollowShooterConfigT followShooterConfigT = new IFollowShooterConfigT();
		UnPackTo(followShooterConfigT);
		return followShooterConfigT;
	}

	public void UnPackTo(IFollowShooterConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFollowShooterConfig> Pack(FlatBufferBuilder builder, IFollowShooterConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFollowShooterConfig(builder, _o.Type);
	}
}
