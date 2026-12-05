using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDeadEyeEffectConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string FilterEffect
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

	public string TargetIdleMaterialDa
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

	public string TargetLockedMaterialDa
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDeadEyeEffectConfig GetRootAsIDeadEyeEffectConfig(ByteBuffer _bb)
	{
		return GetRootAsIDeadEyeEffectConfig(_bb, default);
	}

	public static IDeadEyeEffectConfig GetRootAsIDeadEyeEffectConfig(ByteBuffer _bb, IDeadEyeEffectConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDeadEyeEffectConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFilterEffectBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetFilterEffectArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetTargetIdleMaterialDaBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTargetIdleMaterialDaArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetTargetLockedMaterialDaBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTargetLockedMaterialDaArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IDeadEyeEffectConfig> CreateIDeadEyeEffectConfig(FlatBufferBuilder builder, StringOffset FilterEffectOffset = default(StringOffset), StringOffset TargetIdleMaterialDaOffset = default(StringOffset), StringOffset TargetLockedMaterialDaOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTargetLockedMaterialDa(builder, TargetLockedMaterialDaOffset);
		AddTargetIdleMaterialDa(builder, TargetIdleMaterialDaOffset);
		AddFilterEffect(builder, FilterEffectOffset);
		return EndIDeadEyeEffectConfig(builder);
	}

	public static void StartIDeadEyeEffectConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddFilterEffect(FlatBufferBuilder builder, StringOffset filterEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, filterEffectOffset.Value, 0);
	}

	public static void AddTargetIdleMaterialDa(FlatBufferBuilder builder, StringOffset targetIdleMaterialDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetIdleMaterialDaOffset.Value, 0);
	}

	public static void AddTargetLockedMaterialDa(FlatBufferBuilder builder, StringOffset targetLockedMaterialDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, targetLockedMaterialDaOffset.Value, 0);
	}

	public static Offset<IDeadEyeEffectConfig> EndIDeadEyeEffectConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDeadEyeEffectConfig>(builder.EndTable());
	}

	public IDeadEyeEffectConfigT UnPack()
	{
		IDeadEyeEffectConfigT deadEyeEffectConfigT = new IDeadEyeEffectConfigT();
		UnPackTo(deadEyeEffectConfigT);
		return deadEyeEffectConfigT;
	}

	public void UnPackTo(IDeadEyeEffectConfigT _o)
	{
		_o.FilterEffect = FilterEffect;
		_o.TargetIdleMaterialDa = TargetIdleMaterialDa;
		_o.TargetLockedMaterialDa = TargetLockedMaterialDa;
	}

	public static Offset<IDeadEyeEffectConfig> Pack(FlatBufferBuilder builder, IDeadEyeEffectConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset filterEffectOffset = ((_o.FilterEffect == null) ? default(StringOffset) : builder.CreateString(_o.FilterEffect));
		StringOffset targetIdleMaterialDaOffset = ((_o.TargetIdleMaterialDa == null) ? default(StringOffset) : builder.CreateString(_o.TargetIdleMaterialDa));
		StringOffset targetLockedMaterialDaOffset = ((_o.TargetLockedMaterialDa == null) ? default(StringOffset) : builder.CreateString(_o.TargetLockedMaterialDa));
		return CreateIDeadEyeEffectConfig(builder, filterEffectOffset, targetIdleMaterialDaOffset, targetLockedMaterialDaOffset);
	}
}
