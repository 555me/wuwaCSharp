using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneBulletGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EntityState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public long BulletId
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrafficBulletLogic? CustomBulletLogic
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ITrafficBulletLogic).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneBulletGroup GetRootAsISceneBulletGroup(ByteBuffer _bb)
	{
		return GetRootAsISceneBulletGroup(_bb, default);
	}

	public static ISceneBulletGroup GetRootAsISceneBulletGroup(ByteBuffer _bb, ISceneBulletGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneBulletGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEntityStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEntityStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ISceneBulletGroup> CreateISceneBulletGroup(FlatBufferBuilder builder, StringOffset EntityStateOffset = default(StringOffset), long BulletId = 0L, Offset<IVectorInfo> RangeOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), Offset<ITrafficBulletLogic> CustomBulletLogicOffset = default(Offset<ITrafficBulletLogic>))
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBulletId(builder, BulletId);
		AddCustomBulletLogic(builder, CustomBulletLogicOffset);
		AddOffset(builder, OffsetOffset);
		AddRange(builder, RangeOffset);
		AddEntityState(builder, EntityStateOffset);
		return EndISceneBulletGroup(builder);
	}

	public static void StartISceneBulletGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEntityState(FlatBufferBuilder builder, StringOffset entityStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityStateOffset.Value, 0);
	}

	public static void AddBulletId(FlatBufferBuilder builder, long bulletId)
	{
		builder.AddLong(1, bulletId, 0L);
	}

	public static void AddRange(FlatBufferBuilder builder, Offset<IVectorInfo> rangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rangeOffset.Value, 0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, offsetOffset.Value, 0);
	}

	public static void AddCustomBulletLogic(FlatBufferBuilder builder, Offset<ITrafficBulletLogic> customBulletLogicOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, customBulletLogicOffset.Value, 0);
	}

	public static Offset<ISceneBulletGroup> EndISceneBulletGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneBulletGroup>(builder.EndTable());
	}

	public ISceneBulletGroupT UnPack()
	{
		ISceneBulletGroupT sceneBulletGroupT = new ISceneBulletGroupT();
		UnPackTo(sceneBulletGroupT);
		return sceneBulletGroupT;
	}

	public void UnPackTo(ISceneBulletGroupT _o)
	{
		_o.EntityState = EntityState;
		_o.BulletId = BulletId;
		_o.Range = (Range.HasValue ? Range.Value.UnPack() : null);
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.CustomBulletLogic = (CustomBulletLogic.HasValue ? CustomBulletLogic.Value.UnPack() : null);
	}

	public static Offset<ISceneBulletGroup> Pack(FlatBufferBuilder builder, ISceneBulletGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset entityStateOffset = ((_o.EntityState == null) ? default(StringOffset) : builder.CreateString(_o.EntityState));
		Offset<IVectorInfo> rangeOffset = ((_o.Range == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Range));
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		Offset<ITrafficBulletLogic> customBulletLogicOffset = ((_o.CustomBulletLogic == null) ? default(Offset<ITrafficBulletLogic>) : ITrafficBulletLogic.Pack(builder, _o.CustomBulletLogic));
		return CreateISceneBulletGroup(builder, entityStateOffset, _o.BulletId, rangeOffset, offsetOffset, customBulletLogicOffset);
	}
}
