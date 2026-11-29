using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGetRewardByInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGetRewardByInteract GetRootAsIGetRewardByInteract(ByteBuffer _bb)
	{
		return GetRootAsIGetRewardByInteract(_bb, default);
	}

	public static IGetRewardByInteract GetRootAsIGetRewardByInteract(ByteBuffer _bb, IGetRewardByInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGetRewardByInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIGetRewardByInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IGetRewardByInteract> EndIGetRewardByInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGetRewardByInteract>(builder.EndTable());
	}

	public IGetRewardByInteractT UnPack()
	{
		IGetRewardByInteractT getRewardByInteractT = new IGetRewardByInteractT();
		UnPackTo(getRewardByInteractT);
		return getRewardByInteractT;
	}

	public void UnPackTo(IGetRewardByInteractT _o)
	{
	}

	public static Offset<IGetRewardByInteract> Pack(FlatBufferBuilder builder, IGetRewardByInteractT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIGetRewardByInteract(builder);
		return EndIGetRewardByInteract(builder);
	}
}
