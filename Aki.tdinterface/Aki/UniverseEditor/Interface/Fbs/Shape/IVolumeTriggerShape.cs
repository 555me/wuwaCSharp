using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IVolumeTriggerShape : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerShape.Box;
			}
			return (ETriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string VolumeKey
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

	public static IVolumeTriggerShape GetRootAsIVolumeTriggerShape(ByteBuffer _bb)
	{
		return GetRootAsIVolumeTriggerShape(_bb, default);
	}

	public static IVolumeTriggerShape GetRootAsIVolumeTriggerShape(ByteBuffer _bb, IVolumeTriggerShape obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVolumeTriggerShape __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetVolumeKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetVolumeKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IVolumeTriggerShape> CreateIVolumeTriggerShape(FlatBufferBuilder builder, ETriggerShape Type = ETriggerShape.Box, StringOffset VolumeKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddVolumeKey(builder, VolumeKeyOffset);
		AddType(builder, Type);
		return EndIVolumeTriggerShape(builder);
	}

	public static void StartIVolumeTriggerShape(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETriggerShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVolumeKey(FlatBufferBuilder builder, StringOffset volumeKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, volumeKeyOffset.Value, 0);
	}

	public static Offset<IVolumeTriggerShape> EndIVolumeTriggerShape(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVolumeTriggerShape>(builder.EndTable());
	}

	public IVolumeTriggerShapeT UnPack()
	{
		IVolumeTriggerShapeT volumeTriggerShapeT = new IVolumeTriggerShapeT();
		UnPackTo(volumeTriggerShapeT);
		return volumeTriggerShapeT;
	}

	public void UnPackTo(IVolumeTriggerShapeT _o)
	{
		_o.Type = Type;
		_o.VolumeKey = VolumeKey;
	}

	public static Offset<IVolumeTriggerShape> Pack(FlatBufferBuilder builder, IVolumeTriggerShapeT _o)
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
		StringOffset volumeKeyOffset = ((_o.VolumeKey == null) ? default(StringOffset) : builder.CreateString(_o.VolumeKey));
		return CreateIVolumeTriggerShape(builder, _o.Type, volumeKeyOffset);
	}
}
