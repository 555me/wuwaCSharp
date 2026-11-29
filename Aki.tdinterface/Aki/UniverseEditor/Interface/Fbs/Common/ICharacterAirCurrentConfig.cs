using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct ICharacterAirCurrentConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public long BulletId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICharacterAirCurrentConfig GetRootAsICharacterAirCurrentConfig(ByteBuffer _bb)
	{
		return GetRootAsICharacterAirCurrentConfig(_bb, default);
	}

	public static ICharacterAirCurrentConfig GetRootAsICharacterAirCurrentConfig(ByteBuffer _bb, ICharacterAirCurrentConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterAirCurrentConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICharacterAirCurrentConfig> CreateICharacterAirCurrentConfig(FlatBufferBuilder builder, long BulletId = 0L, Offset<IVectorInfo> RangeOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBulletId(builder, BulletId);
		AddOffset(builder, OffsetOffset);
		AddRange(builder, RangeOffset);
		return EndICharacterAirCurrentConfig(builder);
	}

	public static void StartICharacterAirCurrentConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddBulletId(FlatBufferBuilder builder, long bulletId)
	{
		builder.AddLong(0, bulletId, 0L);
	}

	public static void AddRange(FlatBufferBuilder builder, Offset<IVectorInfo> rangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rangeOffset.Value, 0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, offsetOffset.Value, 0);
	}

	public static Offset<ICharacterAirCurrentConfig> EndICharacterAirCurrentConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICharacterAirCurrentConfig>(builder.EndTable());
	}

	public ICharacterAirCurrentConfigT UnPack()
	{
		ICharacterAirCurrentConfigT characterAirCurrentConfigT = new ICharacterAirCurrentConfigT();
		UnPackTo(characterAirCurrentConfigT);
		return characterAirCurrentConfigT;
	}

	public void UnPackTo(ICharacterAirCurrentConfigT _o)
	{
		_o.BulletId = BulletId;
		_o.Range = (Range.HasValue ? Range.Value.UnPack() : null);
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
	}

	public static Offset<ICharacterAirCurrentConfig> Pack(FlatBufferBuilder builder, ICharacterAirCurrentConfigT _o)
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
		Offset<IVectorInfo> rangeOffset = ((_o.Range == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Range));
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		return CreateICharacterAirCurrentConfig(builder, _o.BulletId, rangeOffset, offsetOffset);
	}
}
