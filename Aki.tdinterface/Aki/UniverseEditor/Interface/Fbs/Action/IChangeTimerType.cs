using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeTimerType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeTimerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeTimerType.Add;
			}
			return (EChangeTimerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeTimerType GetRootAsIChangeTimerType(ByteBuffer _bb)
	{
		return GetRootAsIChangeTimerType(_bb, default);
	}

	public static IChangeTimerType GetRootAsIChangeTimerType(ByteBuffer _bb, IChangeTimerType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeTimerType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeTimerType> CreateIChangeTimerType(FlatBufferBuilder builder, EChangeTimerType Type = EChangeTimerType.Add)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIChangeTimerType(builder);
	}

	public static void StartIChangeTimerType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EChangeTimerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IChangeTimerType> EndIChangeTimerType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeTimerType>(builder.EndTable());
	}

	public IChangeTimerTypeT UnPack()
	{
		IChangeTimerTypeT changeTimerTypeT = new IChangeTimerTypeT();
		UnPackTo(changeTimerTypeT);
		return changeTimerTypeT;
	}

	public void UnPackTo(IChangeTimerTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IChangeTimerType> Pack(FlatBufferBuilder builder, IChangeTimerTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangeTimerType(builder, _o.Type);
	}
}
