using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkBackgroundImage : IFlatbufferObject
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

	public string ImageAsset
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

	public static ITalkBackgroundImage GetRootAsITalkBackgroundImage(ByteBuffer _bb)
	{
		return GetRootAsITalkBackgroundImage(_bb, default);
	}

	public static ITalkBackgroundImage GetRootAsITalkBackgroundImage(ByteBuffer _bb, ITalkBackgroundImage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkBackgroundImage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetImageAssetBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetImageAssetArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITalkBackgroundImage> CreateITalkBackgroundImage(FlatBufferBuilder builder, ETalkBackgroundType Type = ETalkBackgroundType.Clean, StringOffset ImageAssetOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddImageAsset(builder, ImageAssetOffset);
		AddType(builder, Type);
		return EndITalkBackgroundImage(builder);
	}

	public static void StartITalkBackgroundImage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkBackgroundType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddImageAsset(FlatBufferBuilder builder, StringOffset imageAssetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, imageAssetOffset.Value, 0);
	}

	public static Offset<ITalkBackgroundImage> EndITalkBackgroundImage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkBackgroundImage>(builder.EndTable());
	}

	public ITalkBackgroundImageT UnPack()
	{
		ITalkBackgroundImageT talkBackgroundImageT = new ITalkBackgroundImageT();
		UnPackTo(talkBackgroundImageT);
		return talkBackgroundImageT;
	}

	public void UnPackTo(ITalkBackgroundImageT _o)
	{
		_o.Type = Type;
		_o.ImageAsset = ImageAsset;
	}

	public static Offset<ITalkBackgroundImage> Pack(FlatBufferBuilder builder, ITalkBackgroundImageT _o)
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
		StringOffset imageAssetOffset = ((_o.ImageAsset == null) ? default(StringOffset) : builder.CreateString(_o.ImageAsset));
		return CreateITalkBackgroundImage(builder, _o.Type, imageAssetOffset);
	}
}
