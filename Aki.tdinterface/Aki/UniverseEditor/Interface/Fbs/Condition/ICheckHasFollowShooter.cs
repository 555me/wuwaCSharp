using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckHasFollowShooter : IFlatbufferObject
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

	public bool Has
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

	public int Id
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

	public static ICheckHasFollowShooter GetRootAsICheckHasFollowShooter(ByteBuffer _bb)
	{
		return GetRootAsICheckHasFollowShooter(_bb, default);
	}

	public static ICheckHasFollowShooter GetRootAsICheckHasFollowShooter(ByteBuffer _bb, ICheckHasFollowShooter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckHasFollowShooter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckHasFollowShooter> CreateICheckHasFollowShooter(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool Has = false, int Id = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddId(builder, Id);
		AddHas(builder, Has);
		AddType(builder, Type);
		return EndICheckHasFollowShooter(builder);
	}

	public static void StartICheckHasFollowShooter(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHas(FlatBufferBuilder builder, bool has)
	{
		builder.AddBool(1, has, false);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(2, id, 0);
	}

	public static Offset<ICheckHasFollowShooter> EndICheckHasFollowShooter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckHasFollowShooter>(builder.EndTable());
	}

	public ICheckHasFollowShooterT UnPack()
	{
		ICheckHasFollowShooterT checkHasFollowShooterT = new ICheckHasFollowShooterT();
		UnPackTo(checkHasFollowShooterT);
		return checkHasFollowShooterT;
	}

	public void UnPackTo(ICheckHasFollowShooterT _o)
	{
		_o.Type = Type;
		_o.Has = Has;
		_o.Id = Id;
	}

	public static Offset<ICheckHasFollowShooter> Pack(FlatBufferBuilder builder, ICheckHasFollowShooterT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckHasFollowShooter(builder, _o.Type, _o.Has, _o.Id);
	}
}
