using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDetectTrigger : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDetectTrigger GetRootAsIDetectTrigger(ByteBuffer _bb)
	{
		return GetRootAsIDetectTrigger(_bb, default);
	}

	public static IDetectTrigger GetRootAsIDetectTrigger(ByteBuffer _bb, IDetectTrigger obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDetectTrigger __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIDetectTrigger(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IDetectTrigger> EndIDetectTrigger(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDetectTrigger>(builder.EndTable());
	}

	public IDetectTriggerT UnPack()
	{
		IDetectTriggerT detectTriggerT = new IDetectTriggerT();
		UnPackTo(detectTriggerT);
		return detectTriggerT;
	}

	public void UnPackTo(IDetectTriggerT _o)
	{
	}

	public static Offset<IDetectTrigger> Pack(FlatBufferBuilder builder, IDetectTriggerT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIDetectTrigger(builder);
		return EndIDetectTrigger(builder);
	}
}
