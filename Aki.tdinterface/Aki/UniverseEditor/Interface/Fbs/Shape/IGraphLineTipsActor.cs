using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IGraphLineTipsActor : IFlatbufferObject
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

	public IVectorInfo? Start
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

	public IVectorInfo? End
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

	public float Thickness
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IGraphLineTipsActor GetRootAsIGraphLineTipsActor(ByteBuffer _bb)
	{
		return GetRootAsIGraphLineTipsActor(_bb, default);
	}

	public static IGraphLineTipsActor GetRootAsIGraphLineTipsActor(ByteBuffer _bb, IGraphLineTipsActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGraphLineTipsActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGraphLineTipsActor> CreateIGraphLineTipsActor(FlatBufferBuilder builder, ETipsActorType Type = ETipsActorType.Sphere, ETipsActorColorType ColorType = ETipsActorColorType.Inner, Offset<IVectorInfo> StartOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> EndOffset = default(Offset<IVectorInfo>), float Thickness = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddThickness(builder, Thickness);
		AddEnd(builder, EndOffset);
		AddStart(builder, StartOffset);
		AddNullMask(builder, NullMask);
		AddColorType(builder, ColorType);
		AddType(builder, Type);
		return EndIGraphLineTipsActor(builder);
	}

	public static void StartIGraphLineTipsActor(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ETipsActorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddColorType(FlatBufferBuilder builder, ETipsActorColorType colorType)
	{
		builder.AddByte(1, (byte)colorType, (byte)0);
	}

	public static void AddStart(FlatBufferBuilder builder, Offset<IVectorInfo> startOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, startOffset.Value, 0);
	}

	public static void AddEnd(FlatBufferBuilder builder, Offset<IVectorInfo> endOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, endOffset.Value, 0);
	}

	public static void AddThickness(FlatBufferBuilder builder, float thickness)
	{
		builder.AddFloat(4, thickness, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IGraphLineTipsActor> EndIGraphLineTipsActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGraphLineTipsActor>(builder.EndTable());
	}

	public IGraphLineTipsActorT UnPack()
	{
		IGraphLineTipsActorT graphLineTipsActorT = new IGraphLineTipsActorT();
		UnPackTo(graphLineTipsActorT);
		return graphLineTipsActorT;
	}

	public void UnPackTo(IGraphLineTipsActorT _o)
	{
		_o.Type = Type;
		_o.ColorType = ColorType;
		_o.Start = (Start.HasValue ? Start.Value.UnPack() : null);
		_o.End = (End.HasValue ? End.Value.UnPack() : null);
		_o.Thickness = Thickness;
		_o.NullMask = NullMask;
	}

	public static Offset<IGraphLineTipsActor> Pack(FlatBufferBuilder builder, IGraphLineTipsActorT _o)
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
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> startOffset = ((_o.Start == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Start));
		Offset<IVectorInfo> endOffset = ((_o.End == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.End));
		return CreateIGraphLineTipsActor(builder, _o.Type, _o.ColorType, startOffset, endOffset, _o.Thickness, _o.NullMask);
	}
}
