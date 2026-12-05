using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckTargetSunSpiritCollected : IFlatbufferObject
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

	public int DungeonId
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

	public int SunSpiritEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsCollected
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TOnlinePlayerConditionTarget OnlinePlayerConditionTargetOptionType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TOnlinePlayerConditionTarget.NONE;
			}
			return (TOnlinePlayerConditionTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckTargetSunSpiritCollected GetRootAsICheckTargetSunSpiritCollected(ByteBuffer _bb)
	{
		return GetRootAsICheckTargetSunSpiritCollected(_bb, default);
	}

	public static ICheckTargetSunSpiritCollected GetRootAsICheckTargetSunSpiritCollected(ByteBuffer _bb, ICheckTargetSunSpiritCollected obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTargetSunSpiritCollected __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? OnlinePlayerConditionTargetOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IOnlinePlayerConditionTargetHost OnlinePlayerConditionTargetOptionAsIOnlinePlayerConditionTargetHost()
	{
		return this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetHost>().Value;
	}

	public IOnlinePlayerConditionTargetParticipator OnlinePlayerConditionTargetOptionAsIOnlinePlayerConditionTargetParticipator()
	{
		return this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetParticipator>().Value;
	}

	public static Offset<ICheckTargetSunSpiritCollected> CreateICheckTargetSunSpiritCollected(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int DungeonId = 0, int SunSpiritEntityId = 0, bool IsCollected = false, TOnlinePlayerConditionTarget OnlinePlayerConditionTargetOption_type = TOnlinePlayerConditionTarget.NONE, int OnlinePlayerConditionTargetOptionOffset = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddOnlinePlayerConditionTargetOption(builder, OnlinePlayerConditionTargetOptionOffset);
		AddSunSpiritEntityId(builder, SunSpiritEntityId);
		AddDungeonId(builder, DungeonId);
		AddOnlinePlayerConditionTargetOptionType(builder, OnlinePlayerConditionTargetOption_type);
		AddIsCollected(builder, IsCollected);
		AddType(builder, Type);
		return EndICheckTargetSunSpiritCollected(builder);
	}

	public static void StartICheckTargetSunSpiritCollected(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(1, dungeonId, 0);
	}

	public static void AddSunSpiritEntityId(FlatBufferBuilder builder, int sunSpiritEntityId)
	{
		builder.AddInt(2, sunSpiritEntityId, 0);
	}

	public static void AddIsCollected(FlatBufferBuilder builder, bool isCollected)
	{
		builder.AddBool(3, isCollected, false);
	}

	public static void AddOnlinePlayerConditionTargetOptionType(FlatBufferBuilder builder, TOnlinePlayerConditionTarget onlinePlayerConditionTargetOptionType)
	{
		builder.AddByte(4, (byte)onlinePlayerConditionTargetOptionType, (byte)0);
	}

	public static void AddOnlinePlayerConditionTargetOption(FlatBufferBuilder builder, int onlinePlayerConditionTargetOptionOffset)
	{
		builder.AddOffset(5, onlinePlayerConditionTargetOptionOffset, 0);
	}

	public static Offset<ICheckTargetSunSpiritCollected> EndICheckTargetSunSpiritCollected(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTargetSunSpiritCollected>(builder.EndTable());
	}

	public ICheckTargetSunSpiritCollectedT UnPack()
	{
		ICheckTargetSunSpiritCollectedT checkTargetSunSpiritCollectedT = new ICheckTargetSunSpiritCollectedT();
		UnPackTo(checkTargetSunSpiritCollectedT);
		return checkTargetSunSpiritCollectedT;
	}

	public void UnPackTo(ICheckTargetSunSpiritCollectedT _o)
	{
		_o.Type = Type;
		_o.DungeonId = DungeonId;
		_o.SunSpiritEntityId = SunSpiritEntityId;
		_o.IsCollected = IsCollected;
		_o.OnlinePlayerConditionTargetOption = new TOnlinePlayerConditionTargetUnion();
		_o.OnlinePlayerConditionTargetOption.Type = OnlinePlayerConditionTargetOptionType;
		switch (OnlinePlayerConditionTargetOptionType)
		{
		case TOnlinePlayerConditionTarget.IOnlinePlayerConditionTargetHost:
			_o.OnlinePlayerConditionTargetOption.Value = (this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetHost>().HasValue ? this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetHost>().Value.UnPack() : null);
			break;
		case TOnlinePlayerConditionTarget.IOnlinePlayerConditionTargetParticipator:
			_o.OnlinePlayerConditionTargetOption.Value = (this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetParticipator>().HasValue ? this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetParticipator>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckTargetSunSpiritCollected> Pack(FlatBufferBuilder builder, ICheckTargetSunSpiritCollectedT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TOnlinePlayerConditionTarget onlinePlayerConditionTargetOption_type = ((_o.OnlinePlayerConditionTargetOption != null) ? _o.OnlinePlayerConditionTargetOption.Type : TOnlinePlayerConditionTarget.NONE);
		int onlinePlayerConditionTargetOptionOffset = ((_o.OnlinePlayerConditionTargetOption != null) ? TOnlinePlayerConditionTargetUnion.Pack(builder, _o.OnlinePlayerConditionTargetOption) : 0);
		return CreateICheckTargetSunSpiritCollected(builder, _o.Type, _o.DungeonId, _o.SunSpiritEntityId, _o.IsCollected, onlinePlayerConditionTargetOption_type, onlinePlayerConditionTargetOptionOffset);
	}
}
