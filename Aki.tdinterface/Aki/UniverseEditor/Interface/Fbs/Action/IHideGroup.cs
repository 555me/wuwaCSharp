using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string GroupKey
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

	public THideGroupConfig HideConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return THideGroupConfig.NONE;
			}
			return (THideGroupConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsHidePasserByNpc
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHideGroup GetRootAsIHideGroup(ByteBuffer _bb)
	{
		return GetRootAsIHideGroup(_bb, default);
	}

	public static IHideGroup GetRootAsIHideGroup(ByteBuffer _bb, IHideGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGroupKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetGroupKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? HideConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHideSpecifyDataLayers HideConfigAsIHideSpecifyDataLayers()
	{
		return this.HideConfig<IHideSpecifyDataLayers>().Value;
	}

	public IHideSpecifyEntityGroup HideConfigAsIHideSpecifyEntityGroup()
	{
		return this.HideConfig<IHideSpecifyEntityGroup>().Value;
	}

	public IHideSpecifyLevelPlayGroup HideConfigAsIHideSpecifyLevelPlayGroup()
	{
		return this.HideConfig<IHideSpecifyLevelPlayGroup>().Value;
	}

	public IHideWorldEntityAndLevelPlayGroup HideConfigAsIHideWorldEntityAndLevelPlayGroup()
	{
		return this.HideConfig<IHideWorldEntityAndLevelPlayGroup>().Value;
	}

	public IHideWorldMonsterAndMonsterTreasureGroup HideConfigAsIHideWorldMonsterAndMonsterTreasureGroup()
	{
		return this.HideConfig<IHideWorldMonsterAndMonsterTreasureGroup>().Value;
	}

	public static Offset<IHideGroup> CreateIHideGroup(FlatBufferBuilder builder, StringOffset GroupKeyOffset = default(StringOffset), THideGroupConfig HideConfig_type = THideGroupConfig.NONE, int HideConfigOffset = 0, bool IsHidePasserByNpc = false, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddHideConfig(builder, HideConfigOffset);
		AddGroupKey(builder, GroupKeyOffset);
		AddNullMask(builder, NullMask);
		AddIsHidePasserByNpc(builder, IsHidePasserByNpc);
		AddHideConfigType(builder, HideConfig_type);
		return EndIHideGroup(builder);
	}

	public static void StartIHideGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddGroupKey(FlatBufferBuilder builder, StringOffset groupKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, groupKeyOffset.Value, 0);
	}

	public static void AddHideConfigType(FlatBufferBuilder builder, THideGroupConfig hideConfigType)
	{
		builder.AddByte(1, (byte)hideConfigType, (byte)0);
	}

	public static void AddHideConfig(FlatBufferBuilder builder, int hideConfigOffset)
	{
		builder.AddOffset(2, hideConfigOffset, 0);
	}

	public static void AddIsHidePasserByNpc(FlatBufferBuilder builder, bool isHidePasserByNpc)
	{
		builder.AddBool(3, isHidePasserByNpc, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IHideGroup> EndIHideGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideGroup>(builder.EndTable());
	}

	public IHideGroupT UnPack()
	{
		IHideGroupT hideGroupT = new IHideGroupT();
		UnPackTo(hideGroupT);
		return hideGroupT;
	}

	public void UnPackTo(IHideGroupT _o)
	{
		_o.GroupKey = GroupKey;
		_o.HideConfig = new THideGroupConfigUnion();
		_o.HideConfig.Type = HideConfigType;
		switch (HideConfigType)
		{
		case THideGroupConfig.IHideSpecifyDataLayers:
			_o.HideConfig.Value = (this.HideConfig<IHideSpecifyDataLayers>().HasValue ? this.HideConfig<IHideSpecifyDataLayers>().Value.UnPack() : null);
			break;
		case THideGroupConfig.IHideSpecifyEntityGroup:
			_o.HideConfig.Value = (this.HideConfig<IHideSpecifyEntityGroup>().HasValue ? this.HideConfig<IHideSpecifyEntityGroup>().Value.UnPack() : null);
			break;
		case THideGroupConfig.IHideSpecifyLevelPlayGroup:
			_o.HideConfig.Value = (this.HideConfig<IHideSpecifyLevelPlayGroup>().HasValue ? this.HideConfig<IHideSpecifyLevelPlayGroup>().Value.UnPack() : null);
			break;
		case THideGroupConfig.IHideWorldEntityAndLevelPlayGroup:
			_o.HideConfig.Value = (this.HideConfig<IHideWorldEntityAndLevelPlayGroup>().HasValue ? this.HideConfig<IHideWorldEntityAndLevelPlayGroup>().Value.UnPack() : null);
			break;
		case THideGroupConfig.IHideWorldMonsterAndMonsterTreasureGroup:
			_o.HideConfig.Value = (this.HideConfig<IHideWorldMonsterAndMonsterTreasureGroup>().HasValue ? this.HideConfig<IHideWorldMonsterAndMonsterTreasureGroup>().Value.UnPack() : null);
			break;
		}
		_o.IsHidePasserByNpc = IsHidePasserByNpc;
		_o.NullMask = NullMask;
	}

	public static Offset<IHideGroup> Pack(FlatBufferBuilder builder, IHideGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset groupKeyOffset = ((_o.GroupKey == null) ? default(StringOffset) : builder.CreateString(_o.GroupKey));
		THideGroupConfig hideConfig_type = ((_o.HideConfig != null) ? _o.HideConfig.Type : THideGroupConfig.NONE);
		int hideConfigOffset = ((_o.HideConfig != null) ? THideGroupConfigUnion.Pack(builder, _o.HideConfig) : 0);
		return CreateIHideGroup(builder, groupKeyOffset, hideConfig_type, hideConfigOffset, _o.IsHidePasserByNpc, _o.NullMask);
	}
}
