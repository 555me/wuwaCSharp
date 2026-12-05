using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActivateGiantTotalProgressNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActivateGiantTotalProgressNode GetRootAsIActivateGiantTotalProgressNode(ByteBuffer _bb)
	{
		return GetRootAsIActivateGiantTotalProgressNode(_bb, default);
	}

	public static IActivateGiantTotalProgressNode GetRootAsIActivateGiantTotalProgressNode(ByteBuffer _bb, IActivateGiantTotalProgressNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActivateGiantTotalProgressNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIActivateGiantTotalProgressNode(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IActivateGiantTotalProgressNode> EndIActivateGiantTotalProgressNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActivateGiantTotalProgressNode>(builder.EndTable());
	}

	public IActivateGiantTotalProgressNodeT UnPack()
	{
		IActivateGiantTotalProgressNodeT activateGiantTotalProgressNodeT = new IActivateGiantTotalProgressNodeT();
		UnPackTo(activateGiantTotalProgressNodeT);
		return activateGiantTotalProgressNodeT;
	}

	public void UnPackTo(IActivateGiantTotalProgressNodeT _o)
	{
	}

	public static Offset<IActivateGiantTotalProgressNode> Pack(FlatBufferBuilder builder, IActivateGiantTotalProgressNodeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIActivateGiantTotalProgressNode(builder);
		return EndIActivateGiantTotalProgressNode(builder);
	}
}
