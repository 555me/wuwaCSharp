using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IChantConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ChantTime
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ChantCameraShake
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

	public string ChantCameraStateTag
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IChantConfig GetRootAsIChantConfig(ByteBuffer _bb)
	{
		return GetRootAsIChantConfig(_bb, default);
	}

	public static IChantConfig GetRootAsIChantConfig(ByteBuffer _bb, IChantConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChantConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetChantCameraShakeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetChantCameraShakeArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetChantCameraStateTagBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetChantCameraStateTagArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IChantConfig> CreateIChantConfig(FlatBufferBuilder builder, int ChantTime = 0, StringOffset ChantCameraShakeOffset = default(StringOffset), StringOffset ChantCameraStateTagOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddChantCameraStateTag(builder, ChantCameraStateTagOffset);
		AddChantCameraShake(builder, ChantCameraShakeOffset);
		AddChantTime(builder, ChantTime);
		return EndIChantConfig(builder);
	}

	public static void StartIChantConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddChantTime(FlatBufferBuilder builder, int chantTime)
	{
		builder.AddInt(0, chantTime, 0);
	}

	public static void AddChantCameraShake(FlatBufferBuilder builder, StringOffset chantCameraShakeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, chantCameraShakeOffset.Value, 0);
	}

	public static void AddChantCameraStateTag(FlatBufferBuilder builder, StringOffset chantCameraStateTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, chantCameraStateTagOffset.Value, 0);
	}

	public static Offset<IChantConfig> EndIChantConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChantConfig>(builder.EndTable());
	}

	public IChantConfigT UnPack()
	{
		IChantConfigT chantConfigT = new IChantConfigT();
		UnPackTo(chantConfigT);
		return chantConfigT;
	}

	public void UnPackTo(IChantConfigT _o)
	{
		_o.ChantTime = ChantTime;
		_o.ChantCameraShake = ChantCameraShake;
		_o.ChantCameraStateTag = ChantCameraStateTag;
	}

	public static Offset<IChantConfig> Pack(FlatBufferBuilder builder, IChantConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset chantCameraShakeOffset = ((_o.ChantCameraShake == null) ? default(StringOffset) : builder.CreateString(_o.ChantCameraShake));
		StringOffset chantCameraStateTagOffset = ((_o.ChantCameraStateTag == null) ? default(StringOffset) : builder.CreateString(_o.ChantCameraStateTag));
		return CreateIChantConfig(builder, _o.ChantTime, chantCameraShakeOffset, chantCameraStateTagOffset);
	}
}
