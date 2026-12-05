using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFoxReversePush : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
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

	public int SeqEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SliderTag
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Radius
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFoxReversePush GetRootAsIFoxReversePush(ByteBuffer _bb)
	{
		return GetRootAsIFoxReversePush(_bb, default);
	}

	public static IFoxReversePush GetRootAsIFoxReversePush(ByteBuffer _bb, IFoxReversePush obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxReversePush __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSliderTagBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSliderTagArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IFoxReversePush> CreateIFoxReversePush(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, int SplineEntityId = 0, int SeqEntityId = 0, StringOffset SliderTagOffset = default(StringOffset), float Radius = 0f)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRadius(builder, Radius);
		AddSliderTag(builder, SliderTagOffset);
		AddSeqEntityId(builder, SeqEntityId);
		AddSplineEntityId(builder, SplineEntityId);
		AddType(builder, Type);
		return EndIFoxReversePush(builder);
	}

	public static void StartIFoxReversePush(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(1, splineEntityId, 0);
	}

	public static void AddSeqEntityId(FlatBufferBuilder builder, int seqEntityId)
	{
		builder.AddInt(2, seqEntityId, 0);
	}

	public static void AddSliderTag(FlatBufferBuilder builder, StringOffset sliderTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, sliderTagOffset.Value, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(4, radius, 0.0);
	}

	public static Offset<IFoxReversePush> EndIFoxReversePush(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFoxReversePush>(builder.EndTable());
	}

	public IFoxReversePushT UnPack()
	{
		IFoxReversePushT foxReversePushT = new IFoxReversePushT();
		UnPackTo(foxReversePushT);
		return foxReversePushT;
	}

	public void UnPackTo(IFoxReversePushT _o)
	{
		_o.Type = Type;
		_o.SplineEntityId = SplineEntityId;
		_o.SeqEntityId = SeqEntityId;
		_o.SliderTag = SliderTag;
		_o.Radius = Radius;
	}

	public static Offset<IFoxReversePush> Pack(FlatBufferBuilder builder, IFoxReversePushT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset sliderTagOffset = ((_o.SliderTag == null) ? default(StringOffset) : builder.CreateString(_o.SliderTag));
		return CreateIFoxReversePush(builder, _o.Type, _o.SplineEntityId, _o.SeqEntityId, sliderTagOffset, _o.Radius);
	}
}
