using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoHintStepInteract : IFlatbufferObject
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

	public static IWuWaGoHintStepInteract GetRootAsIWuWaGoHintStepInteract(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoHintStepInteract(_bb, default);
	}

	public static IWuWaGoHintStepInteract GetRootAsIWuWaGoHintStepInteract(ByteBuffer _bb, IWuWaGoHintStepInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoHintStepInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWuWaGoHintStepInteract> CreateIWuWaGoHintStepInteract(FlatBufferBuilder builder, EWuWaGoHintStepType Type = EWuWaGoHintStepType.Move)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWuWaGoHintStepInteract(builder);
	}

	public static void StartIWuWaGoHintStepInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWuWaGoHintStepType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWuWaGoHintStepInteract> EndIWuWaGoHintStepInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoHintStepInteract>(builder.EndTable());
	}

	public IWuWaGoHintStepInteractT UnPack()
	{
		IWuWaGoHintStepInteractT wuWaGoHintStepInteractT = new IWuWaGoHintStepInteractT();
		UnPackTo(wuWaGoHintStepInteractT);
		return wuWaGoHintStepInteractT;
	}

	public void UnPackTo(IWuWaGoHintStepInteractT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWuWaGoHintStepInteract> Pack(FlatBufferBuilder builder, IWuWaGoHintStepInteractT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWuWaGoHintStepInteract(builder, _o.Type);
	}
}
