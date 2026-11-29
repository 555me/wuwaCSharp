using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IWoodenBoxProliferateParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EParamsPreset Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EParamsPreset.Decal;
			}
			return (EParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TWoodenBoxProliferateSpawnConfig SpawnConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TWoodenBoxProliferateSpawnConfig.NONE;
			}
			return (TWoodenBoxProliferateSpawnConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EWoodenBoxProliferateVisualType ProliferateVisualType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EWoodenBoxProliferateVisualType.SlenderJadeBamboo;
			}
			return (EWoodenBoxProliferateVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ProliferateReadyState
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ProliferatedState
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float ProliferateDuration
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IWoodenBoxProliferateParams GetRootAsIWoodenBoxProliferateParams(ByteBuffer _bb)
	{
		return GetRootAsIWoodenBoxProliferateParams(_bb, default);
	}

	public static IWoodenBoxProliferateParams GetRootAsIWoodenBoxProliferateParams(ByteBuffer _bb, IWoodenBoxProliferateParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWoodenBoxProliferateParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SpawnConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IWoodenBoxProliferatePositionList SpawnConfigAsIWoodenBoxProliferatePositionList()
	{
		return this.SpawnConfig<IWoodenBoxProliferatePositionList>().Value;
	}

	public IWoodenBoxProliferateRandomInRange SpawnConfigAsIWoodenBoxProliferateRandomInRange()
	{
		return this.SpawnConfig<IWoodenBoxProliferateRandomInRange>().Value;
	}

	public Span<byte> GetProliferateReadyStateBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetProliferateReadyStateArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetProliferatedStateBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetProliferatedStateArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IWoodenBoxProliferateParams> CreateIWoodenBoxProliferateParams(FlatBufferBuilder builder, EParamsPreset Type = EParamsPreset.Decal, TWoodenBoxProliferateSpawnConfig SpawnConfig_type = TWoodenBoxProliferateSpawnConfig.NONE, int SpawnConfigOffset = 0, EWoodenBoxProliferateVisualType ProliferateVisualType = EWoodenBoxProliferateVisualType.SlenderJadeBamboo, StringOffset ProliferateReadyStateOffset = default(StringOffset), StringOffset ProliferatedStateOffset = default(StringOffset), float ProliferateDuration = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddProliferateDuration(builder, ProliferateDuration);
		AddProliferatedState(builder, ProliferatedStateOffset);
		AddProliferateReadyState(builder, ProliferateReadyStateOffset);
		AddSpawnConfig(builder, SpawnConfigOffset);
		AddNullMask(builder, NullMask);
		AddProliferateVisualType(builder, ProliferateVisualType);
		AddSpawnConfigType(builder, SpawnConfig_type);
		AddType(builder, Type);
		return EndIWoodenBoxProliferateParams(builder);
	}

	public static void StartIWoodenBoxProliferateParams(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, EParamsPreset type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpawnConfigType(FlatBufferBuilder builder, TWoodenBoxProliferateSpawnConfig spawnConfigType)
	{
		builder.AddByte(1, (byte)spawnConfigType, (byte)0);
	}

	public static void AddSpawnConfig(FlatBufferBuilder builder, int spawnConfigOffset)
	{
		builder.AddOffset(2, spawnConfigOffset, 0);
	}

	public static void AddProliferateVisualType(FlatBufferBuilder builder, EWoodenBoxProliferateVisualType proliferateVisualType)
	{
		builder.AddByte(3, (byte)proliferateVisualType, (byte)0);
	}

	public static void AddProliferateReadyState(FlatBufferBuilder builder, StringOffset proliferateReadyStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, proliferateReadyStateOffset.Value, 0);
	}

	public static void AddProliferatedState(FlatBufferBuilder builder, StringOffset proliferatedStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, proliferatedStateOffset.Value, 0);
	}

	public static void AddProliferateDuration(FlatBufferBuilder builder, float proliferateDuration)
	{
		builder.AddFloat(6, proliferateDuration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IWoodenBoxProliferateParams> EndIWoodenBoxProliferateParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWoodenBoxProliferateParams>(builder.EndTable());
	}

	public IWoodenBoxProliferateParamsT UnPack()
	{
		IWoodenBoxProliferateParamsT woodenBoxProliferateParamsT = new IWoodenBoxProliferateParamsT();
		UnPackTo(woodenBoxProliferateParamsT);
		return woodenBoxProliferateParamsT;
	}

	public void UnPackTo(IWoodenBoxProliferateParamsT _o)
	{
		_o.Type = Type;
		_o.SpawnConfig = new TWoodenBoxProliferateSpawnConfigUnion();
		_o.SpawnConfig.Type = SpawnConfigType;
		switch (SpawnConfigType)
		{
		case TWoodenBoxProliferateSpawnConfig.IWoodenBoxProliferatePositionList:
			_o.SpawnConfig.Value = (this.SpawnConfig<IWoodenBoxProliferatePositionList>().HasValue ? this.SpawnConfig<IWoodenBoxProliferatePositionList>().Value.UnPack() : null);
			break;
		case TWoodenBoxProliferateSpawnConfig.IWoodenBoxProliferateRandomInRange:
			_o.SpawnConfig.Value = (this.SpawnConfig<IWoodenBoxProliferateRandomInRange>().HasValue ? this.SpawnConfig<IWoodenBoxProliferateRandomInRange>().Value.UnPack() : null);
			break;
		}
		_o.ProliferateVisualType = ProliferateVisualType;
		_o.ProliferateReadyState = ProliferateReadyState;
		_o.ProliferatedState = ProliferatedState;
		_o.ProliferateDuration = ProliferateDuration;
		_o.NullMask = NullMask;
	}

	public static Offset<IWoodenBoxProliferateParams> Pack(FlatBufferBuilder builder, IWoodenBoxProliferateParamsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TWoodenBoxProliferateSpawnConfig spawnConfig_type = ((_o.SpawnConfig != null) ? _o.SpawnConfig.Type : TWoodenBoxProliferateSpawnConfig.NONE);
		int spawnConfigOffset = ((_o.SpawnConfig != null) ? TWoodenBoxProliferateSpawnConfigUnion.Pack(builder, _o.SpawnConfig) : 0);
		StringOffset proliferateReadyStateOffset = ((_o.ProliferateReadyState == null) ? default(StringOffset) : builder.CreateString(_o.ProliferateReadyState));
		StringOffset proliferatedStateOffset = ((_o.ProliferatedState == null) ? default(StringOffset) : builder.CreateString(_o.ProliferatedState));
		return CreateIWoodenBoxProliferateParams(builder, _o.Type, spawnConfig_type, spawnConfigOffset, _o.ProliferateVisualType, proliferateReadyStateOffset, proliferatedStateOffset, _o.ProliferateDuration, _o.NullMask);
	}
}
