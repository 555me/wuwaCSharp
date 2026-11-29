using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableUiOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUiOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUiOperationType.Enable;
			}
			return (EUiOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableUiOperation GetRootAsIEnableUiOperation(ByteBuffer _bb)
	{
		return GetRootAsIEnableUiOperation(_bb, default);
	}

	public static IEnableUiOperation GetRootAsIEnableUiOperation(ByteBuffer _bb, IEnableUiOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableUiOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableUiOperation> CreateIEnableUiOperation(FlatBufferBuilder builder, EUiOperationType Type = EUiOperationType.Enable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEnableUiOperation(builder);
	}

	public static void StartIEnableUiOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EUiOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEnableUiOperation> EndIEnableUiOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableUiOperation>(builder.EndTable());
	}

	public IEnableUiOperationT UnPack()
	{
		IEnableUiOperationT enableUiOperationT = new IEnableUiOperationT();
		UnPackTo(enableUiOperationT);
		return enableUiOperationT;
	}

	public void UnPackTo(IEnableUiOperationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEnableUiOperation> Pack(FlatBufferBuilder builder, IEnableUiOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableUiOperation(builder, _o.Type);
	}
}
