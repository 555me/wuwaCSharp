using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcSpecialMarkTriggerBlueprintFootprintEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialNpcMarkType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialNpcMarkType.TrafficLight;
			}
			return (ESpecialNpcMarkType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ConfigDa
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

	public static INpcSpecialMarkTriggerBlueprintFootprintEvent GetRootAsINpcSpecialMarkTriggerBlueprintFootprintEvent(ByteBuffer _bb)
	{
		return GetRootAsINpcSpecialMarkTriggerBlueprintFootprintEvent(_bb, default);
	}

	public static INpcSpecialMarkTriggerBlueprintFootprintEvent GetRootAsINpcSpecialMarkTriggerBlueprintFootprintEvent(ByteBuffer _bb, INpcSpecialMarkTriggerBlueprintFootprintEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcSpecialMarkTriggerBlueprintFootprintEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetConfigDaBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetConfigDaArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<INpcSpecialMarkTriggerBlueprintFootprintEvent> CreateINpcSpecialMarkTriggerBlueprintFootprintEvent(FlatBufferBuilder builder, ESpecialNpcMarkType Type = ESpecialNpcMarkType.TrafficLight, StringOffset ConfigDaOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfigDa(builder, ConfigDaOffset);
		AddType(builder, Type);
		return EndINpcSpecialMarkTriggerBlueprintFootprintEvent(builder);
	}

	public static void StartINpcSpecialMarkTriggerBlueprintFootprintEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialNpcMarkType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfigDa(FlatBufferBuilder builder, StringOffset configDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configDaOffset.Value, 0);
	}

	public static Offset<INpcSpecialMarkTriggerBlueprintFootprintEvent> EndINpcSpecialMarkTriggerBlueprintFootprintEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcSpecialMarkTriggerBlueprintFootprintEvent>(builder.EndTable());
	}

	public INpcSpecialMarkTriggerBlueprintFootprintEventT UnPack()
	{
		INpcSpecialMarkTriggerBlueprintFootprintEventT npcSpecialMarkTriggerBlueprintFootprintEventT = new INpcSpecialMarkTriggerBlueprintFootprintEventT();
		UnPackTo(npcSpecialMarkTriggerBlueprintFootprintEventT);
		return npcSpecialMarkTriggerBlueprintFootprintEventT;
	}

	public void UnPackTo(INpcSpecialMarkTriggerBlueprintFootprintEventT _o)
	{
		_o.Type = Type;
		_o.ConfigDa = ConfigDa;
	}

	public static Offset<INpcSpecialMarkTriggerBlueprintFootprintEvent> Pack(FlatBufferBuilder builder, INpcSpecialMarkTriggerBlueprintFootprintEventT _o)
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
		StringOffset configDaOffset = ((_o.ConfigDa == null) ? default(StringOffset) : builder.CreateString(_o.ConfigDa));
		return CreateINpcSpecialMarkTriggerBlueprintFootprintEvent(builder, _o.Type, configDaOffset);
	}
}
