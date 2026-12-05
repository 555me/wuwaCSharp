using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemoveEntityDecoration : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityDecorationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityDecorationType.Add;
			}
			return (EEntityDecorationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemoveEntityDecoration GetRootAsIRemoveEntityDecoration(ByteBuffer _bb)
	{
		return GetRootAsIRemoveEntityDecoration(_bb, default);
	}

	public static IRemoveEntityDecoration GetRootAsIRemoveEntityDecoration(ByteBuffer _bb, IRemoveEntityDecoration obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemoveEntityDecoration __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRemoveEntityDecoration> CreateIRemoveEntityDecoration(FlatBufferBuilder builder, EEntityDecorationType Type = EEntityDecorationType.Add)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRemoveEntityDecoration(builder);
	}

	public static void StartIRemoveEntityDecoration(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityDecorationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRemoveEntityDecoration> EndIRemoveEntityDecoration(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemoveEntityDecoration>(builder.EndTable());
	}

	public IRemoveEntityDecorationT UnPack()
	{
		IRemoveEntityDecorationT removeEntityDecorationT = new IRemoveEntityDecorationT();
		UnPackTo(removeEntityDecorationT);
		return removeEntityDecorationT;
	}

	public void UnPackTo(IRemoveEntityDecorationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRemoveEntityDecoration> Pack(FlatBufferBuilder builder, IRemoveEntityDecorationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRemoveEntityDecoration(builder, _o.Type);
	}
}
