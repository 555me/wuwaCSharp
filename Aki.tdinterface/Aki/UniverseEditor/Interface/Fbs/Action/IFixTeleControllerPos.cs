using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFixTeleControllerPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFixTeleControllerPos GetRootAsIFixTeleControllerPos(ByteBuffer _bb)
	{
		return GetRootAsIFixTeleControllerPos(_bb, default);
	}

	public static IFixTeleControllerPos GetRootAsIFixTeleControllerPos(ByteBuffer _bb, IFixTeleControllerPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixTeleControllerPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIFixTeleControllerPos(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IFixTeleControllerPos> EndIFixTeleControllerPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixTeleControllerPos>(builder.EndTable());
	}

	public IFixTeleControllerPosT UnPack()
	{
		IFixTeleControllerPosT fixTeleControllerPosT = new IFixTeleControllerPosT();
		UnPackTo(fixTeleControllerPosT);
		return fixTeleControllerPosT;
	}

	public void UnPackTo(IFixTeleControllerPosT _o)
	{
	}

	public static Offset<IFixTeleControllerPos> Pack(FlatBufferBuilder builder, IFixTeleControllerPosT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIFixTeleControllerPos(builder);
		return EndIFixTeleControllerPos(builder);
	}
}
