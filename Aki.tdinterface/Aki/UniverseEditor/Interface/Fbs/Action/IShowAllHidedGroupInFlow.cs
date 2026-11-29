using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowAllHidedGroupInFlow : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowAllHidedGroupInFlow GetRootAsIShowAllHidedGroupInFlow(ByteBuffer _bb)
	{
		return GetRootAsIShowAllHidedGroupInFlow(_bb, default);
	}

	public static IShowAllHidedGroupInFlow GetRootAsIShowAllHidedGroupInFlow(ByteBuffer _bb, IShowAllHidedGroupInFlow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowAllHidedGroupInFlow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIShowAllHidedGroupInFlow(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IShowAllHidedGroupInFlow> EndIShowAllHidedGroupInFlow(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowAllHidedGroupInFlow>(builder.EndTable());
	}

	public IShowAllHidedGroupInFlowT UnPack()
	{
		IShowAllHidedGroupInFlowT showAllHidedGroupInFlowT = new IShowAllHidedGroupInFlowT();
		UnPackTo(showAllHidedGroupInFlowT);
		return showAllHidedGroupInFlowT;
	}

	public void UnPackTo(IShowAllHidedGroupInFlowT _o)
	{
	}

	public static Offset<IShowAllHidedGroupInFlow> Pack(FlatBufferBuilder builder, IShowAllHidedGroupInFlowT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIShowAllHidedGroupInFlow(builder);
		return EndIShowAllHidedGroupInFlow(builder);
	}
}
