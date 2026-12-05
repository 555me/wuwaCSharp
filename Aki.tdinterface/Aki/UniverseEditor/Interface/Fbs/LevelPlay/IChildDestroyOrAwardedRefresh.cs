using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IChildDestroyOrAwardedRefresh : IFlatbufferObject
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

	public ILevelPlayRefreshCd? AwardedRefreshCd
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayRefreshCd).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ILevelPlayRefreshCd? ChildDestroyRefreshCd
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayRefreshCd).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChildDestroyOrAwardedRefresh GetRootAsIChildDestroyOrAwardedRefresh(ByteBuffer _bb)
	{
		return GetRootAsIChildDestroyOrAwardedRefresh(_bb, default);
	}

	public static IChildDestroyOrAwardedRefresh GetRootAsIChildDestroyOrAwardedRefresh(ByteBuffer _bb, IChildDestroyOrAwardedRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChildDestroyOrAwardedRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChildDestroyOrAwardedRefresh> CreateIChildDestroyOrAwardedRefresh(FlatBufferBuilder builder, ELevelPlayRefreshType Type = ELevelPlayRefreshType.None, Offset<ILevelPlayRefreshCd> AwardedRefreshCdOffset = default(Offset<ILevelPlayRefreshCd>), Offset<ILevelPlayRefreshCd> ChildDestroyRefreshCdOffset = default(Offset<ILevelPlayRefreshCd>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddChildDestroyRefreshCd(builder, ChildDestroyRefreshCdOffset);
		AddAwardedRefreshCd(builder, AwardedRefreshCdOffset);
		AddType(builder, Type);
		return EndIChildDestroyOrAwardedRefresh(builder);
	}

	public static void StartIChildDestroyOrAwardedRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRefreshType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAwardedRefreshCd(FlatBufferBuilder builder, Offset<ILevelPlayRefreshCd> awardedRefreshCdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, awardedRefreshCdOffset.Value, 0);
	}

	public static void AddChildDestroyRefreshCd(FlatBufferBuilder builder, Offset<ILevelPlayRefreshCd> childDestroyRefreshCdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, childDestroyRefreshCdOffset.Value, 0);
	}

	public static Offset<IChildDestroyOrAwardedRefresh> EndIChildDestroyOrAwardedRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChildDestroyOrAwardedRefresh>(builder.EndTable());
	}

	public IChildDestroyOrAwardedRefreshT UnPack()
	{
		IChildDestroyOrAwardedRefreshT childDestroyOrAwardedRefreshT = new IChildDestroyOrAwardedRefreshT();
		UnPackTo(childDestroyOrAwardedRefreshT);
		return childDestroyOrAwardedRefreshT;
	}

	public void UnPackTo(IChildDestroyOrAwardedRefreshT _o)
	{
		_o.Type = Type;
		_o.AwardedRefreshCd = (AwardedRefreshCd.HasValue ? AwardedRefreshCd.Value.UnPack() : null);
		_o.ChildDestroyRefreshCd = (ChildDestroyRefreshCd.HasValue ? ChildDestroyRefreshCd.Value.UnPack() : null);
	}

	public static Offset<IChildDestroyOrAwardedRefresh> Pack(FlatBufferBuilder builder, IChildDestroyOrAwardedRefreshT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ILevelPlayRefreshCd> awardedRefreshCdOffset = ((_o.AwardedRefreshCd == null) ? default(Offset<ILevelPlayRefreshCd>) : ILevelPlayRefreshCd.Pack(builder, _o.AwardedRefreshCd));
		Offset<ILevelPlayRefreshCd> childDestroyRefreshCdOffset = ((_o.ChildDestroyRefreshCd == null) ? default(Offset<ILevelPlayRefreshCd>) : ILevelPlayRefreshCd.Pack(builder, _o.ChildDestroyRefreshCd));
		return CreateIChildDestroyOrAwardedRefresh(builder, _o.Type, awardedRefreshCdOffset, childDestroyRefreshCdOffset);
	}
}
