using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRestorePhantom : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRestorePhantom GetRootAsIRestorePhantom(ByteBuffer _bb)
	{
		return GetRootAsIRestorePhantom(_bb, default);
	}

	public static IRestorePhantom GetRootAsIRestorePhantom(ByteBuffer _bb, IRestorePhantom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRestorePhantom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIRestorePhantom(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IRestorePhantom> EndIRestorePhantom(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRestorePhantom>(builder.EndTable());
	}

	public IRestorePhantomT UnPack()
	{
		IRestorePhantomT restorePhantomT = new IRestorePhantomT();
		UnPackTo(restorePhantomT);
		return restorePhantomT;
	}

	public void UnPackTo(IRestorePhantomT _o)
	{
	}

	public static Offset<IRestorePhantom> Pack(FlatBufferBuilder builder, IRestorePhantomT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIRestorePhantom(builder);
		return EndIRestorePhantom(builder);
	}
}
