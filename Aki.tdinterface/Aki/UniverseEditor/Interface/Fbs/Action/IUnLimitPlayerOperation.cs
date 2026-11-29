using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUnLimitPlayerOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUnLimitPlayerOperation GetRootAsIUnLimitPlayerOperation(ByteBuffer _bb)
	{
		return GetRootAsIUnLimitPlayerOperation(_bb, default);
	}

	public static IUnLimitPlayerOperation GetRootAsIUnLimitPlayerOperation(ByteBuffer _bb, IUnLimitPlayerOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnLimitPlayerOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIUnLimitPlayerOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IUnLimitPlayerOperation> EndIUnLimitPlayerOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUnLimitPlayerOperation>(builder.EndTable());
	}

	public IUnLimitPlayerOperationT UnPack()
	{
		IUnLimitPlayerOperationT unLimitPlayerOperationT = new IUnLimitPlayerOperationT();
		UnPackTo(unLimitPlayerOperationT);
		return unLimitPlayerOperationT;
	}

	public void UnPackTo(IUnLimitPlayerOperationT _o)
	{
	}

	public static Offset<IUnLimitPlayerOperation> Pack(FlatBufferBuilder builder, IUnLimitPlayerOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIUnLimitPlayerOperation(builder);
		return EndIUnLimitPlayerOperation(builder);
	}
}
