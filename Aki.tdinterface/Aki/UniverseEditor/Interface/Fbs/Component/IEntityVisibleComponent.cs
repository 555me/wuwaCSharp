using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityVisibleComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DelayChange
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

	public bool UseFadeEffect
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool UseCutEffect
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

	public bool UseHolographicEffect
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

	public int VisibleConditionsLength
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

	public int CustomVisibleRange
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ERuntimePlatformOptions TargetPlatform
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return ERuntimePlatformOptions.None;
			}
			return (ERuntimePlatformOptions)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IEntityVisibleComponent GetRootAsIEntityVisibleComponent(ByteBuffer _bb)
	{
		return GetRootAsIEntityVisibleComponent(_bb, default);
	}

	public static IEntityVisibleComponent GetRootAsIEntityVisibleComponent(ByteBuffer _bb, IEntityVisibleComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityVisibleComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVisibleConditionGroup? VisibleConditions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IVisibleConditionGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityVisibleComponent> CreateIEntityVisibleComponent(FlatBufferBuilder builder, bool Disabled = false, bool DelayChange = false, bool UseFadeEffect = false, bool UseCutEffect = false, bool UseHolographicEffect = false, VectorOffset VisibleConditionsOffset = default(VectorOffset), int CustomVisibleRange = 0, ERuntimePlatformOptions TargetPlatform = ERuntimePlatformOptions.None, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddCustomVisibleRange(builder, CustomVisibleRange);
		AddVisibleConditions(builder, VisibleConditionsOffset);
		AddNullMask(builder, NullMask);
		AddTargetPlatform(builder, TargetPlatform);
		AddUseHolographicEffect(builder, UseHolographicEffect);
		AddUseCutEffect(builder, UseCutEffect);
		AddUseFadeEffect(builder, UseFadeEffect);
		AddDelayChange(builder, DelayChange);
		AddDisabled(builder, Disabled);
		return EndIEntityVisibleComponent(builder);
	}

	public static void StartIEntityVisibleComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddDelayChange(FlatBufferBuilder builder, bool delayChange)
	{
		builder.AddBool(1, delayChange, false);
	}

	public static void AddUseFadeEffect(FlatBufferBuilder builder, bool useFadeEffect)
	{
		builder.AddBool(2, useFadeEffect, false);
	}

	public static void AddUseCutEffect(FlatBufferBuilder builder, bool useCutEffect)
	{
		builder.AddBool(3, useCutEffect, false);
	}

	public static void AddUseHolographicEffect(FlatBufferBuilder builder, bool useHolographicEffect)
	{
		builder.AddBool(4, useHolographicEffect, false);
	}

	public static void AddVisibleConditions(FlatBufferBuilder builder, VectorOffset visibleConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, visibleConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateVisibleConditionsVector(FlatBufferBuilder builder, Offset<IVisibleConditionGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVisibleConditionsVectorBlock(FlatBufferBuilder builder, Offset<IVisibleConditionGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVisibleConditionGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVisibleConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVisibleConditionGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVisibleConditionGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVisibleConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVisibleConditionGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVisibleConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCustomVisibleRange(FlatBufferBuilder builder, int customVisibleRange)
	{
		builder.AddInt(6, customVisibleRange, 0);
	}

	public static void AddTargetPlatform(FlatBufferBuilder builder, ERuntimePlatformOptions targetPlatform)
	{
		builder.AddByte(7, (byte)targetPlatform, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IEntityVisibleComponent> EndIEntityVisibleComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityVisibleComponent>(builder.EndTable());
	}

	public IEntityVisibleComponentT UnPack()
	{
		IEntityVisibleComponentT entityVisibleComponentT = new IEntityVisibleComponentT();
		UnPackTo(entityVisibleComponentT);
		return entityVisibleComponentT;
	}

	public void UnPackTo(IEntityVisibleComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.DelayChange = DelayChange;
		_o.UseFadeEffect = UseFadeEffect;
		_o.UseCutEffect = UseCutEffect;
		_o.UseHolographicEffect = UseHolographicEffect;
		_o.VisibleConditions = new List<IVisibleConditionGroupT>();
		for (int i = 0; i < VisibleConditionsLength; i++)
		{
			_o.VisibleConditions.Add(VisibleConditions(i).HasValue ? VisibleConditions(i).Value.UnPack() : null);
		}
		_o.CustomVisibleRange = CustomVisibleRange;
		_o.TargetPlatform = TargetPlatform;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityVisibleComponent> Pack(FlatBufferBuilder builder, IEntityVisibleComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset visibleConditionsOffset = default;
		if (_o.VisibleConditions != null)
		{
			Offset<IVisibleConditionGroup>[] array = new Offset<IVisibleConditionGroup>[_o.VisibleConditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVisibleConditionGroup.Pack(builder, _o.VisibleConditions[i]);
			}
			visibleConditionsOffset = CreateVisibleConditionsVector(builder, array);
		}
		return CreateIEntityVisibleComponent(builder, _o.Disabled, _o.DelayChange, _o.UseFadeEffect, _o.UseCutEffect, _o.UseHolographicEffect, visibleConditionsOffset, _o.CustomVisibleRange, _o.TargetPlatform, _o.NullMask);
	}
}
