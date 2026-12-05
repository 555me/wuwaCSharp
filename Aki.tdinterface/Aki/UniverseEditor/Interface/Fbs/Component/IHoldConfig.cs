using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHoldConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int HoldSwingFreq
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

	public int HoldAngularVelocity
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

	public IVectorInfo? HoldRotation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? HoldOffset
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? SecondaryOffset
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int HoldSwingRange
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string HoldCameraShake
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HoldCameraStateTag
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IHoldConfig GetRootAsIHoldConfig(ByteBuffer _bb)
	{
		return GetRootAsIHoldConfig(_bb, default);
	}

	public static IHoldConfig GetRootAsIHoldConfig(ByteBuffer _bb, IHoldConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHoldConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetHoldCameraShakeBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetHoldCameraShakeArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public Span<byte> GetHoldCameraStateTagBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetHoldCameraStateTagArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public static Offset<IHoldConfig> CreateIHoldConfig(FlatBufferBuilder builder, int HoldSwingFreq = 0, int HoldAngularVelocity = 0, Offset<IVectorInfo> HoldRotationOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> HoldOffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> SecondaryOffsetOffset = default(Offset<IVectorInfo>), int HoldSwingRange = 0, StringOffset HoldCameraShakeOffset = default(StringOffset), StringOffset HoldCameraStateTagOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddHoldCameraStateTag(builder, HoldCameraStateTagOffset);
		AddHoldCameraShake(builder, HoldCameraShakeOffset);
		AddHoldSwingRange(builder, HoldSwingRange);
		AddSecondaryOffset(builder, SecondaryOffsetOffset);
		AddHoldOffset(builder, HoldOffsetOffset);
		AddHoldRotation(builder, HoldRotationOffset);
		AddHoldAngularVelocity(builder, HoldAngularVelocity);
		AddHoldSwingFreq(builder, HoldSwingFreq);
		return EndIHoldConfig(builder);
	}

	public static void StartIHoldConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddHoldSwingFreq(FlatBufferBuilder builder, int holdSwingFreq)
	{
		builder.AddInt(0, holdSwingFreq, 0);
	}

	public static void AddHoldAngularVelocity(FlatBufferBuilder builder, int holdAngularVelocity)
	{
		builder.AddInt(1, holdAngularVelocity, 0);
	}

	public static void AddHoldRotation(FlatBufferBuilder builder, Offset<IVectorInfo> holdRotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, holdRotationOffset.Value, 0);
	}

	public static void AddHoldOffset(FlatBufferBuilder builder, Offset<IVectorInfo> holdOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, holdOffsetOffset.Value, 0);
	}

	public static void AddSecondaryOffset(FlatBufferBuilder builder, Offset<IVectorInfo> secondaryOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, secondaryOffsetOffset.Value, 0);
	}

	public static void AddHoldSwingRange(FlatBufferBuilder builder, int holdSwingRange)
	{
		builder.AddInt(5, holdSwingRange, 0);
	}

	public static void AddHoldCameraShake(FlatBufferBuilder builder, StringOffset holdCameraShakeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, holdCameraShakeOffset.Value, 0);
	}

	public static void AddHoldCameraStateTag(FlatBufferBuilder builder, StringOffset holdCameraStateTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, holdCameraStateTagOffset.Value, 0);
	}

	public static Offset<IHoldConfig> EndIHoldConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHoldConfig>(builder.EndTable());
	}

	public IHoldConfigT UnPack()
	{
		IHoldConfigT holdConfigT = new IHoldConfigT();
		UnPackTo(holdConfigT);
		return holdConfigT;
	}

	public void UnPackTo(IHoldConfigT _o)
	{
		_o.HoldSwingFreq = HoldSwingFreq;
		_o.HoldAngularVelocity = HoldAngularVelocity;
		_o.HoldRotation = (HoldRotation.HasValue ? HoldRotation.Value.UnPack() : null);
		_o.HoldOffset = (HoldOffset.HasValue ? HoldOffset.Value.UnPack() : null);
		_o.SecondaryOffset = (SecondaryOffset.HasValue ? SecondaryOffset.Value.UnPack() : null);
		_o.HoldSwingRange = HoldSwingRange;
		_o.HoldCameraShake = HoldCameraShake;
		_o.HoldCameraStateTag = HoldCameraStateTag;
	}

	public static Offset<IHoldConfig> Pack(FlatBufferBuilder builder, IHoldConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> holdRotationOffset = ((_o.HoldRotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.HoldRotation));
		Offset<IVectorInfo> holdOffsetOffset = ((_o.HoldOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.HoldOffset));
		Offset<IVectorInfo> secondaryOffsetOffset = ((_o.SecondaryOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.SecondaryOffset));
		StringOffset holdCameraShakeOffset = ((_o.HoldCameraShake == null) ? default(StringOffset) : builder.CreateString(_o.HoldCameraShake));
		StringOffset holdCameraStateTagOffset = ((_o.HoldCameraStateTag == null) ? default(StringOffset) : builder.CreateString(_o.HoldCameraStateTag));
		return CreateIHoldConfig(builder, _o.HoldSwingFreq, _o.HoldAngularVelocity, holdRotationOffset, holdOffsetOffset, secondaryOffsetOffset, _o.HoldSwingRange, holdCameraShakeOffset, holdCameraStateTagOffset);
	}
}
