using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsInDollGrabGamePlay : IFlatbufferObject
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

	public bool IsIn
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

	public int DollGrabEntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckIsInDollGrabGamePlay GetRootAsICheckIsInDollGrabGamePlay(ByteBuffer _bb)
	{
		return GetRootAsICheckIsInDollGrabGamePlay(_bb, default);
	}

	public static ICheckIsInDollGrabGamePlay GetRootAsICheckIsInDollGrabGamePlay(ByteBuffer _bb, ICheckIsInDollGrabGamePlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsInDollGrabGamePlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsInDollGrabGamePlay> CreateICheckIsInDollGrabGamePlay(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsIn = false, int DollGrabEntityId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDollGrabEntityId(builder, DollGrabEntityId);
		AddIsIn(builder, IsIn);
		AddType(builder, Type);
		return EndICheckIsInDollGrabGamePlay(builder);
	}

	public static void StartICheckIsInDollGrabGamePlay(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsIn(FlatBufferBuilder builder, bool isIn)
	{
		builder.AddBool(1, isIn, false);
	}

	public static void AddDollGrabEntityId(FlatBufferBuilder builder, int dollGrabEntityId)
	{
		builder.AddInt(2, dollGrabEntityId, 0);
	}

	public static Offset<ICheckIsInDollGrabGamePlay> EndICheckIsInDollGrabGamePlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsInDollGrabGamePlay>(builder.EndTable());
	}

	public ICheckIsInDollGrabGamePlayT UnPack()
	{
		ICheckIsInDollGrabGamePlayT checkIsInDollGrabGamePlayT = new ICheckIsInDollGrabGamePlayT();
		UnPackTo(checkIsInDollGrabGamePlayT);
		return checkIsInDollGrabGamePlayT;
	}

	public void UnPackTo(ICheckIsInDollGrabGamePlayT _o)
	{
		_o.Type = Type;
		_o.IsIn = IsIn;
		_o.DollGrabEntityId = DollGrabEntityId;
	}

	public static Offset<ICheckIsInDollGrabGamePlay> Pack(FlatBufferBuilder builder, ICheckIsInDollGrabGamePlayT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsInDollGrabGamePlay(builder, _o.Type, _o.IsIn, _o.DollGrabEntityId);
	}
}
