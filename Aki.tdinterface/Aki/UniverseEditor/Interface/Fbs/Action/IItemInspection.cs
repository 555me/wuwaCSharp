using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IItemInspection : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string PrefabPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float RotateSpeed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ISequenceUnlockPoints? InteractPointsConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISequenceUnlockPoints).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConeRangeCheck? RangeCheckConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IConeRangeCheck).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IAstrologyTextUiConfig? TextUiConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IAstrologyTextUiConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool CanExit
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float ItemOffsetDistance
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IItemInspectFinishEffect? ItemInteractFinishEffect
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IItemInspectFinishEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IItemInspection GetRootAsIItemInspection(ByteBuffer _bb)
	{
		return GetRootAsIItemInspection(_bb, default);
	}

	public static IItemInspection GetRootAsIItemInspection(ByteBuffer _bb, IItemInspection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemInspection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPrefabPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPrefabPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IItemInspection> CreateIItemInspection(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, StringOffset PrefabPathOffset = default(StringOffset), float RotateSpeed = 0f, Offset<ISequenceUnlockPoints> InteractPointsConfigOffset = default(Offset<ISequenceUnlockPoints>), Offset<IConeRangeCheck> RangeCheckConfigOffset = default(Offset<IConeRangeCheck>), Offset<IAstrologyTextUiConfig> TextUiConfigOffset = default(Offset<IAstrologyTextUiConfig>), bool CanExit = false, float ItemOffsetDistance = 0f, Offset<IItemInspectFinishEffect> ItemInteractFinishEffectOffset = default(Offset<IItemInspectFinishEffect>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddItemInteractFinishEffect(builder, ItemInteractFinishEffectOffset);
		AddItemOffsetDistance(builder, ItemOffsetDistance);
		AddTextUiConfig(builder, TextUiConfigOffset);
		AddRangeCheckConfig(builder, RangeCheckConfigOffset);
		AddInteractPointsConfig(builder, InteractPointsConfigOffset);
		AddRotateSpeed(builder, RotateSpeed);
		AddPrefabPath(builder, PrefabPathOffset);
		AddNullMask(builder, NullMask);
		AddCanExit(builder, CanExit);
		AddType(builder, Type);
		return EndIItemInspection(builder);
	}

	public static void StartIItemInspection(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPrefabPath(FlatBufferBuilder builder, StringOffset prefabPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, prefabPathOffset.Value, 0);
	}

	public static void AddRotateSpeed(FlatBufferBuilder builder, float rotateSpeed)
	{
		builder.AddFloat(2, rotateSpeed, 0.0);
	}

	public static void AddInteractPointsConfig(FlatBufferBuilder builder, Offset<ISequenceUnlockPoints> interactPointsConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, interactPointsConfigOffset.Value, 0);
	}

	public static void AddRangeCheckConfig(FlatBufferBuilder builder, Offset<IConeRangeCheck> rangeCheckConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, rangeCheckConfigOffset.Value, 0);
	}

	public static void AddTextUiConfig(FlatBufferBuilder builder, Offset<IAstrologyTextUiConfig> textUiConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, textUiConfigOffset.Value, 0);
	}

	public static void AddCanExit(FlatBufferBuilder builder, bool canExit)
	{
		builder.AddBool(6, canExit, false);
	}

	public static void AddItemOffsetDistance(FlatBufferBuilder builder, float itemOffsetDistance)
	{
		builder.AddFloat(7, itemOffsetDistance, 0.0);
	}

	public static void AddItemInteractFinishEffect(FlatBufferBuilder builder, Offset<IItemInspectFinishEffect> itemInteractFinishEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, itemInteractFinishEffectOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IItemInspection> EndIItemInspection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemInspection>(builder.EndTable());
	}

	public IItemInspectionT UnPack()
	{
		IItemInspectionT itemInspectionT = new IItemInspectionT();
		UnPackTo(itemInspectionT);
		return itemInspectionT;
	}

	public void UnPackTo(IItemInspectionT _o)
	{
		_o.Type = Type;
		_o.PrefabPath = PrefabPath;
		_o.RotateSpeed = RotateSpeed;
		_o.InteractPointsConfig = (InteractPointsConfig.HasValue ? InteractPointsConfig.Value.UnPack() : null);
		_o.RangeCheckConfig = (RangeCheckConfig.HasValue ? RangeCheckConfig.Value.UnPack() : null);
		_o.TextUiConfig = (TextUiConfig.HasValue ? TextUiConfig.Value.UnPack() : null);
		_o.CanExit = CanExit;
		_o.ItemOffsetDistance = ItemOffsetDistance;
		_o.ItemInteractFinishEffect = (ItemInteractFinishEffect.HasValue ? ItemInteractFinishEffect.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IItemInspection> Pack(FlatBufferBuilder builder, IItemInspectionT _o)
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
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset prefabPathOffset = ((_o.PrefabPath == null) ? default(StringOffset) : builder.CreateString(_o.PrefabPath));
		Offset<ISequenceUnlockPoints> interactPointsConfigOffset = ((_o.InteractPointsConfig == null) ? default(Offset<ISequenceUnlockPoints>) : ISequenceUnlockPoints.Pack(builder, _o.InteractPointsConfig));
		Offset<IConeRangeCheck> rangeCheckConfigOffset = ((_o.RangeCheckConfig == null) ? default(Offset<IConeRangeCheck>) : IConeRangeCheck.Pack(builder, _o.RangeCheckConfig));
		Offset<IAstrologyTextUiConfig> textUiConfigOffset = ((_o.TextUiConfig == null) ? default(Offset<IAstrologyTextUiConfig>) : IAstrologyTextUiConfig.Pack(builder, _o.TextUiConfig));
		Offset<IItemInspectFinishEffect> itemInteractFinishEffectOffset = ((_o.ItemInteractFinishEffect == null) ? default(Offset<IItemInspectFinishEffect>) : IItemInspectFinishEffect.Pack(builder, _o.ItemInteractFinishEffect));
		return CreateIItemInspection(builder, _o.Type, prefabPathOffset, _o.RotateSpeed, interactPointsConfigOffset, rangeCheckConfigOffset, textUiConfigOffset, _o.CanExit, _o.ItemOffsetDistance, itemInteractFinishEffectOffset, _o.NullMask);
	}
}
