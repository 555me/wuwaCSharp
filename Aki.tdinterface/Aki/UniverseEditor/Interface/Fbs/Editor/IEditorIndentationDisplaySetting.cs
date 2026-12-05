using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorIndentationDisplaySetting : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool EnabledShowStructureIndentLine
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

	public bool EnabledShowStructureBlock
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnabledShowArrayElementPrefixLine
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float BaseGray
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxGray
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

	public int MaxDepth
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float SameLevelChangeStrength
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

	public static IEditorIndentationDisplaySetting GetRootAsIEditorIndentationDisplaySetting(ByteBuffer _bb)
	{
		return GetRootAsIEditorIndentationDisplaySetting(_bb, default);
	}

	public static IEditorIndentationDisplaySetting GetRootAsIEditorIndentationDisplaySetting(ByteBuffer _bb, IEditorIndentationDisplaySetting obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorIndentationDisplaySetting __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEditorIndentationDisplaySetting> CreateIEditorIndentationDisplaySetting(FlatBufferBuilder builder, bool EnabledShowStructureIndentLine = false, bool EnabledShowStructureBlock = false, bool EnabledShowArrayElementPrefixLine = false, float BaseGray = 0f, float MaxGray = 0f, int MaxDepth = 0, float SameLevelChangeStrength = 0f)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddSameLevelChangeStrength(builder, SameLevelChangeStrength);
		AddMaxDepth(builder, MaxDepth);
		AddMaxGray(builder, MaxGray);
		AddBaseGray(builder, BaseGray);
		AddEnabledShowArrayElementPrefixLine(builder, EnabledShowArrayElementPrefixLine);
		AddEnabledShowStructureBlock(builder, EnabledShowStructureBlock);
		AddEnabledShowStructureIndentLine(builder, EnabledShowStructureIndentLine);
		return EndIEditorIndentationDisplaySetting(builder);
	}

	public static void StartIEditorIndentationDisplaySetting(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddEnabledShowStructureIndentLine(FlatBufferBuilder builder, bool enabledShowStructureIndentLine)
	{
		builder.AddBool(0, enabledShowStructureIndentLine, false);
	}

	public static void AddEnabledShowStructureBlock(FlatBufferBuilder builder, bool enabledShowStructureBlock)
	{
		builder.AddBool(1, enabledShowStructureBlock, false);
	}

	public static void AddEnabledShowArrayElementPrefixLine(FlatBufferBuilder builder, bool enabledShowArrayElementPrefixLine)
	{
		builder.AddBool(2, enabledShowArrayElementPrefixLine, false);
	}

	public static void AddBaseGray(FlatBufferBuilder builder, float baseGray)
	{
		builder.AddFloat(3, baseGray, 0.0);
	}

	public static void AddMaxGray(FlatBufferBuilder builder, float maxGray)
	{
		builder.AddFloat(4, maxGray, 0.0);
	}

	public static void AddMaxDepth(FlatBufferBuilder builder, int maxDepth)
	{
		builder.AddInt(5, maxDepth, 0);
	}

	public static void AddSameLevelChangeStrength(FlatBufferBuilder builder, float sameLevelChangeStrength)
	{
		builder.AddFloat(6, sameLevelChangeStrength, 0.0);
	}

	public static Offset<IEditorIndentationDisplaySetting> EndIEditorIndentationDisplaySetting(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEditorIndentationDisplaySetting>(builder.EndTable());
	}

	public IEditorIndentationDisplaySettingT UnPack()
	{
		IEditorIndentationDisplaySettingT editorIndentationDisplaySettingT = new IEditorIndentationDisplaySettingT();
		UnPackTo(editorIndentationDisplaySettingT);
		return editorIndentationDisplaySettingT;
	}

	public void UnPackTo(IEditorIndentationDisplaySettingT _o)
	{
		_o.EnabledShowStructureIndentLine = EnabledShowStructureIndentLine;
		_o.EnabledShowStructureBlock = EnabledShowStructureBlock;
		_o.EnabledShowArrayElementPrefixLine = EnabledShowArrayElementPrefixLine;
		_o.BaseGray = BaseGray;
		_o.MaxGray = MaxGray;
		_o.MaxDepth = MaxDepth;
		_o.SameLevelChangeStrength = SameLevelChangeStrength;
	}

	public static Offset<IEditorIndentationDisplaySetting> Pack(FlatBufferBuilder builder, IEditorIndentationDisplaySettingT _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEditorIndentationDisplaySetting(builder, _o.EnabledShowStructureIndentLine, _o.EnabledShowStructureBlock, _o.EnabledShowArrayElementPrefixLine, _o.BaseGray, _o.MaxGray, _o.MaxDepth, _o.SameLevelChangeStrength);
	}
}
