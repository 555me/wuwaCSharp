using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleAirWallType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EToggleAirWall Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EToggleAirWall.Open;
			}
			return (EToggleAirWall)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IToggleAirWallType GetRootAsIToggleAirWallType(ByteBuffer _bb)
	{
		return GetRootAsIToggleAirWallType(_bb, default);
	}

	public static IToggleAirWallType GetRootAsIToggleAirWallType(ByteBuffer _bb, IToggleAirWallType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleAirWallType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IToggleAirWallType> CreateIToggleAirWallType(FlatBufferBuilder builder, EToggleAirWall Type = EToggleAirWall.Open)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIToggleAirWallType(builder);
	}

	public static void StartIToggleAirWallType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EToggleAirWall type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IToggleAirWallType> EndIToggleAirWallType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleAirWallType>(builder.EndTable());
	}

	public IToggleAirWallTypeT UnPack()
	{
		IToggleAirWallTypeT toggleAirWallTypeT = new IToggleAirWallTypeT();
		UnPackTo(toggleAirWallTypeT);
		return toggleAirWallTypeT;
	}

	public void UnPackTo(IToggleAirWallTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IToggleAirWallType> Pack(FlatBufferBuilder builder, IToggleAirWallTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIToggleAirWallType(builder, _o.Type);
	}
}
