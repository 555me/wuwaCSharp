using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActivateResetPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActivateResetPoint GetRootAsIActivateResetPoint(ByteBuffer _bb)
	{
		return GetRootAsIActivateResetPoint(_bb, default);
	}

	public static IActivateResetPoint GetRootAsIActivateResetPoint(ByteBuffer _bb, IActivateResetPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActivateResetPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIActivateResetPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IActivateResetPoint> EndIActivateResetPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActivateResetPoint>(builder.EndTable());
	}

	public IActivateResetPointT UnPack()
	{
		IActivateResetPointT activateResetPointT = new IActivateResetPointT();
		UnPackTo(activateResetPointT);
		return activateResetPointT;
	}

	public void UnPackTo(IActivateResetPointT _o)
	{
	}

	public static Offset<IActivateResetPoint> Pack(FlatBufferBuilder builder, IActivateResetPointT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIActivateResetPoint(builder);
		return EndIActivateResetPoint(builder);
	}
}
