using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct INoneRefresh : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayRefreshType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayRefreshType.None;
			}
			return (ELevelPlayRefreshType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INoneRefresh GetRootAsINoneRefresh(ByteBuffer _bb)
	{
		return GetRootAsINoneRefresh(_bb, default);
	}

	public static INoneRefresh GetRootAsINoneRefresh(ByteBuffer _bb, INoneRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INoneRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INoneRefresh> CreateINoneRefresh(FlatBufferBuilder builder, ELevelPlayRefreshType Type = ELevelPlayRefreshType.None)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINoneRefresh(builder);
	}

	public static void StartINoneRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRefreshType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INoneRefresh> EndINoneRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INoneRefresh>(builder.EndTable());
	}

	public INoneRefreshT UnPack()
	{
		INoneRefreshT noneRefreshT = new INoneRefreshT();
		UnPackTo(noneRefreshT);
		return noneRefreshT;
	}

	public void UnPackTo(INoneRefreshT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INoneRefresh> Pack(FlatBufferBuilder builder, INoneRefreshT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINoneRefresh(builder, _o.Type);
	}
}
