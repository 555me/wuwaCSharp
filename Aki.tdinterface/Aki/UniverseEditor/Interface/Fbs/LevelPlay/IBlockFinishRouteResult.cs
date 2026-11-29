using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IBlockFinishRouteResult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartSkillResultType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartSkillResultType.NoBust;
			}
			return (EDartSkillResultType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ZoneCount
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBlockFinishRouteResult GetRootAsIBlockFinishRouteResult(ByteBuffer _bb)
	{
		return GetRootAsIBlockFinishRouteResult(_bb, default);
	}

	public static IBlockFinishRouteResult GetRootAsIBlockFinishRouteResult(ByteBuffer _bb, IBlockFinishRouteResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlockFinishRouteResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBlockFinishRouteResult> CreateIBlockFinishRouteResult(FlatBufferBuilder builder, EDartSkillResultType Type = EDartSkillResultType.NoBust, int ZoneCount = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddZoneCount(builder, ZoneCount);
		AddType(builder, Type);
		return EndIBlockFinishRouteResult(builder);
	}

	public static void StartIBlockFinishRouteResult(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDartSkillResultType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddZoneCount(FlatBufferBuilder builder, int zoneCount)
	{
		builder.AddInt(1, zoneCount, 0);
	}

	public static Offset<IBlockFinishRouteResult> EndIBlockFinishRouteResult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBlockFinishRouteResult>(builder.EndTable());
	}

	public IBlockFinishRouteResultT UnPack()
	{
		IBlockFinishRouteResultT blockFinishRouteResultT = new IBlockFinishRouteResultT();
		UnPackTo(blockFinishRouteResultT);
		return blockFinishRouteResultT;
	}

	public void UnPackTo(IBlockFinishRouteResultT _o)
	{
		_o.Type = Type;
		_o.ZoneCount = ZoneCount;
	}

	public static Offset<IBlockFinishRouteResult> Pack(FlatBufferBuilder builder, IBlockFinishRouteResultT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBlockFinishRouteResult(builder, _o.Type, _o.ZoneCount);
	}
}
