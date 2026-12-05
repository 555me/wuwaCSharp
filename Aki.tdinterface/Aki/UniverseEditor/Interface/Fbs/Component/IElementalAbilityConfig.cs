using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IElementalAbilityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalType ElementalType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalType.Fire;
			}
			return (EElementalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsInitialActive
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TTriggerShape RangeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTriggerShape.NONE;
			}
			return (TTriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsEnableEnvEffect
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int StateEnableConfigsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IElementalAbilityConfig GetRootAsIElementalAbilityConfig(ByteBuffer _bb)
	{
		return GetRootAsIElementalAbilityConfig(_bb, default);
	}

	public static IElementalAbilityConfig GetRootAsIElementalAbilityConfig(ByteBuffer _bb, IElementalAbilityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalAbilityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Range<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorCollisionTriggerShape RangeAsIActorCollisionTriggerShape()
	{
		return this.Range<IActorCollisionTriggerShape>().Value;
	}

	public IActorRefVolume RangeAsIActorRefVolume()
	{
		return this.Range<IActorRefVolume>().Value;
	}

	public IBoxTriggerShape RangeAsIBoxTriggerShape()
	{
		return this.Range<IBoxTriggerShape>().Value;
	}

	public ICombinationTriggerShape RangeAsICombinationTriggerShape()
	{
		return this.Range<ICombinationTriggerShape>().Value;
	}

	public IConeTriggerShape RangeAsIConeTriggerShape()
	{
		return this.Range<IConeTriggerShape>().Value;
	}

	public ICylinderTriggerShape RangeAsICylinderTriggerShape()
	{
		return this.Range<ICylinderTriggerShape>().Value;
	}

	public IHollowCylinderTriggerShape RangeAsIHollowCylinderTriggerShape()
	{
		return this.Range<IHollowCylinderTriggerShape>().Value;
	}

	public IHollowSphereTriggerShape RangeAsIHollowSphereTriggerShape()
	{
		return this.Range<IHollowSphereTriggerShape>().Value;
	}

	public ISphereTriggerShape RangeAsISphereTriggerShape()
	{
		return this.Range<ISphereTriggerShape>().Value;
	}

	public ISpotlightTriggerShape RangeAsISpotlightTriggerShape()
	{
		return this.Range<ISpotlightTriggerShape>().Value;
	}

	public IVolumeTriggerShape RangeAsIVolumeTriggerShape()
	{
		return this.Range<IVolumeTriggerShape>().Value;
	}

	public IStateElementalEnableConfig? StateEnableConfigs(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IStateElementalEnableConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IElementalAbilityConfig> CreateIElementalAbilityConfig(FlatBufferBuilder builder, EElementalType ElementalType = EElementalType.Fire, bool IsInitialActive = false, TTriggerShape Range_type = TTriggerShape.NONE, int RangeOffset = 0, bool IsEnableEnvEffect = false, VectorOffset StateEnableConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddStateEnableConfigs(builder, StateEnableConfigsOffset);
		AddRange(builder, RangeOffset);
		AddNullMask(builder, NullMask);
		AddIsEnableEnvEffect(builder, IsEnableEnvEffect);
		AddRangeType(builder, Range_type);
		AddIsInitialActive(builder, IsInitialActive);
		AddElementalType(builder, ElementalType);
		return EndIElementalAbilityConfig(builder);
	}

	public static void StartIElementalAbilityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddElementalType(FlatBufferBuilder builder, EElementalType elementalType)
	{
		builder.AddByte(0, (byte)elementalType, (byte)0);
	}

	public static void AddIsInitialActive(FlatBufferBuilder builder, bool isInitialActive)
	{
		builder.AddBool(1, isInitialActive, false);
	}

	public static void AddRangeType(FlatBufferBuilder builder, TTriggerShape rangeType)
	{
		builder.AddByte(2, (byte)rangeType, (byte)0);
	}

	public static void AddRange(FlatBufferBuilder builder, int rangeOffset)
	{
		builder.AddOffset(3, rangeOffset, 0);
	}

	public static void AddIsEnableEnvEffect(FlatBufferBuilder builder, bool isEnableEnvEffect)
	{
		builder.AddBool(4, isEnableEnvEffect, false);
	}

	public static void AddStateEnableConfigs(FlatBufferBuilder builder, VectorOffset stateEnableConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, stateEnableConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateStateEnableConfigsVector(FlatBufferBuilder builder, Offset<IStateElementalEnableConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateEnableConfigsVectorBlock(FlatBufferBuilder builder, Offset<IStateElementalEnableConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IStateElementalEnableConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateEnableConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IStateElementalEnableConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IStateElementalEnableConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateEnableConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IStateElementalEnableConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateEnableConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IElementalAbilityConfig> EndIElementalAbilityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalAbilityConfig>(builder.EndTable());
	}

	public IElementalAbilityConfigT UnPack()
	{
		IElementalAbilityConfigT elementalAbilityConfigT = new IElementalAbilityConfigT();
		UnPackTo(elementalAbilityConfigT);
		return elementalAbilityConfigT;
	}

	public void UnPackTo(IElementalAbilityConfigT _o)
	{
		_o.ElementalType = ElementalType;
		_o.IsInitialActive = IsInitialActive;
		_o.Range = new TTriggerShapeUnion();
		_o.Range.Type = RangeType;
		switch (RangeType)
		{
		case TTriggerShape.IActorCollisionTriggerShape:
			_o.Range.Value = (this.Range<IActorCollisionTriggerShape>().HasValue ? this.Range<IActorCollisionTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IActorRefVolume:
			_o.Range.Value = (this.Range<IActorRefVolume>().HasValue ? this.Range<IActorRefVolume>().Value.UnPack() : null);
			break;
		case TTriggerShape.IBoxTriggerShape:
			_o.Range.Value = (this.Range<IBoxTriggerShape>().HasValue ? this.Range<IBoxTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICombinationTriggerShape:
			_o.Range.Value = (this.Range<ICombinationTriggerShape>().HasValue ? this.Range<ICombinationTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IConeTriggerShape:
			_o.Range.Value = (this.Range<IConeTriggerShape>().HasValue ? this.Range<IConeTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICylinderTriggerShape:
			_o.Range.Value = (this.Range<ICylinderTriggerShape>().HasValue ? this.Range<ICylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowCylinderTriggerShape:
			_o.Range.Value = (this.Range<IHollowCylinderTriggerShape>().HasValue ? this.Range<IHollowCylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowSphereTriggerShape:
			_o.Range.Value = (this.Range<IHollowSphereTriggerShape>().HasValue ? this.Range<IHollowSphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISphereTriggerShape:
			_o.Range.Value = (this.Range<ISphereTriggerShape>().HasValue ? this.Range<ISphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISpotlightTriggerShape:
			_o.Range.Value = (this.Range<ISpotlightTriggerShape>().HasValue ? this.Range<ISpotlightTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IVolumeTriggerShape:
			_o.Range.Value = (this.Range<IVolumeTriggerShape>().HasValue ? this.Range<IVolumeTriggerShape>().Value.UnPack() : null);
			break;
		}
		_o.IsEnableEnvEffect = IsEnableEnvEffect;
		_o.StateEnableConfigs = new List<IStateElementalEnableConfigT>();
		for (int i = 0; i < StateEnableConfigsLength; i++)
		{
			_o.StateEnableConfigs.Add(StateEnableConfigs(i).HasValue ? StateEnableConfigs(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IElementalAbilityConfig> Pack(FlatBufferBuilder builder, IElementalAbilityConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTriggerShape range_type = ((_o.Range != null) ? _o.Range.Type : TTriggerShape.NONE);
		int rangeOffset = ((_o.Range != null) ? TTriggerShapeUnion.Pack(builder, _o.Range) : 0);
		VectorOffset stateEnableConfigsOffset = default;
		if (_o.StateEnableConfigs != null)
		{
			Offset<IStateElementalEnableConfig>[] array = new Offset<IStateElementalEnableConfig>[_o.StateEnableConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IStateElementalEnableConfig.Pack(builder, _o.StateEnableConfigs[i]);
			}
			stateEnableConfigsOffset = CreateStateEnableConfigsVector(builder, array);
		}
		return CreateIElementalAbilityConfig(builder, _o.ElementalType, _o.IsInitialActive, range_type, rangeOffset, _o.IsEnableEnvEffect, stateEnableConfigsOffset, _o.NullMask);
	}
}
