using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISphereFactoryComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IVectorInfo? SphereLocation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string SphereGuid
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

	public static ISphereFactoryComponent GetRootAsISphereFactoryComponent(ByteBuffer _bb)
	{
		return GetRootAsISphereFactoryComponent(_bb, default);
	}

	public static ISphereFactoryComponent GetRootAsISphereFactoryComponent(ByteBuffer _bb, ISphereFactoryComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISphereFactoryComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSphereGuidBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetSphereGuidArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ISphereFactoryComponent> CreateISphereFactoryComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IVectorInfo> SphereLocationOffset = default(Offset<IVectorInfo>), StringOffset SphereGuidOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSphereGuid(builder, SphereGuidOffset);
		AddSphereLocation(builder, SphereLocationOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISphereFactoryComponent(builder);
	}

	public static void StartISphereFactoryComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSphereLocation(FlatBufferBuilder builder, Offset<IVectorInfo> sphereLocationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sphereLocationOffset.Value, 0);
	}

	public static void AddSphereGuid(FlatBufferBuilder builder, StringOffset sphereGuidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, sphereGuidOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISphereFactoryComponent> EndISphereFactoryComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISphereFactoryComponent>(builder.EndTable());
	}

	public ISphereFactoryComponentT UnPack()
	{
		ISphereFactoryComponentT sphereFactoryComponentT = new ISphereFactoryComponentT();
		UnPackTo(sphereFactoryComponentT);
		return sphereFactoryComponentT;
	}

	public void UnPackTo(ISphereFactoryComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.SphereLocation = (SphereLocation.HasValue ? SphereLocation.Value.UnPack() : null);
		_o.SphereGuid = SphereGuid;
		_o.NullMask = NullMask;
	}

	public static Offset<ISphereFactoryComponent> Pack(FlatBufferBuilder builder, ISphereFactoryComponentT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> sphereLocationOffset = ((_o.SphereLocation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.SphereLocation));
		StringOffset sphereGuidOffset = ((_o.SphereGuid == null) ? default(StringOffset) : builder.CreateString(_o.SphereGuid));
		return CreateISphereFactoryComponent(builder, _o.Disabled, sphereLocationOffset, sphereGuidOffset, _o.NullMask);
	}
}
