using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckCurrentRole : IFlatbufferObject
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

	public int RoleId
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TOnlinePlayerConditionTarget OnlinePlayerConditionTargetOptionType
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ICheckCurrentRole GetRootAsICheckCurrentRole(ByteBuffer _bb)
	{
		return GetRootAsICheckCurrentRole(_bb, default);
	}

	public static ICheckCurrentRole GetRootAsICheckCurrentRole(ByteBuffer _bb, ICheckCurrentRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckCurrentRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? OnlinePlayerConditionTargetOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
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

	public static Offset<ICheckCurrentRole> CreateICheckCurrentRole(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int RoleId = 0, ECompare Compare = ECompare.Eq, TOnlinePlayerConditionTarget OnlinePlayerConditionTargetOption_type = TOnlinePlayerConditionTarget.NONE, int OnlinePlayerConditionTargetOptionOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddOnlinePlayerConditionTargetOption(builder, OnlinePlayerConditionTargetOptionOffset);
		AddRoleId(builder, RoleId);
		AddOnlinePlayerConditionTargetOptionType(builder, OnlinePlayerConditionTargetOption_type);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckCurrentRole(builder);
	}

	public static void StartICheckCurrentRole(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRoleId(FlatBufferBuilder builder, int roleId)
	{
		builder.AddInt(1, roleId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddOnlinePlayerConditionTargetOptionType(FlatBufferBuilder builder, TOnlinePlayerConditionTarget onlinePlayerConditionTargetOptionType)
	{
		builder.AddByte(3, (byte)onlinePlayerConditionTargetOptionType, (byte)0);
	}

	public static void AddOnlinePlayerConditionTargetOption(FlatBufferBuilder builder, int onlinePlayerConditionTargetOptionOffset)
	{
		builder.AddOffset(4, onlinePlayerConditionTargetOptionOffset, 0);
	}

	public static Offset<ICheckCurrentRole> EndICheckCurrentRole(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckCurrentRole>(builder.EndTable());
	}

	public ICheckCurrentRoleT UnPack()
	{
		ICheckCurrentRoleT checkCurrentRoleT = new ICheckCurrentRoleT();
		UnPackTo(checkCurrentRoleT);
		return checkCurrentRoleT;
	}

	public void UnPackTo(ICheckCurrentRoleT _o)
	{
		_o.Type = Type;
		_o.RoleId = RoleId;
		_o.Compare = Compare;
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

	public static Offset<ICheckCurrentRole> Pack(FlatBufferBuilder builder, ICheckCurrentRoleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TOnlinePlayerConditionTarget onlinePlayerConditionTargetOption_type = ((_o.OnlinePlayerConditionTargetOption != null) ? _o.OnlinePlayerConditionTargetOption.Type : TOnlinePlayerConditionTarget.NONE);
		int onlinePlayerConditionTargetOptionOffset = ((_o.OnlinePlayerConditionTargetOption != null) ? TOnlinePlayerConditionTargetUnion.Pack(builder, _o.OnlinePlayerConditionTargetOption) : 0);
		return CreateICheckCurrentRole(builder, _o.Type, _o.RoleId, _o.Compare, onlinePlayerConditionTargetOption_type, onlinePlayerConditionTargetOptionOffset);
	}
}
