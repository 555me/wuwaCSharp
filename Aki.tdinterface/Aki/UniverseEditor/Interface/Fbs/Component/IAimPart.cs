using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAimPart : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string BoneName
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

	public IVectorInfo? Offset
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

	public int RadiusIn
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

	public int RadiusOut
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RadiusOutOnStart
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float MobileCorrect
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float GamePadCorrect
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IAimPart GetRootAsIAimPart(ByteBuffer _bb)
	{
		return GetRootAsIAimPart(_bb, default);
	}

	public static IAimPart GetRootAsIAimPart(ByteBuffer _bb, IAimPart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAimPart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBoneNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetBoneNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IAimPart> CreateIAimPart(FlatBufferBuilder builder, StringOffset BoneNameOffset = default(StringOffset), Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), int RadiusIn = 0, int RadiusOut = 0, int RadiusOutOnStart = 0, float MobileCorrect = 0f, float GamePadCorrect = 0f)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddGamePadCorrect(builder, GamePadCorrect);
		AddMobileCorrect(builder, MobileCorrect);
		AddRadiusOutOnStart(builder, RadiusOutOnStart);
		AddRadiusOut(builder, RadiusOut);
		AddRadiusIn(builder, RadiusIn);
		AddOffset(builder, OffsetOffset);
		AddBoneName(builder, BoneNameOffset);
		return EndIAimPart(builder);
	}

	public static void StartIAimPart(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddBoneName(FlatBufferBuilder builder, StringOffset boneNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, boneNameOffset.Value, 0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, offsetOffset.Value, 0);
	}

	public static void AddRadiusIn(FlatBufferBuilder builder, int radiusIn)
	{
		builder.AddInt(2, radiusIn, 0);
	}

	public static void AddRadiusOut(FlatBufferBuilder builder, int radiusOut)
	{
		builder.AddInt(3, radiusOut, 0);
	}

	public static void AddRadiusOutOnStart(FlatBufferBuilder builder, int radiusOutOnStart)
	{
		builder.AddInt(4, radiusOutOnStart, 0);
	}

	public static void AddMobileCorrect(FlatBufferBuilder builder, float mobileCorrect)
	{
		builder.AddFloat(5, mobileCorrect, 0.0);
	}

	public static void AddGamePadCorrect(FlatBufferBuilder builder, float gamePadCorrect)
	{
		builder.AddFloat(6, gamePadCorrect, 0.0);
	}

	public static Offset<IAimPart> EndIAimPart(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAimPart>(builder.EndTable());
	}

	public IAimPartT UnPack()
	{
		IAimPartT aimPartT = new IAimPartT();
		UnPackTo(aimPartT);
		return aimPartT;
	}

	public void UnPackTo(IAimPartT _o)
	{
		_o.BoneName = BoneName;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.RadiusIn = RadiusIn;
		_o.RadiusOut = RadiusOut;
		_o.RadiusOutOnStart = RadiusOutOnStart;
		_o.MobileCorrect = MobileCorrect;
		_o.GamePadCorrect = GamePadCorrect;
	}

	public static Offset<IAimPart> Pack(FlatBufferBuilder builder, IAimPartT _o)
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset boneNameOffset = ((_o.BoneName == null) ? default(StringOffset) : builder.CreateString(_o.BoneName));
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		return CreateIAimPart(builder, boneNameOffset, offsetOffset, _o.RadiusIn, _o.RadiusOut, _o.RadiusOutOnStart, _o.MobileCorrect, _o.GamePadCorrect);
	}
}
