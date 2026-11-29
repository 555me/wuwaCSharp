using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IItemChangeAdsorbateState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IItemChangeAdsorbateState GetRootAsIItemChangeAdsorbateState(ByteBuffer _bb)
	{
		return GetRootAsIItemChangeAdsorbateState(_bb, default);
	}

	public static IItemChangeAdsorbateState GetRootAsIItemChangeAdsorbateState(ByteBuffer _bb, IItemChangeAdsorbateState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemChangeAdsorbateState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIItemChangeAdsorbateState(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IItemChangeAdsorbateState> EndIItemChangeAdsorbateState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemChangeAdsorbateState>(builder.EndTable());
	}

	public IItemChangeAdsorbateStateT UnPack()
	{
		IItemChangeAdsorbateStateT itemChangeAdsorbateStateT = new IItemChangeAdsorbateStateT();
		UnPackTo(itemChangeAdsorbateStateT);
		return itemChangeAdsorbateStateT;
	}

	public void UnPackTo(IItemChangeAdsorbateStateT _o)
	{
	}

	public static Offset<IItemChangeAdsorbateState> Pack(FlatBufferBuilder builder, IItemChangeAdsorbateStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIItemChangeAdsorbateState(builder);
		return EndIItemChangeAdsorbateState(builder);
	}
}
