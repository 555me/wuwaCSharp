using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IAvgSolarSchoolExpression : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public string Name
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

	public string BodyAnimation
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

	public string MouthAnimation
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

	public string MouthOpenSmallAnimation
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MouthOpenLargeAnimation
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EyeAnimation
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

	public string BlinkAnimation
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

	public static IAvgSolarSchoolExpression GetRootAsIAvgSolarSchoolExpression(ByteBuffer _bb)
	{
		return GetRootAsIAvgSolarSchoolExpression(_bb, default);
	}

	public static IAvgSolarSchoolExpression GetRootAsIAvgSolarSchoolExpression(ByteBuffer _bb, IAvgSolarSchoolExpression obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAvgSolarSchoolExpression __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetBodyAnimationBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetBodyAnimationArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetMouthAnimationBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMouthAnimationArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetMouthOpenSmallAnimationBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetMouthOpenSmallAnimationArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetMouthOpenLargeAnimationBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetMouthOpenLargeAnimationArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetEyeAnimationBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetEyeAnimationArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public Span<byte> GetBlinkAnimationBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetBlinkAnimationArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public static Offset<IAvgSolarSchoolExpression> CreateIAvgSolarSchoolExpression(FlatBufferBuilder builder, int Id = 0, StringOffset NameOffset = default(StringOffset), StringOffset BodyAnimationOffset = default(StringOffset), StringOffset MouthAnimationOffset = default(StringOffset), StringOffset MouthOpenSmallAnimationOffset = default(StringOffset), StringOffset MouthOpenLargeAnimationOffset = default(StringOffset), StringOffset EyeAnimationOffset = default(StringOffset), StringOffset BlinkAnimationOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddBlinkAnimation(builder, BlinkAnimationOffset);
		AddEyeAnimation(builder, EyeAnimationOffset);
		AddMouthOpenLargeAnimation(builder, MouthOpenLargeAnimationOffset);
		AddMouthOpenSmallAnimation(builder, MouthOpenSmallAnimationOffset);
		AddMouthAnimation(builder, MouthAnimationOffset);
		AddBodyAnimation(builder, BodyAnimationOffset);
		AddName(builder, NameOffset);
		AddId(builder, Id);
		return EndIAvgSolarSchoolExpression(builder);
	}

	public static void StartIAvgSolarSchoolExpression(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddBodyAnimation(FlatBufferBuilder builder, StringOffset bodyAnimationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, bodyAnimationOffset.Value, 0);
	}

	public static void AddMouthAnimation(FlatBufferBuilder builder, StringOffset mouthAnimationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, mouthAnimationOffset.Value, 0);
	}

	public static void AddMouthOpenSmallAnimation(FlatBufferBuilder builder, StringOffset mouthOpenSmallAnimationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, mouthOpenSmallAnimationOffset.Value, 0);
	}

	public static void AddMouthOpenLargeAnimation(FlatBufferBuilder builder, StringOffset mouthOpenLargeAnimationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, mouthOpenLargeAnimationOffset.Value, 0);
	}

	public static void AddEyeAnimation(FlatBufferBuilder builder, StringOffset eyeAnimationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, eyeAnimationOffset.Value, 0);
	}

	public static void AddBlinkAnimation(FlatBufferBuilder builder, StringOffset blinkAnimationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, blinkAnimationOffset.Value, 0);
	}

	public static Offset<IAvgSolarSchoolExpression> EndIAvgSolarSchoolExpression(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAvgSolarSchoolExpression>(builder.EndTable());
	}

	public IAvgSolarSchoolExpressionT UnPack()
	{
		IAvgSolarSchoolExpressionT avgSolarSchoolExpressionT = new IAvgSolarSchoolExpressionT();
		UnPackTo(avgSolarSchoolExpressionT);
		return avgSolarSchoolExpressionT;
	}

	public void UnPackTo(IAvgSolarSchoolExpressionT _o)
	{
		_o.Id = Id;
		_o.Name = Name;
		_o.BodyAnimation = BodyAnimation;
		_o.MouthAnimation = MouthAnimation;
		_o.MouthOpenSmallAnimation = MouthOpenSmallAnimation;
		_o.MouthOpenLargeAnimation = MouthOpenLargeAnimation;
		_o.EyeAnimation = EyeAnimation;
		_o.BlinkAnimation = BlinkAnimation;
	}

	public static Offset<IAvgSolarSchoolExpression> Pack(FlatBufferBuilder builder, IAvgSolarSchoolExpressionT _o)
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
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset bodyAnimationOffset = ((_o.BodyAnimation == null) ? default(StringOffset) : builder.CreateString(_o.BodyAnimation));
		StringOffset mouthAnimationOffset = ((_o.MouthAnimation == null) ? default(StringOffset) : builder.CreateString(_o.MouthAnimation));
		StringOffset mouthOpenSmallAnimationOffset = ((_o.MouthOpenSmallAnimation == null) ? default(StringOffset) : builder.CreateString(_o.MouthOpenSmallAnimation));
		StringOffset mouthOpenLargeAnimationOffset = ((_o.MouthOpenLargeAnimation == null) ? default(StringOffset) : builder.CreateString(_o.MouthOpenLargeAnimation));
		StringOffset eyeAnimationOffset = ((_o.EyeAnimation == null) ? default(StringOffset) : builder.CreateString(_o.EyeAnimation));
		StringOffset blinkAnimationOffset = ((_o.BlinkAnimation == null) ? default(StringOffset) : builder.CreateString(_o.BlinkAnimation));
		return CreateIAvgSolarSchoolExpression(builder, _o.Id, nameOffset, bodyAnimationOffset, mouthAnimationOffset, mouthOpenSmallAnimationOffset, mouthOpenLargeAnimationOffset, eyeAnimationOffset, blinkAnimationOffset);
	}
}
