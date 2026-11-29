using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct ITargetPointTipsActor : IFlatbufferObject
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

	public string Label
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

	public static ITargetPointTipsActor GetRootAsITargetPointTipsActor(ByteBuffer _bb)
	{
		return GetRootAsITargetPointTipsActor(_bb, default);
	}

	public static ITargetPointTipsActor GetRootAsITargetPointTipsActor(ByteBuffer _bb, ITargetPointTipsActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetPointTipsActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLabelBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetLabelArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ITargetPointTipsActor> CreateITargetPointTipsActor(FlatBufferBuilder builder, ETipsActorType Type = ETipsActorType.Sphere, ETipsActorColorType ColorType = ETipsActorColorType.Inner, StringOffset LabelOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLabel(builder, LabelOffset);
		AddNullMask(builder, NullMask);
		AddColorType(builder, ColorType);
		AddType(builder, Type);
		return EndITargetPointTipsActor(builder);
	}

	public static void StartITargetPointTipsActor(FlatBufferBuilder builder)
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

	public static void AddLabel(FlatBufferBuilder builder, StringOffset labelOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, labelOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITargetPointTipsActor> EndITargetPointTipsActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITargetPointTipsActor>(builder.EndTable());
	}

	public ITargetPointTipsActorT UnPack()
	{
		ITargetPointTipsActorT targetPointTipsActorT = new ITargetPointTipsActorT();
		UnPackTo(targetPointTipsActorT);
		return targetPointTipsActorT;
	}

	public void UnPackTo(ITargetPointTipsActorT _o)
	{
		_o.Type = Type;
		_o.ColorType = ColorType;
		_o.Label = Label;
		_o.NullMask = NullMask;
	}

	public static Offset<ITargetPointTipsActor> Pack(FlatBufferBuilder builder, ITargetPointTipsActorT _o)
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
		StringOffset labelOffset = ((_o.Label == null) ? default(StringOffset) : builder.CreateString(_o.Label));
		return CreateITargetPointTipsActor(builder, _o.Type, _o.ColorType, labelOffset, _o.NullMask);
	}
}
