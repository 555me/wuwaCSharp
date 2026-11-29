using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetJigsawFoundation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ISetPieceState? Config
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ISetPieceState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetJigsawFoundation GetRootAsISetJigsawFoundation(ByteBuffer _bb)
	{
		return GetRootAsISetJigsawFoundation(_bb, default);
	}

	public static ISetJigsawFoundation GetRootAsISetJigsawFoundation(ByteBuffer _bb, ISetJigsawFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetJigsawFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetJigsawFoundation> CreateISetJigsawFoundation(FlatBufferBuilder builder, Offset<ISetPieceState> ConfigOffset = default(Offset<ISetPieceState>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddConfig(builder, ConfigOffset);
		return EndISetJigsawFoundation(builder);
	}

	public static void StartISetJigsawFoundation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddConfig(FlatBufferBuilder builder, Offset<ISetPieceState> configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, configOffset.Value, 0);
	}

	public static Offset<ISetJigsawFoundation> EndISetJigsawFoundation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetJigsawFoundation>(builder.EndTable());
	}

	public ISetJigsawFoundationT UnPack()
	{
		ISetJigsawFoundationT setJigsawFoundationT = new ISetJigsawFoundationT();
		UnPackTo(setJigsawFoundationT);
		return setJigsawFoundationT;
	}

	public void UnPackTo(ISetJigsawFoundationT _o)
	{
		_o.Config = (Config.HasValue ? Config.Value.UnPack() : null);
	}

	public static Offset<ISetJigsawFoundation> Pack(FlatBufferBuilder builder, ISetJigsawFoundationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISetPieceState> configOffset = ((_o.Config == null) ? default(Offset<ISetPieceState>) : ISetPieceState.Pack(builder, _o.Config));
		return CreateISetJigsawFoundation(builder, configOffset);
	}
}
