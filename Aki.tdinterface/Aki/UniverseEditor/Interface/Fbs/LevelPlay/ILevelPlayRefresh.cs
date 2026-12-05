using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayRefresh : IFlatbufferObject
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

	public static ILevelPlayRefresh GetRootAsILevelPlayRefresh(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayRefresh(_bb, default);
	}

	public static ILevelPlayRefresh GetRootAsILevelPlayRefresh(ByteBuffer _bb, ILevelPlayRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayRefresh> CreateILevelPlayRefresh(FlatBufferBuilder builder, ELevelPlayRefreshType Type = ELevelPlayRefreshType.None)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILevelPlayRefresh(builder);
	}

	public static void StartILevelPlayRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRefreshType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILevelPlayRefresh> EndILevelPlayRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayRefresh>(builder.EndTable());
	}

	public ILevelPlayRefreshT UnPack()
	{
		ILevelPlayRefreshT levelPlayRefreshT = new ILevelPlayRefreshT();
		UnPackTo(levelPlayRefreshT);
		return levelPlayRefreshT;
	}

	public void UnPackTo(ILevelPlayRefreshT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILevelPlayRefresh> Pack(FlatBufferBuilder builder, ILevelPlayRefreshT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelPlayRefresh(builder, _o.Type);
	}
}
