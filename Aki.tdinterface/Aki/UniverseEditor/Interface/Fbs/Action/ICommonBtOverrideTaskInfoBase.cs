using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonBtOverrideTaskInfoBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonBtPlaceholderTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonBtPlaceholderTargetType.Action;
			}
			return (ECommonBtPlaceholderTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICommonBtOverrideTaskInfoBase GetRootAsICommonBtOverrideTaskInfoBase(ByteBuffer _bb)
	{
		return GetRootAsICommonBtOverrideTaskInfoBase(_bb, default);
	}

	public static ICommonBtOverrideTaskInfoBase GetRootAsICommonBtOverrideTaskInfoBase(ByteBuffer _bb, ICommonBtOverrideTaskInfoBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtOverrideTaskInfoBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonBtOverrideTaskInfoBase> CreateICommonBtOverrideTaskInfoBase(FlatBufferBuilder builder, ECommonBtPlaceholderTargetType Type = ECommonBtPlaceholderTargetType.Action)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICommonBtOverrideTaskInfoBase(builder);
	}

	public static void StartICommonBtOverrideTaskInfoBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonBtPlaceholderTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICommonBtOverrideTaskInfoBase> EndICommonBtOverrideTaskInfoBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtOverrideTaskInfoBase>(builder.EndTable());
	}

	public ICommonBtOverrideTaskInfoBaseT UnPack()
	{
		ICommonBtOverrideTaskInfoBaseT commonBtOverrideTaskInfoBaseT = new ICommonBtOverrideTaskInfoBaseT();
		UnPackTo(commonBtOverrideTaskInfoBaseT);
		return commonBtOverrideTaskInfoBaseT;
	}

	public void UnPackTo(ICommonBtOverrideTaskInfoBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICommonBtOverrideTaskInfoBase> Pack(FlatBufferBuilder builder, ICommonBtOverrideTaskInfoBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICommonBtOverrideTaskInfoBase(builder, _o.Type);
	}
}
