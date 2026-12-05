using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetJigsawFoundationType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetJigsawFoundationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetJigsawFoundationType.SetPieceState;
			}
			return (ESetJigsawFoundationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetJigsawFoundationType GetRootAsISetJigsawFoundationType(ByteBuffer _bb)
	{
		return GetRootAsISetJigsawFoundationType(_bb, default);
	}

	public static ISetJigsawFoundationType GetRootAsISetJigsawFoundationType(ByteBuffer _bb, ISetJigsawFoundationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetJigsawFoundationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetJigsawFoundationType> CreateISetJigsawFoundationType(FlatBufferBuilder builder, ESetJigsawFoundationType Type = ESetJigsawFoundationType.SetPieceState)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISetJigsawFoundationType(builder);
	}

	public static void StartISetJigsawFoundationType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESetJigsawFoundationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISetJigsawFoundationType> EndISetJigsawFoundationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetJigsawFoundationType>(builder.EndTable());
	}

	public ISetJigsawFoundationTypeT UnPack()
	{
		ISetJigsawFoundationTypeT setJigsawFoundationTypeT = new ISetJigsawFoundationTypeT();
		UnPackTo(setJigsawFoundationTypeT);
		return setJigsawFoundationTypeT;
	}

	public void UnPackTo(ISetJigsawFoundationTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISetJigsawFoundationType> Pack(FlatBufferBuilder builder, ISetJigsawFoundationTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetJigsawFoundationType(builder, _o.Type);
	}
}
