using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPrefabCompTransform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ReferenceActorKey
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

	public IPrefabCompTransformItem? Location
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPrefabCompTransformItem).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPrefabCompTransformItem? Rotation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPrefabCompTransformItem).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPrefabCompTransformItem? Scale
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPrefabCompTransformItem).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPrefabCompTransform GetRootAsIPrefabCompTransform(ByteBuffer _bb)
	{
		return GetRootAsIPrefabCompTransform(_bb, default);
	}

	public static IPrefabCompTransform GetRootAsIPrefabCompTransform(ByteBuffer _bb, IPrefabCompTransform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPrefabCompTransform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetReferenceActorKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetReferenceActorKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IPrefabCompTransform> CreateIPrefabCompTransform(FlatBufferBuilder builder, StringOffset ReferenceActorKeyOffset = default(StringOffset), Offset<IPrefabCompTransformItem> LocationOffset = default(Offset<IPrefabCompTransformItem>), Offset<IPrefabCompTransformItem> RotationOffset = default(Offset<IPrefabCompTransformItem>), Offset<IPrefabCompTransformItem> ScaleOffset = default(Offset<IPrefabCompTransformItem>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddScale(builder, ScaleOffset);
		AddRotation(builder, RotationOffset);
		AddLocation(builder, LocationOffset);
		AddReferenceActorKey(builder, ReferenceActorKeyOffset);
		return EndIPrefabCompTransform(builder);
	}

	public static void StartIPrefabCompTransform(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddReferenceActorKey(FlatBufferBuilder builder, StringOffset referenceActorKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, referenceActorKeyOffset.Value, 0);
	}

	public static void AddLocation(FlatBufferBuilder builder, Offset<IPrefabCompTransformItem> locationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, locationOffset.Value, 0);
	}

	public static void AddRotation(FlatBufferBuilder builder, Offset<IPrefabCompTransformItem> rotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rotationOffset.Value, 0);
	}

	public static void AddScale(FlatBufferBuilder builder, Offset<IPrefabCompTransformItem> scaleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, scaleOffset.Value, 0);
	}

	public static Offset<IPrefabCompTransform> EndIPrefabCompTransform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPrefabCompTransform>(builder.EndTable());
	}

	public IPrefabCompTransformT UnPack()
	{
		IPrefabCompTransformT prefabCompTransformT = new IPrefabCompTransformT();
		UnPackTo(prefabCompTransformT);
		return prefabCompTransformT;
	}

	public void UnPackTo(IPrefabCompTransformT _o)
	{
		_o.ReferenceActorKey = ReferenceActorKey;
		_o.Location = (Location.HasValue ? Location.Value.UnPack() : null);
		_o.Rotation = (Rotation.HasValue ? Rotation.Value.UnPack() : null);
		_o.Scale = (Scale.HasValue ? Scale.Value.UnPack() : null);
	}

	public static Offset<IPrefabCompTransform> Pack(FlatBufferBuilder builder, IPrefabCompTransformT _o)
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
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset referenceActorKeyOffset = ((_o.ReferenceActorKey == null) ? default(StringOffset) : builder.CreateString(_o.ReferenceActorKey));
		Offset<IPrefabCompTransformItem> locationOffset = ((_o.Location == null) ? default(Offset<IPrefabCompTransformItem>) : IPrefabCompTransformItem.Pack(builder, _o.Location));
		Offset<IPrefabCompTransformItem> rotationOffset = ((_o.Rotation == null) ? default(Offset<IPrefabCompTransformItem>) : IPrefabCompTransformItem.Pack(builder, _o.Rotation));
		Offset<IPrefabCompTransformItem> scaleOffset = ((_o.Scale == null) ? default(Offset<IPrefabCompTransformItem>) : IPrefabCompTransformItem.Pack(builder, _o.Scale));
		return CreateIPrefabCompTransform(builder, referenceActorKeyOffset, locationOffset, rotationOffset, scaleOffset);
	}
}
