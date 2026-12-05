using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IEaseCurvePreset : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEaseCurveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEaseCurveType.Preset;
			}
			return (EEaseCurveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPresetEaseType PresetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPresetEaseType.Linear;
			}
			return (EPresetEaseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEaseCurvePreset GetRootAsIEaseCurvePreset(ByteBuffer _bb)
	{
		return GetRootAsIEaseCurvePreset(_bb, default);
	}

	public static IEaseCurvePreset GetRootAsIEaseCurvePreset(ByteBuffer _bb, IEaseCurvePreset obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEaseCurvePreset __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEaseCurvePreset> CreateIEaseCurvePreset(FlatBufferBuilder builder, EEaseCurveType Type = EEaseCurveType.Preset, EPresetEaseType PresetType = EPresetEaseType.Linear)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPresetType(builder, PresetType);
		AddType(builder, Type);
		return EndIEaseCurvePreset(builder);
	}

	public static void StartIEaseCurvePreset(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEaseCurveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPresetType(FlatBufferBuilder builder, EPresetEaseType presetType)
	{
		builder.AddByte(1, (byte)presetType, (byte)0);
	}

	public static Offset<IEaseCurvePreset> EndIEaseCurvePreset(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEaseCurvePreset>(builder.EndTable());
	}

	public IEaseCurvePresetT UnPack()
	{
		IEaseCurvePresetT easeCurvePresetT = new IEaseCurvePresetT();
		UnPackTo(easeCurvePresetT);
		return easeCurvePresetT;
	}

	public void UnPackTo(IEaseCurvePresetT _o)
	{
		_o.Type = Type;
		_o.PresetType = PresetType;
	}

	public static Offset<IEaseCurvePreset> Pack(FlatBufferBuilder builder, IEaseCurvePresetT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEaseCurvePreset(builder, _o.Type, _o.PresetType);
	}
}
