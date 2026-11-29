using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInteractPointConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractUnlockType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractUnlockType.Sequence;
			}
			return (EInteractUnlockType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractPointConfig GetRootAsIInteractPointConfig(ByteBuffer _bb)
	{
		return GetRootAsIInteractPointConfig(_bb, default);
	}

	public static IInteractPointConfig GetRootAsIInteractPointConfig(ByteBuffer _bb, IInteractPointConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractPointConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractPointConfig> CreateIInteractPointConfig(FlatBufferBuilder builder, EInteractUnlockType Type = EInteractUnlockType.Sequence)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInteractPointConfig(builder);
	}

	public static void StartIInteractPointConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractUnlockType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInteractPointConfig> EndIInteractPointConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractPointConfig>(builder.EndTable());
	}

	public IInteractPointConfigT UnPack()
	{
		IInteractPointConfigT interactPointConfigT = new IInteractPointConfigT();
		UnPackTo(interactPointConfigT);
		return interactPointConfigT;
	}

	public void UnPackTo(IInteractPointConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInteractPointConfig> Pack(FlatBufferBuilder builder, IInteractPointConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractPointConfig(builder, _o.Type);
	}
}
