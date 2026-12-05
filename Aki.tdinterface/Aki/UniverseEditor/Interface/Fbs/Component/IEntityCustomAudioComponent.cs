using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityCustomAudioComponent : IFlatbufferObject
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

	public TAudioControlType AudioControlTypeType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TAudioControlType.NONE;
			}
			return (TAudioControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IEntityCustomAudioComponent GetRootAsIEntityCustomAudioComponent(ByteBuffer _bb)
	{
		return GetRootAsIEntityCustomAudioComponent(_bb, default);
	}

	public static IEntityCustomAudioComponent GetRootAsIEntityCustomAudioComponent(ByteBuffer _bb, IEntityCustomAudioComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityCustomAudioComponent __assign(int _i, ByteBuffer _bb)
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

	public TTable? AudioControlType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGramophoneAudioControl AudioControlTypeAsIGramophoneAudioControl()
	{
		return this.AudioControlType<IGramophoneAudioControl>().Value;
	}

	public ITrafficAudioControl AudioControlTypeAsITrafficAudioControl()
	{
		return this.AudioControlType<ITrafficAudioControl>().Value;
	}

	public static Offset<IEntityCustomAudioComponent> CreateIEntityCustomAudioComponent(FlatBufferBuilder builder, bool Disabled = false, TAkEventType AkEventType_type = TAkEventType.NONE, int AkEventTypeOffset = 0, EAudioRangeType AudioRangeType = EAudioRangeType.SceneActorRefComp, TAudioControlType AudioControlType_type = TAudioControlType.NONE, int AudioControlTypeOffset = 0, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddAudioControlType(builder, AudioControlTypeOffset);
		AddAkEventType(builder, AkEventTypeOffset);
		AddNullMask(builder, NullMask);
		AddAudioControlTypeType(builder, AudioControlType_type);
		AddAudioRangeType(builder, AudioRangeType);
		AddAkEventTypeType(builder, AkEventType_type);
		AddDisabled(builder, Disabled);
		return EndIEntityCustomAudioComponent(builder);
	}

	public static void StartIEntityCustomAudioComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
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

	public static void AddAudioControlTypeType(FlatBufferBuilder builder, TAudioControlType audioControlTypeType)
	{
		builder.AddByte(4, (byte)audioControlTypeType, (byte)0);
	}

	public static void AddAudioControlType(FlatBufferBuilder builder, int audioControlTypeOffset)
	{
		builder.AddOffset(5, audioControlTypeOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IEntityCustomAudioComponent> EndIEntityCustomAudioComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityCustomAudioComponent>(builder.EndTable());
	}

	public IEntityCustomAudioComponentT UnPack()
	{
		IEntityCustomAudioComponentT entityCustomAudioComponentT = new IEntityCustomAudioComponentT();
		UnPackTo(entityCustomAudioComponentT);
		return entityCustomAudioComponentT;
	}

	public void UnPackTo(IEntityCustomAudioComponentT _o)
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
		_o.AudioControlType = new TAudioControlTypeUnion();
		_o.AudioControlType.Type = AudioControlTypeType;
		switch (AudioControlTypeType)
		{
		case TAudioControlType.IGramophoneAudioControl:
			_o.AudioControlType.Value = (this.AudioControlType<IGramophoneAudioControl>().HasValue ? this.AudioControlType<IGramophoneAudioControl>().Value.UnPack() : null);
			break;
		case TAudioControlType.ITrafficAudioControl:
			_o.AudioControlType.Value = (this.AudioControlType<ITrafficAudioControl>().HasValue ? this.AudioControlType<ITrafficAudioControl>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityCustomAudioComponent> Pack(FlatBufferBuilder builder, IEntityCustomAudioComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAkEventType akEventType_type = ((_o.AkEventType != null) ? _o.AkEventType.Type : TAkEventType.NONE);
		int akEventTypeOffset = ((_o.AkEventType != null) ? TAkEventTypeUnion.Pack(builder, _o.AkEventType) : 0);
		TAudioControlType audioControlType_type = ((_o.AudioControlType != null) ? _o.AudioControlType.Type : TAudioControlType.NONE);
		int audioControlTypeOffset = ((_o.AudioControlType != null) ? TAudioControlTypeUnion.Pack(builder, _o.AudioControlType) : 0);
		return CreateIEntityCustomAudioComponent(builder, _o.Disabled, akEventType_type, akEventTypeOffset, _o.AudioRangeType, audioControlType_type, audioControlTypeOffset, _o.NullMask);
	}
}
