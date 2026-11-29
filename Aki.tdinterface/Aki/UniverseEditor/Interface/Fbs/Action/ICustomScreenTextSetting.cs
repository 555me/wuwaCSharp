using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomScreenTextSetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsShowTextInfo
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

	public string TidTextContent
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICustomScreenTextSetting GetRootAsICustomScreenTextSetting(ByteBuffer _bb)
	{
		return GetRootAsICustomScreenTextSetting(_bb, default);
	}

	public static ICustomScreenTextSetting GetRootAsICustomScreenTextSetting(ByteBuffer _bb, ICustomScreenTextSetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomScreenTextSetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTextContentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidTextContentArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICustomScreenTextSetting> CreateICustomScreenTextSetting(FlatBufferBuilder builder, bool IsShowTextInfo = false, StringOffset TidTextContentOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTidTextContent(builder, TidTextContentOffset);
		AddNullMask(builder, NullMask);
		AddIsShowTextInfo(builder, IsShowTextInfo);
		return EndICustomScreenTextSetting(builder);
	}

	public static void StartICustomScreenTextSetting(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddIsShowTextInfo(FlatBufferBuilder builder, bool isShowTextInfo)
	{
		builder.AddBool(0, isShowTextInfo, false);
	}

	public static void AddTidTextContent(FlatBufferBuilder builder, StringOffset tidTextContentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidTextContentOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ICustomScreenTextSetting> EndICustomScreenTextSetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomScreenTextSetting>(builder.EndTable());
	}

	public ICustomScreenTextSettingT UnPack()
	{
		ICustomScreenTextSettingT customScreenTextSettingT = new ICustomScreenTextSettingT();
		UnPackTo(customScreenTextSettingT);
		return customScreenTextSettingT;
	}

	public void UnPackTo(ICustomScreenTextSettingT _o)
	{
		_o.IsShowTextInfo = IsShowTextInfo;
		_o.TidTextContent = TidTextContent;
		_o.NullMask = NullMask;
	}

	public static Offset<ICustomScreenTextSetting> Pack(FlatBufferBuilder builder, ICustomScreenTextSettingT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTextContentOffset = ((_o.TidTextContent == null) ? default(StringOffset) : builder.CreateString(_o.TidTextContent));
		return CreateICustomScreenTextSetting(builder, _o.IsShowTextInfo, tidTextContentOffset, _o.NullMask);
	}
}
