using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITrampleRayDetection : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrampleRayDetection GetRootAsITrampleRayDetection(ByteBuffer _bb)
	{
		return GetRootAsITrampleRayDetection(_bb, default);
	}

	public static ITrampleRayDetection GetRootAsITrampleRayDetection(ByteBuffer _bb, ITrampleRayDetection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrampleRayDetection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartITrampleRayDetection(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ITrampleRayDetection> EndITrampleRayDetection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrampleRayDetection>(builder.EndTable());
	}

	public ITrampleRayDetectionT UnPack()
	{
		ITrampleRayDetectionT trampleRayDetectionT = new ITrampleRayDetectionT();
		UnPackTo(trampleRayDetectionT);
		return trampleRayDetectionT;
	}

	public void UnPackTo(ITrampleRayDetectionT _o)
	{
	}

	public static Offset<ITrampleRayDetection> Pack(FlatBufferBuilder builder, ITrampleRayDetectionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartITrampleRayDetection(builder);
		return EndITrampleRayDetection(builder);
	}
}
