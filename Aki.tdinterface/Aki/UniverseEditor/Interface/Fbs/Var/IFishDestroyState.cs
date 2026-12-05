using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IFishDestroyState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFishState Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFishState.Idle;
			}
			return (EFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DissolveDuration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFishDestroyState GetRootAsIFishDestroyState(ByteBuffer _bb)
	{
		return GetRootAsIFishDestroyState(_bb, default);
	}

	public static IFishDestroyState GetRootAsIFishDestroyState(ByteBuffer _bb, IFishDestroyState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFishDestroyState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFishDestroyState> CreateIFishDestroyState(FlatBufferBuilder builder, EFishState Type = EFishState.Idle, float DissolveDuration = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDissolveDuration(builder, DissolveDuration);
		AddType(builder, Type);
		return EndIFishDestroyState(builder);
	}

	public static void StartIFishDestroyState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFishState type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDissolveDuration(FlatBufferBuilder builder, float dissolveDuration)
	{
		builder.AddFloat(1, dissolveDuration, 0.0);
	}

	public static Offset<IFishDestroyState> EndIFishDestroyState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFishDestroyState>(builder.EndTable());
	}

	public IFishDestroyStateT UnPack()
	{
		IFishDestroyStateT fishDestroyStateT = new IFishDestroyStateT();
		UnPackTo(fishDestroyStateT);
		return fishDestroyStateT;
	}

	public void UnPackTo(IFishDestroyStateT _o)
	{
		_o.Type = Type;
		_o.DissolveDuration = DissolveDuration;
	}

	public static Offset<IFishDestroyState> Pack(FlatBufferBuilder builder, IFishDestroyStateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFishDestroyState(builder, _o.Type, _o.DissolveDuration);
	}
}
