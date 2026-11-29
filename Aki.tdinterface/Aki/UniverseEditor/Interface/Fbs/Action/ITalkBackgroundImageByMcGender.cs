using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkBackgroundImageByMcGender : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkBackgroundType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkBackgroundType.Clean;
			}
			return (ETalkBackgroundType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ImageAssetMale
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

	public string ImageAssetFemale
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkBackgroundImageByMcGender GetRootAsITalkBackgroundImageByMcGender(ByteBuffer _bb)
	{
		return GetRootAsITalkBackgroundImageByMcGender(_bb, default);
	}

	public static ITalkBackgroundImageByMcGender GetRootAsITalkBackgroundImageByMcGender(ByteBuffer _bb, ITalkBackgroundImageByMcGender obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkBackgroundImageByMcGender __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetImageAssetMaleBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetImageAssetMaleArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetImageAssetFemaleBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetImageAssetFemaleArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ITalkBackgroundImageByMcGender> CreateITalkBackgroundImageByMcGender(FlatBufferBuilder builder, ETalkBackgroundType Type = ETalkBackgroundType.Clean, StringOffset ImageAssetMaleOffset = default(StringOffset), StringOffset ImageAssetFemaleOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddImageAssetFemale(builder, ImageAssetFemaleOffset);
		AddImageAssetMale(builder, ImageAssetMaleOffset);
		AddType(builder, Type);
		return EndITalkBackgroundImageByMcGender(builder);
	}

	public static void StartITalkBackgroundImageByMcGender(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkBackgroundType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddImageAssetMale(FlatBufferBuilder builder, StringOffset imageAssetMaleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, imageAssetMaleOffset.Value, 0);
	}

	public static void AddImageAssetFemale(FlatBufferBuilder builder, StringOffset imageAssetFemaleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, imageAssetFemaleOffset.Value, 0);
	}

	public static Offset<ITalkBackgroundImageByMcGender> EndITalkBackgroundImageByMcGender(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkBackgroundImageByMcGender>(builder.EndTable());
	}

	public ITalkBackgroundImageByMcGenderT UnPack()
	{
		ITalkBackgroundImageByMcGenderT talkBackgroundImageByMcGenderT = new ITalkBackgroundImageByMcGenderT();
		UnPackTo(talkBackgroundImageByMcGenderT);
		return talkBackgroundImageByMcGenderT;
	}

	public void UnPackTo(ITalkBackgroundImageByMcGenderT _o)
	{
		_o.Type = Type;
		_o.ImageAssetMale = ImageAssetMale;
		_o.ImageAssetFemale = ImageAssetFemale;
	}

	public static Offset<ITalkBackgroundImageByMcGender> Pack(FlatBufferBuilder builder, ITalkBackgroundImageByMcGenderT _o)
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
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset imageAssetMaleOffset = ((_o.ImageAssetMale == null) ? default(StringOffset) : builder.CreateString(_o.ImageAssetMale));
		StringOffset imageAssetFemaleOffset = ((_o.ImageAssetFemale == null) ? default(StringOffset) : builder.CreateString(_o.ImageAssetFemale));
		return CreateITalkBackgroundImageByMcGender(builder, _o.Type, imageAssetMaleOffset, imageAssetFemaleOffset);
	}
}
