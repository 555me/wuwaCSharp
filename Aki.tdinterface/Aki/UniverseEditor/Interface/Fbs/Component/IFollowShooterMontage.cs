using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowShooterMontage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowShooterMontageType Name
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowShooterMontageType.Born;
			}
			return (EFollowShooterMontageType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowShooterMontage GetRootAsIFollowShooterMontage(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterMontage(_bb, default);
	}

	public static IFollowShooterMontage GetRootAsIFollowShooterMontage(ByteBuffer _bb, IFollowShooterMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFollowShooterMontage> CreateIFollowShooterMontage(FlatBufferBuilder builder, EFollowShooterMontageType Name = EFollowShooterMontageType.Born, StringOffset PathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPath(builder, PathOffset);
		AddName(builder, Name);
		return EndIFollowShooterMontage(builder);
	}

	public static void StartIFollowShooterMontage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddName(FlatBufferBuilder builder, EFollowShooterMontageType name)
	{
		builder.AddByte(0, (byte)name, (byte)0);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pathOffset.Value, 0);
	}

	public static Offset<IFollowShooterMontage> EndIFollowShooterMontage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterMontage>(builder.EndTable());
	}

	public IFollowShooterMontageT UnPack()
	{
		IFollowShooterMontageT followShooterMontageT = new IFollowShooterMontageT();
		UnPackTo(followShooterMontageT);
		return followShooterMontageT;
	}

	public void UnPackTo(IFollowShooterMontageT _o)
	{
		_o.Name = Name;
		_o.Path = Path;
	}

	public static Offset<IFollowShooterMontage> Pack(FlatBufferBuilder builder, IFollowShooterMontageT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		return CreateIFollowShooterMontage(builder, _o.Name, pathOffset);
	}
}
