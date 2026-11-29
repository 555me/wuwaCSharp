using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsInRideFlyingCarGameplay : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckIsInRideFlyingCarGameplay GetRootAsICheckIsInRideFlyingCarGameplay(ByteBuffer _bb)
	{
		return GetRootAsICheckIsInRideFlyingCarGameplay(_bb, default);
	}

	public static ICheckIsInRideFlyingCarGameplay GetRootAsICheckIsInRideFlyingCarGameplay(ByteBuffer _bb, ICheckIsInRideFlyingCarGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsInRideFlyingCarGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsInRideFlyingCarGameplay> CreateICheckIsInRideFlyingCarGameplay(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsIn = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsIn(builder, IsIn);
		AddType(builder, Type);
		return EndICheckIsInRideFlyingCarGameplay(builder);
	}

	public static void StartICheckIsInRideFlyingCarGameplay(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsIn(FlatBufferBuilder builder, bool isIn)
	{
		builder.AddBool(1, isIn, false);
	}

	public static Offset<ICheckIsInRideFlyingCarGameplay> EndICheckIsInRideFlyingCarGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsInRideFlyingCarGameplay>(builder.EndTable());
	}

	public ICheckIsInRideFlyingCarGameplayT UnPack()
	{
		ICheckIsInRideFlyingCarGameplayT checkIsInRideFlyingCarGameplayT = new ICheckIsInRideFlyingCarGameplayT();
		UnPackTo(checkIsInRideFlyingCarGameplayT);
		return checkIsInRideFlyingCarGameplayT;
	}

	public void UnPackTo(ICheckIsInRideFlyingCarGameplayT _o)
	{
		_o.Type = Type;
		_o.IsIn = IsIn;
	}

	public static Offset<ICheckIsInRideFlyingCarGameplay> Pack(FlatBufferBuilder builder, ICheckIsInRideFlyingCarGameplayT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsInRideFlyingCarGameplay(builder, _o.Type, _o.IsIn);
	}
}
