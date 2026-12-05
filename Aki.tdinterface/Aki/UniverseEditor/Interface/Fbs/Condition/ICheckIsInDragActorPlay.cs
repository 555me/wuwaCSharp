using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsInDragActorPlay : IFlatbufferObject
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

	public static ICheckIsInDragActorPlay GetRootAsICheckIsInDragActorPlay(ByteBuffer _bb)
	{
		return GetRootAsICheckIsInDragActorPlay(_bb, default);
	}

	public static ICheckIsInDragActorPlay GetRootAsICheckIsInDragActorPlay(ByteBuffer _bb, ICheckIsInDragActorPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsInDragActorPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsInDragActorPlay> CreateICheckIsInDragActorPlay(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsIn = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsIn(builder, IsIn);
		AddType(builder, Type);
		return EndICheckIsInDragActorPlay(builder);
	}

	public static void StartICheckIsInDragActorPlay(FlatBufferBuilder builder)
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

	public static Offset<ICheckIsInDragActorPlay> EndICheckIsInDragActorPlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsInDragActorPlay>(builder.EndTable());
	}

	public ICheckIsInDragActorPlayT UnPack()
	{
		ICheckIsInDragActorPlayT checkIsInDragActorPlayT = new ICheckIsInDragActorPlayT();
		UnPackTo(checkIsInDragActorPlayT);
		return checkIsInDragActorPlayT;
	}

	public void UnPackTo(ICheckIsInDragActorPlayT _o)
	{
		_o.Type = Type;
		_o.IsIn = IsIn;
	}

	public static Offset<ICheckIsInDragActorPlay> Pack(FlatBufferBuilder builder, ICheckIsInDragActorPlayT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsInDragActorPlay(builder, _o.Type, _o.IsIn);
	}
}
