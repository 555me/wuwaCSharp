using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBeamCastComponent : IFlatbufferObject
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

	public string EffectPath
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

	public bool DelayDestroyEffect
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

	public string StartEffectPath
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HitEffectPath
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

	public ICylinderTriggerShape? Range
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ICylinderTriggerShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBeamReflectionConfig? Reflection
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IBeamReflectionConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TargetState
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IgnoreMonsterCollision
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IBeamLayoutConfigWall? BeamLayout
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IBeamLayoutConfigWall).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TriggerActionsLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool DisableDynamicRange
	{
		get
		{
			int num = __p.__offset(26);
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
			int num = __p.__offset(28);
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

	public static IBeamCastComponent GetRootAsIBeamCastComponent(ByteBuffer _bb)
	{
		return GetRootAsIBeamCastComponent(_bb, default);
	}

	public static IBeamCastComponent GetRootAsIBeamCastComponent(ByteBuffer _bb, IBeamCastComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBeamCastComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEffectPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetStartEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetStartEffectPathArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetHitEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetHitEffectPathArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetTargetStateBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetTargetStateArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public IActionInfo? TriggerActions(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBeamCastComponent> CreateIBeamCastComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset EffectPathOffset = default(StringOffset), bool DelayDestroyEffect = false, StringOffset StartEffectPathOffset = default(StringOffset), StringOffset HitEffectPathOffset = default(StringOffset), Offset<ICylinderTriggerShape> RangeOffset = default(Offset<ICylinderTriggerShape>), Offset<IBeamReflectionConfig> ReflectionOffset = default(Offset<IBeamReflectionConfig>), StringOffset TargetStateOffset = default(StringOffset), bool IgnoreMonsterCollision = false, Offset<IBeamLayoutConfigWall> BeamLayoutOffset = default(Offset<IBeamLayoutConfigWall>), VectorOffset TriggerActionsOffset = default(VectorOffset), bool DisableDynamicRange = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddTriggerActions(builder, TriggerActionsOffset);
		AddBeamLayout(builder, BeamLayoutOffset);
		AddTargetState(builder, TargetStateOffset);
		AddReflection(builder, ReflectionOffset);
		AddRange(builder, RangeOffset);
		AddHitEffectPath(builder, HitEffectPathOffset);
		AddStartEffectPath(builder, StartEffectPathOffset);
		AddEffectPath(builder, EffectPathOffset);
		AddNullMask(builder, NullMask);
		AddDisableDynamicRange(builder, DisableDynamicRange);
		AddIgnoreMonsterCollision(builder, IgnoreMonsterCollision);
		AddDelayDestroyEffect(builder, DelayDestroyEffect);
		AddDisabled(builder, Disabled);
		return EndIBeamCastComponent(builder);
	}

	public static void StartIBeamCastComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddEffectPath(FlatBufferBuilder builder, StringOffset effectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectPathOffset.Value, 0);
	}

	public static void AddDelayDestroyEffect(FlatBufferBuilder builder, bool delayDestroyEffect)
	{
		builder.AddBool(2, delayDestroyEffect, false);
	}

	public static void AddStartEffectPath(FlatBufferBuilder builder, StringOffset startEffectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, startEffectPathOffset.Value, 0);
	}

	public static void AddHitEffectPath(FlatBufferBuilder builder, StringOffset hitEffectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, hitEffectPathOffset.Value, 0);
	}

	public static void AddRange(FlatBufferBuilder builder, Offset<ICylinderTriggerShape> rangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, rangeOffset.Value, 0);
	}

	public static void AddReflection(FlatBufferBuilder builder, Offset<IBeamReflectionConfig> reflectionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, reflectionOffset.Value, 0);
	}

	public static void AddTargetState(FlatBufferBuilder builder, StringOffset targetStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, targetStateOffset.Value, 0);
	}

	public static void AddIgnoreMonsterCollision(FlatBufferBuilder builder, bool ignoreMonsterCollision)
	{
		builder.AddBool(8, ignoreMonsterCollision, false);
	}

	public static void AddBeamLayout(FlatBufferBuilder builder, Offset<IBeamLayoutConfigWall> beamLayoutOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, beamLayoutOffset.Value, 0);
	}

	public static void AddTriggerActions(FlatBufferBuilder builder, VectorOffset triggerActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, triggerActionsOffset.Value, 0);
	}

	public static VectorOffset CreateTriggerActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTriggerActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDisableDynamicRange(FlatBufferBuilder builder, bool disableDynamicRange)
	{
		builder.AddBool(11, disableDynamicRange, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<IBeamCastComponent> EndIBeamCastComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBeamCastComponent>(builder.EndTable());
	}

	public IBeamCastComponentT UnPack()
	{
		IBeamCastComponentT beamCastComponentT = new IBeamCastComponentT();
		UnPackTo(beamCastComponentT);
		return beamCastComponentT;
	}

	public void UnPackTo(IBeamCastComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.EffectPath = EffectPath;
		_o.DelayDestroyEffect = DelayDestroyEffect;
		_o.StartEffectPath = StartEffectPath;
		_o.HitEffectPath = HitEffectPath;
		_o.Range = (Range.HasValue ? Range.Value.UnPack() : null);
		_o.Reflection = (Reflection.HasValue ? Reflection.Value.UnPack() : null);
		_o.TargetState = TargetState;
		_o.IgnoreMonsterCollision = IgnoreMonsterCollision;
		_o.BeamLayout = (BeamLayout.HasValue ? BeamLayout.Value.UnPack() : null);
		_o.TriggerActions = new List<IActionInfoT>();
		for (int i = 0; i < TriggerActionsLength; i++)
		{
			_o.TriggerActions.Add(TriggerActions(i).HasValue ? TriggerActions(i).Value.UnPack() : null);
		}
		_o.DisableDynamicRange = DisableDynamicRange;
		_o.NullMask = NullMask;
	}

	public static Offset<IBeamCastComponent> Pack(FlatBufferBuilder builder, IBeamCastComponentT _o)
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
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectPathOffset = ((_o.EffectPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectPath));
		StringOffset startEffectPathOffset = ((_o.StartEffectPath == null) ? default(StringOffset) : builder.CreateString(_o.StartEffectPath));
		StringOffset hitEffectPathOffset = ((_o.HitEffectPath == null) ? default(StringOffset) : builder.CreateString(_o.HitEffectPath));
		Offset<ICylinderTriggerShape> rangeOffset = ((_o.Range == null) ? default(Offset<ICylinderTriggerShape>) : ICylinderTriggerShape.Pack(builder, _o.Range));
		Offset<IBeamReflectionConfig> reflectionOffset = ((_o.Reflection == null) ? default(Offset<IBeamReflectionConfig>) : IBeamReflectionConfig.Pack(builder, _o.Reflection));
		StringOffset targetStateOffset = ((_o.TargetState == null) ? default(StringOffset) : builder.CreateString(_o.TargetState));
		Offset<IBeamLayoutConfigWall> beamLayoutOffset = ((_o.BeamLayout == null) ? default(Offset<IBeamLayoutConfigWall>) : IBeamLayoutConfigWall.Pack(builder, _o.BeamLayout));
		VectorOffset triggerActionsOffset = default;
		if (_o.TriggerActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.TriggerActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.TriggerActions[i]);
			}
			triggerActionsOffset = CreateTriggerActionsVector(builder, array);
		}
		return CreateIBeamCastComponent(builder, _o.Disabled, effectPathOffset, _o.DelayDestroyEffect, startEffectPathOffset, hitEffectPathOffset, rangeOffset, reflectionOffset, targetStateOffset, _o.IgnoreMonsterCollision, beamLayoutOffset, triggerActionsOffset, _o.DisableDynamicRange, _o.NullMask);
	}
}
