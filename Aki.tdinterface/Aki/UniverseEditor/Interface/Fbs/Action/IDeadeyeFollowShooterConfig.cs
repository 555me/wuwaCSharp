using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDeadeyeFollowShooterConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string DeadeyeShooterDa
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IDeadeyeFollowShooterConfig GetRootAsIDeadeyeFollowShooterConfig(ByteBuffer _bb)
	{
		return GetRootAsIDeadeyeFollowShooterConfig(_bb, default);
	}

	public static IDeadeyeFollowShooterConfig GetRootAsIDeadeyeFollowShooterConfig(ByteBuffer _bb, IDeadeyeFollowShooterConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDeadeyeFollowShooterConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDeadeyeShooterDaBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetDeadeyeShooterDaArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IDeadeyeFollowShooterConfig> CreateIDeadeyeFollowShooterConfig(FlatBufferBuilder builder, StringOffset DeadeyeShooterDaOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddDeadeyeShooterDa(builder, DeadeyeShooterDaOffset);
		return EndIDeadeyeFollowShooterConfig(builder);
	}

	public static void StartIDeadeyeFollowShooterConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddDeadeyeShooterDa(FlatBufferBuilder builder, StringOffset deadeyeShooterDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, deadeyeShooterDaOffset.Value, 0);
	}

	public static Offset<IDeadeyeFollowShooterConfig> EndIDeadeyeFollowShooterConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDeadeyeFollowShooterConfig>(builder.EndTable());
	}

	public IDeadeyeFollowShooterConfigT UnPack()
	{
		IDeadeyeFollowShooterConfigT deadeyeFollowShooterConfigT = new IDeadeyeFollowShooterConfigT();
		UnPackTo(deadeyeFollowShooterConfigT);
		return deadeyeFollowShooterConfigT;
	}

	public void UnPackTo(IDeadeyeFollowShooterConfigT _o)
	{
		_o.DeadeyeShooterDa = DeadeyeShooterDa;
	}

	public static Offset<IDeadeyeFollowShooterConfig> Pack(FlatBufferBuilder builder, IDeadeyeFollowShooterConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset deadeyeShooterDaOffset = ((_o.DeadeyeShooterDa == null) ? default(StringOffset) : builder.CreateString(_o.DeadeyeShooterDa));
		return CreateIDeadeyeFollowShooterConfig(builder, deadeyeShooterDaOffset);
	}
}
