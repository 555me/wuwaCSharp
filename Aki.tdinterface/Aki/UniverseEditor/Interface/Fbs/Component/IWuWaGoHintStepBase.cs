using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoHintStepBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoHintStepType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoHintStepType.Move;
			}
			return (EWuWaGoHintStepType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWuWaGoHintStepBase GetRootAsIWuWaGoHintStepBase(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoHintStepBase(_bb, default);
	}

	public static IWuWaGoHintStepBase GetRootAsIWuWaGoHintStepBase(ByteBuffer _bb, IWuWaGoHintStepBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoHintStepBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWuWaGoHintStepBase> CreateIWuWaGoHintStepBase(FlatBufferBuilder builder, EWuWaGoHintStepType Type = EWuWaGoHintStepType.Move)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWuWaGoHintStepBase(builder);
	}

	public static void StartIWuWaGoHintStepBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWuWaGoHintStepType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWuWaGoHintStepBase> EndIWuWaGoHintStepBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoHintStepBase>(builder.EndTable());
	}

	public IWuWaGoHintStepBaseT UnPack()
	{
		IWuWaGoHintStepBaseT wuWaGoHintStepBaseT = new IWuWaGoHintStepBaseT();
		UnPackTo(wuWaGoHintStepBaseT);
		return wuWaGoHintStepBaseT;
	}

	public void UnPackTo(IWuWaGoHintStepBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWuWaGoHintStepBase> Pack(FlatBufferBuilder builder, IWuWaGoHintStepBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWuWaGoHintStepBase(builder, _o.Type);
	}
}
