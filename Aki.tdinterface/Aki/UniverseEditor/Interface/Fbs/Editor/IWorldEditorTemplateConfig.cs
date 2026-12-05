using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IWorldEditorTemplateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Icon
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

	public EZoomType ZoomType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EZoomType.Default;
			}
			return (EZoomType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string MainType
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

	public string SubType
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

	public string Tags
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWorldEditorTemplateConfig GetRootAsIWorldEditorTemplateConfig(ByteBuffer _bb)
	{
		return GetRootAsIWorldEditorTemplateConfig(_bb, default);
	}

	public static IWorldEditorTemplateConfig GetRootAsIWorldEditorTemplateConfig(ByteBuffer _bb, IWorldEditorTemplateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWorldEditorTemplateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetMainTypeBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMainTypeArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetSubTypeBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSubTypeArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetTagsBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTagsArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IWorldEditorTemplateConfig> CreateIWorldEditorTemplateConfig(FlatBufferBuilder builder, StringOffset IconOffset = default(StringOffset), EZoomType ZoomType = EZoomType.Default, StringOffset MainTypeOffset = default(StringOffset), StringOffset SubTypeOffset = default(StringOffset), StringOffset TagsOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTags(builder, TagsOffset);
		AddSubType(builder, SubTypeOffset);
		AddMainType(builder, MainTypeOffset);
		AddIcon(builder, IconOffset);
		AddZoomType(builder, ZoomType);
		return EndIWorldEditorTemplateConfig(builder);
	}

	public static void StartIWorldEditorTemplateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddIcon(FlatBufferBuilder builder, StringOffset iconOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, iconOffset.Value, 0);
	}

	public static void AddZoomType(FlatBufferBuilder builder, EZoomType zoomType)
	{
		builder.AddByte(1, (byte)zoomType, (byte)0);
	}

	public static void AddMainType(FlatBufferBuilder builder, StringOffset mainTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, mainTypeOffset.Value, 0);
	}

	public static void AddSubType(FlatBufferBuilder builder, StringOffset subTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, subTypeOffset.Value, 0);
	}

	public static void AddTags(FlatBufferBuilder builder, StringOffset tagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, tagsOffset.Value, 0);
	}

	public static Offset<IWorldEditorTemplateConfig> EndIWorldEditorTemplateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWorldEditorTemplateConfig>(builder.EndTable());
	}

	public IWorldEditorTemplateConfigT UnPack()
	{
		IWorldEditorTemplateConfigT worldEditorTemplateConfigT = new IWorldEditorTemplateConfigT();
		UnPackTo(worldEditorTemplateConfigT);
		return worldEditorTemplateConfigT;
	}

	public void UnPackTo(IWorldEditorTemplateConfigT _o)
	{
		_o.Icon = Icon;
		_o.ZoomType = ZoomType;
		_o.MainType = MainType;
		_o.SubType = SubType;
		_o.Tags = Tags;
	}

	public static Offset<IWorldEditorTemplateConfig> Pack(FlatBufferBuilder builder, IWorldEditorTemplateConfigT _o)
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
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset iconOffset = ((_o.Icon == null) ? default(StringOffset) : builder.CreateString(_o.Icon));
		StringOffset mainTypeOffset = ((_o.MainType == null) ? default(StringOffset) : builder.CreateString(_o.MainType));
		StringOffset subTypeOffset = ((_o.SubType == null) ? default(StringOffset) : builder.CreateString(_o.SubType));
		StringOffset tagsOffset = ((_o.Tags == null) ? default(StringOffset) : builder.CreateString(_o.Tags));
		return CreateIWorldEditorTemplateConfig(builder, iconOffset, _o.ZoomType, mainTypeOffset, subTypeOffset, tagsOffset);
	}
}
