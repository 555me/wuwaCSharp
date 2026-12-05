using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineActionDisplayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ShortName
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

	public int IconSkillId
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

	public string Superscript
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

	public string DebugText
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

	public int SkillGroupId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowTimelineActionDisplayConfig GetRootAsIShowTimelineActionDisplayConfig(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineActionDisplayConfig(_bb, default);
	}

	public static IShowTimelineActionDisplayConfig GetRootAsIShowTimelineActionDisplayConfig(ByteBuffer _bb, IShowTimelineActionDisplayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineActionDisplayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetShortNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetShortNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetSuperscriptBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetSuperscriptArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetDebugTextBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDebugTextArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IShowTimelineActionDisplayConfig> CreateIShowTimelineActionDisplayConfig(FlatBufferBuilder builder, StringOffset ShortNameOffset = default(StringOffset), int IconSkillId = 0, StringOffset SuperscriptOffset = default(StringOffset), StringOffset DebugTextOffset = default(StringOffset), int SkillGroupId = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSkillGroupId(builder, SkillGroupId);
		AddDebugText(builder, DebugTextOffset);
		AddSuperscript(builder, SuperscriptOffset);
		AddIconSkillId(builder, IconSkillId);
		AddShortName(builder, ShortNameOffset);
		return EndIShowTimelineActionDisplayConfig(builder);
	}

	public static void StartIShowTimelineActionDisplayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddShortName(FlatBufferBuilder builder, StringOffset shortNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, shortNameOffset.Value, 0);
	}

	public static void AddIconSkillId(FlatBufferBuilder builder, int iconSkillId)
	{
		builder.AddInt(1, iconSkillId, 0);
	}

	public static void AddSuperscript(FlatBufferBuilder builder, StringOffset superscriptOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, superscriptOffset.Value, 0);
	}

	public static void AddDebugText(FlatBufferBuilder builder, StringOffset debugTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, debugTextOffset.Value, 0);
	}

	public static void AddSkillGroupId(FlatBufferBuilder builder, int skillGroupId)
	{
		builder.AddInt(4, skillGroupId, 0);
	}

	public static Offset<IShowTimelineActionDisplayConfig> EndIShowTimelineActionDisplayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineActionDisplayConfig>(builder.EndTable());
	}

	public IShowTimelineActionDisplayConfigT UnPack()
	{
		IShowTimelineActionDisplayConfigT showTimelineActionDisplayConfigT = new IShowTimelineActionDisplayConfigT();
		UnPackTo(showTimelineActionDisplayConfigT);
		return showTimelineActionDisplayConfigT;
	}

	public void UnPackTo(IShowTimelineActionDisplayConfigT _o)
	{
		_o.ShortName = ShortName;
		_o.IconSkillId = IconSkillId;
		_o.Superscript = Superscript;
		_o.DebugText = DebugText;
		_o.SkillGroupId = SkillGroupId;
	}

	public static Offset<IShowTimelineActionDisplayConfig> Pack(FlatBufferBuilder builder, IShowTimelineActionDisplayConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset shortNameOffset = ((_o.ShortName == null) ? default(StringOffset) : builder.CreateString(_o.ShortName));
		StringOffset superscriptOffset = ((_o.Superscript == null) ? default(StringOffset) : builder.CreateString(_o.Superscript));
		StringOffset debugTextOffset = ((_o.DebugText == null) ? default(StringOffset) : builder.CreateString(_o.DebugText));
		return CreateIShowTimelineActionDisplayConfig(builder, shortNameOffset, _o.IconSkillId, superscriptOffset, debugTextOffset, _o.SkillGroupId);
	}
}
