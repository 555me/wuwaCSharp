using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITetrisTriggerDelayFall : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITetrisTriggerDelayFall GetRootAsITetrisTriggerDelayFall(ByteBuffer _bb)
	{
		return GetRootAsITetrisTriggerDelayFall(_bb, default);
	}

	public static ITetrisTriggerDelayFall GetRootAsITetrisTriggerDelayFall(ByteBuffer _bb, ITetrisTriggerDelayFall obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisTriggerDelayFall __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartITetrisTriggerDelayFall(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ITetrisTriggerDelayFall> EndITetrisTriggerDelayFall(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisTriggerDelayFall>(builder.EndTable());
	}

	public ITetrisTriggerDelayFallT UnPack()
	{
		ITetrisTriggerDelayFallT tetrisTriggerDelayFallT = new ITetrisTriggerDelayFallT();
		UnPackTo(tetrisTriggerDelayFallT);
		return tetrisTriggerDelayFallT;
	}

	public void UnPackTo(ITetrisTriggerDelayFallT _o)
	{
	}

	public static Offset<ITetrisTriggerDelayFall> Pack(FlatBufferBuilder builder, ITetrisTriggerDelayFallT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartITetrisTriggerDelayFall(builder);
		return EndITetrisTriggerDelayFall(builder);
	}
}
