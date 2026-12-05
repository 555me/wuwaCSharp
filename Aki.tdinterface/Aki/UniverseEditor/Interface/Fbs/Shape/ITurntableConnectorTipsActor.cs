using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct ITurntableConnectorTipsActor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETipsActorType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETipsActorType.Sphere;
			}
			return (ETipsActorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETipsActorColorType ColorType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETipsActorColorType.Inner;
			}
			return (ETipsActorColorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string MeshPath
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

	public static ITurntableConnectorTipsActor GetRootAsITurntableConnectorTipsActor(ByteBuffer _bb)
	{
		return GetRootAsITurntableConnectorTipsActor(_bb, default);
	}

	public static ITurntableConnectorTipsActor GetRootAsITurntableConnectorTipsActor(ByteBuffer _bb, ITurntableConnectorTipsActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITurntableConnectorTipsActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMeshPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMeshPathArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ITurntableConnectorTipsActor> CreateITurntableConnectorTipsActor(FlatBufferBuilder builder, ETipsActorType Type = ETipsActorType.Sphere, ETipsActorColorType ColorType = ETipsActorColorType.Inner, StringOffset MeshPathOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMeshPath(builder, MeshPathOffset);
		AddNullMask(builder, NullMask);
		AddColorType(builder, ColorType);
		AddType(builder, Type);
		return EndITurntableConnectorTipsActor(builder);
	}

	public static void StartITurntableConnectorTipsActor(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETipsActorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddColorType(FlatBufferBuilder builder, ETipsActorColorType colorType)
	{
		builder.AddByte(1, (byte)colorType, (byte)0);
	}

	public static void AddMeshPath(FlatBufferBuilder builder, StringOffset meshPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, meshPathOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITurntableConnectorTipsActor> EndITurntableConnectorTipsActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITurntableConnectorTipsActor>(builder.EndTable());
	}

	public ITurntableConnectorTipsActorT UnPack()
	{
		ITurntableConnectorTipsActorT turntableConnectorTipsActorT = new ITurntableConnectorTipsActorT();
		UnPackTo(turntableConnectorTipsActorT);
		return turntableConnectorTipsActorT;
	}

	public void UnPackTo(ITurntableConnectorTipsActorT _o)
	{
		_o.Type = Type;
		_o.ColorType = ColorType;
		_o.MeshPath = MeshPath;
		_o.NullMask = NullMask;
	}

	public static Offset<ITurntableConnectorTipsActor> Pack(FlatBufferBuilder builder, ITurntableConnectorTipsActorT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset meshPathOffset = ((_o.MeshPath == null) ? default(StringOffset) : builder.CreateString(_o.MeshPath));
		return CreateITurntableConnectorTipsActor(builder, _o.Type, _o.ColorType, meshPathOffset, _o.NullMask);
	}
}
