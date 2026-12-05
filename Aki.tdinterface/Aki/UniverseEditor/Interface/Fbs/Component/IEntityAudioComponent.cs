using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityAudioComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public TAkEventType AkEventTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAkEventType.NONE;
			}
			return (TAkEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAudioRangeType AudioRangeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EAudioRangeType.SceneActorRefComp;
			}
			return (EAudioRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IEntityAudioComponent GetRootAsIEntityAudioComponent(ByteBuffer _bb)
	{
		return GetRootAsIEntityAudioComponent(_bb, default);
	}

	public static IEntityAudioComponent GetRootAsIEntityAudioComponent(ByteBuffer _bb, IEntityAudioComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityAudioComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? AkEventType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBoxAkEvent AkEventTypeAsIBoxAkEvent()
	{
		return this.AkEventType<IBoxAkEvent>().Value;
	}

	public IDefaultAkEvent AkEventTypeAsIDefaultAkEvent()
	{
		return this.AkEventType<IDefaultAkEvent>().Value;
	}

	public IPointAkEvent AkEventTypeAsIPointAkEvent()
	{
		return this.AkEventType<IPointAkEvent>().Value;
	}

	public static Offset<IEntityAudioComponent> CreateIEntityAudioComponent(FlatBufferBuilder builder, bool Disabled = false, TAkEventType AkEventType_type = TAkEventType.NONE, int AkEventTypeOffset = 0, EAudioRangeType AudioRangeType = EAudioRangeType.SceneActorRefComp, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddAkEventType(builder, AkEventTypeOffset);
		AddNullMask(builder, NullMask);
		AddAudioRangeType(builder, AudioRangeType);
		AddAkEventTypeType(builder, AkEventType_type);
		AddDisabled(builder, Disabled);
		return EndIEntityAudioComponent(builder);
	}

	public static void StartIEntityAudioComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddAkEventTypeType(FlatBufferBuilder builder, TAkEventType akEventTypeType)
	{
		builder.AddByte(1, (byte)akEventTypeType, (byte)0);
	}

	public static void AddAkEventType(FlatBufferBuilder builder, int akEventTypeOffset)
	{
		builder.AddOffset(2, akEventTypeOffset, 0);
	}

	public static void AddAudioRangeType(FlatBufferBuilder builder, EAudioRangeType audioRangeType)
	{
		builder.AddByte(3, (byte)audioRangeType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IEntityAudioComponent> EndIEntityAudioComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityAudioComponent>(builder.EndTable());
	}

	public IEntityAudioComponentT UnPack()
	{
		IEntityAudioComponentT entityAudioComponentT = new IEntityAudioComponentT();
		UnPackTo(entityAudioComponentT);
		return entityAudioComponentT;
	}

	public void UnPackTo(IEntityAudioComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.AkEventType = new TAkEventTypeUnion();
		_o.AkEventType.Type = AkEventTypeType;
		switch (AkEventTypeType)
		{
		case TAkEventType.IBoxAkEvent:
			_o.AkEventType.Value = (this.AkEventType<IBoxAkEvent>().HasValue ? this.AkEventType<IBoxAkEvent>().Value.UnPack() : null);
			break;
		case TAkEventType.IDefaultAkEvent:
			_o.AkEventType.Value = (this.AkEventType<IDefaultAkEvent>().HasValue ? this.AkEventType<IDefaultAkEvent>().Value.UnPack() : null);
			break;
		case TAkEventType.IPointAkEvent:
			_o.AkEventType.Value = (this.AkEventType<IPointAkEvent>().HasValue ? this.AkEventType<IPointAkEvent>().Value.UnPack() : null);
			break;
		}
		_o.AudioRangeType = AudioRangeType;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityAudioComponent> Pack(FlatBufferBuilder builder, IEntityAudioComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAkEventType akEventType_type = ((_o.AkEventType != null) ? _o.AkEventType.Type : TAkEventType.NONE);
		int akEventTypeOffset = ((_o.AkEventType != null) ? TAkEventTypeUnion.Pack(builder, _o.AkEventType) : 0);
		return CreateIEntityAudioComponent(builder, _o.Disabled, akEventType_type, akEventTypeOffset, _o.AudioRangeType, _o.NullMask);
	}
}
