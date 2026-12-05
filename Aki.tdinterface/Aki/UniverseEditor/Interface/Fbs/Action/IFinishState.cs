using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFinishState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFinishState GetRootAsIFinishState(ByteBuffer _bb)
	{
		return GetRootAsIFinishState(_bb, default);
	}

	public static IFinishState GetRootAsIFinishState(ByteBuffer _bb, IFinishState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIFinishState(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IFinishState> EndIFinishState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishState>(builder.EndTable());
	}

	public IFinishStateT UnPack()
	{
		IFinishStateT finishStateT = new IFinishStateT();
		UnPackTo(finishStateT);
		return finishStateT;
	}

	public void UnPackTo(IFinishStateT _o)
	{
	}

	public static Offset<IFinishState> Pack(FlatBufferBuilder builder, IFinishStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIFinishState(builder);
		return EndIFinishState(builder);
	}
}
