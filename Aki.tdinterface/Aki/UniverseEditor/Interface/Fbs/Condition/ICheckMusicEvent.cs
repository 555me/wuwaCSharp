using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckMusicEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TMusicCondition MusicEventType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TMusicCondition.NONE;
			}
			return (TMusicCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckMusicEvent GetRootAsICheckMusicEvent(ByteBuffer _bb)
	{
		return GetRootAsICheckMusicEvent(_bb, default);
	}

	public static ICheckMusicEvent GetRootAsICheckMusicEvent(ByteBuffer _bb, ICheckMusicEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckMusicEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MusicEvent<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckFlForestMusicBeats MusicEventAsICheckFlForestMusicBeats()
	{
		return this.MusicEvent<ICheckFlForestMusicBeats>().Value;
	}

	public ICheckHcMusicBeats MusicEventAsICheckHcMusicBeats()
	{
		return this.MusicEvent<ICheckHcMusicBeats>().Value;
	}

	public static Offset<ICheckMusicEvent> CreateICheckMusicEvent(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TMusicCondition MusicEvent_type = TMusicCondition.NONE, int MusicEventOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMusicEvent(builder, MusicEventOffset);
		AddMusicEventType(builder, MusicEvent_type);
		AddType(builder, Type);
		return EndICheckMusicEvent(builder);
	}

	public static void StartICheckMusicEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMusicEventType(FlatBufferBuilder builder, TMusicCondition musicEventType)
	{
		builder.AddByte(1, (byte)musicEventType, (byte)0);
	}

	public static void AddMusicEvent(FlatBufferBuilder builder, int musicEventOffset)
	{
		builder.AddOffset(2, musicEventOffset, 0);
	}

	public static Offset<ICheckMusicEvent> EndICheckMusicEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckMusicEvent>(builder.EndTable());
	}

	public ICheckMusicEventT UnPack()
	{
		ICheckMusicEventT checkMusicEventT = new ICheckMusicEventT();
		UnPackTo(checkMusicEventT);
		return checkMusicEventT;
	}

	public void UnPackTo(ICheckMusicEventT _o)
	{
		_o.Type = Type;
		_o.MusicEvent = new TMusicConditionUnion();
		_o.MusicEvent.Type = MusicEventType;
		switch (MusicEventType)
		{
		case TMusicCondition.ICheckFlForestMusicBeats:
			_o.MusicEvent.Value = (this.MusicEvent<ICheckFlForestMusicBeats>().HasValue ? this.MusicEvent<ICheckFlForestMusicBeats>().Value.UnPack() : null);
			break;
		case TMusicCondition.ICheckHcMusicBeats:
			_o.MusicEvent.Value = (this.MusicEvent<ICheckHcMusicBeats>().HasValue ? this.MusicEvent<ICheckHcMusicBeats>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckMusicEvent> Pack(FlatBufferBuilder builder, ICheckMusicEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMusicCondition musicEvent_type = ((_o.MusicEvent != null) ? _o.MusicEvent.Type : TMusicCondition.NONE);
		int musicEventOffset = ((_o.MusicEvent != null) ? TMusicConditionUnion.Pack(builder, _o.MusicEvent) : 0);
		return CreateICheckMusicEvent(builder, _o.Type, musicEvent_type, musicEventOffset);
	}
}
