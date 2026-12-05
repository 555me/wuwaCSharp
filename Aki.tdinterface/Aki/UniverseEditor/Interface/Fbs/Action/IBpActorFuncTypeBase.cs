using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBpActorFuncTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBpActorFuncType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBpActorFuncType.CarPaintChange;
			}
			return (EBpActorFuncType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBpActorFuncTypeBase GetRootAsIBpActorFuncTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIBpActorFuncTypeBase(_bb, default);
	}

	public static IBpActorFuncTypeBase GetRootAsIBpActorFuncTypeBase(ByteBuffer _bb, IBpActorFuncTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBpActorFuncTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBpActorFuncTypeBase> CreateIBpActorFuncTypeBase(FlatBufferBuilder builder, EBpActorFuncType Type = EBpActorFuncType.CarPaintChange)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBpActorFuncTypeBase(builder);
	}

	public static void StartIBpActorFuncTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBpActorFuncType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBpActorFuncTypeBase> EndIBpActorFuncTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBpActorFuncTypeBase>(builder.EndTable());
	}

	public IBpActorFuncTypeBaseT UnPack()
	{
		IBpActorFuncTypeBaseT bpActorFuncTypeBaseT = new IBpActorFuncTypeBaseT();
		UnPackTo(bpActorFuncTypeBaseT);
		return bpActorFuncTypeBaseT;
	}

	public void UnPackTo(IBpActorFuncTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBpActorFuncTypeBase> Pack(FlatBufferBuilder builder, IBpActorFuncTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBpActorFuncTypeBase(builder, _o.Type);
	}
}
