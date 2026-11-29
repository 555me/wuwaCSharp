using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFinishDoInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFinishDoInteract GetRootAsIFinishDoInteract(ByteBuffer _bb)
	{
		return GetRootAsIFinishDoInteract(_bb, default);
	}

	public static IFinishDoInteract GetRootAsIFinishDoInteract(ByteBuffer _bb, IFinishDoInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishDoInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIFinishDoInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IFinishDoInteract> EndIFinishDoInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishDoInteract>(builder.EndTable());
	}

	public IFinishDoInteractT UnPack()
	{
		IFinishDoInteractT finishDoInteractT = new IFinishDoInteractT();
		UnPackTo(finishDoInteractT);
		return finishDoInteractT;
	}

	public void UnPackTo(IFinishDoInteractT _o)
	{
	}

	public static Offset<IFinishDoInteract> Pack(FlatBufferBuilder builder, IFinishDoInteractT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIFinishDoInteract(builder);
		return EndIFinishDoInteract(builder);
	}
}
