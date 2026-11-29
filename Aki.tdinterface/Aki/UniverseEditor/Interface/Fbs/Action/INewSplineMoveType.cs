using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INewSplineMoveType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENewSplineMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENewSplineMoveType.FrontAxleTracking;
			}
			return (ENewSplineMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INewSplineMoveType GetRootAsINewSplineMoveType(ByteBuffer _bb)
	{
		return GetRootAsINewSplineMoveType(_bb, default);
	}

	public static INewSplineMoveType GetRootAsINewSplineMoveType(ByteBuffer _bb, INewSplineMoveType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INewSplineMoveType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INewSplineMoveType> CreateINewSplineMoveType(FlatBufferBuilder builder, ENewSplineMoveType Type = ENewSplineMoveType.FrontAxleTracking)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINewSplineMoveType(builder);
	}

	public static void StartINewSplineMoveType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENewSplineMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INewSplineMoveType> EndINewSplineMoveType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INewSplineMoveType>(builder.EndTable());
	}

	public INewSplineMoveTypeT UnPack()
	{
		INewSplineMoveTypeT newSplineMoveTypeT = new INewSplineMoveTypeT();
		UnPackTo(newSplineMoveTypeT);
		return newSplineMoveTypeT;
	}

	public void UnPackTo(INewSplineMoveTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INewSplineMoveType> Pack(FlatBufferBuilder builder, INewSplineMoveTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINewSplineMoveType(builder, _o.Type);
	}
}
