using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActionParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActionParams GetRootAsIActionParams(ByteBuffer _bb)
	{
		return GetRootAsIActionParams(_bb, default);
	}

	public static IActionParams GetRootAsIActionParams(ByteBuffer _bb, IActionParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActionParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIActionParams(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IActionParams> EndIActionParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActionParams>(builder.EndTable());
	}

	public IActionParamsT UnPack()
	{
		IActionParamsT actionParamsT = new IActionParamsT();
		UnPackTo(actionParamsT);
		return actionParamsT;
	}

	public void UnPackTo(IActionParamsT _o)
	{
	}

	public static Offset<IActionParams> Pack(FlatBufferBuilder builder, IActionParamsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIActionParams(builder);
		return EndIActionParams(builder);
	}
}
