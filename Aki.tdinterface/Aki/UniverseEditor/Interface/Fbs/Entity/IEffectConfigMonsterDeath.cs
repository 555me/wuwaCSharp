using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEffectConfigMonsterDeath : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectConfigType.Death;
			}
			return (EEffectConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ParticleEffect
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

	public string MaterialEffect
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

	public EMonsterDeathEffectEndRule EndRule
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EMonsterDeathEffectEndRule.Any;
			}
			return (EMonsterDeathEffectEndRule)__p.bb.Get(num + __p.bb_pos);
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

	public static IEffectConfigMonsterDeath GetRootAsIEffectConfigMonsterDeath(ByteBuffer _bb)
	{
		return GetRootAsIEffectConfigMonsterDeath(_bb, default);
	}

	public static IEffectConfigMonsterDeath GetRootAsIEffectConfigMonsterDeath(ByteBuffer _bb, IEffectConfigMonsterDeath obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectConfigMonsterDeath __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetParticleEffectBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetParticleEffectArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetMaterialEffectBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMaterialEffectArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IEffectConfigMonsterDeath> CreateIEffectConfigMonsterDeath(FlatBufferBuilder builder, EEffectConfigType Type = EEffectConfigType.Death, StringOffset ParticleEffectOffset = default(StringOffset), StringOffset MaterialEffectOffset = default(StringOffset), EMonsterDeathEffectEndRule EndRule = EMonsterDeathEffectEndRule.Any, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMaterialEffect(builder, MaterialEffectOffset);
		AddParticleEffect(builder, ParticleEffectOffset);
		AddNullMask(builder, NullMask);
		AddEndRule(builder, EndRule);
		AddType(builder, Type);
		return EndIEffectConfigMonsterDeath(builder);
	}

	public static void StartIEffectConfigMonsterDeath(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddParticleEffect(FlatBufferBuilder builder, StringOffset particleEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, particleEffectOffset.Value, 0);
	}

	public static void AddMaterialEffect(FlatBufferBuilder builder, StringOffset materialEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, materialEffectOffset.Value, 0);
	}

	public static void AddEndRule(FlatBufferBuilder builder, EMonsterDeathEffectEndRule endRule)
	{
		builder.AddByte(3, (byte)endRule, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IEffectConfigMonsterDeath> EndIEffectConfigMonsterDeath(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEffectConfigMonsterDeath>(builder.EndTable());
	}

	public IEffectConfigMonsterDeathT UnPack()
	{
		IEffectConfigMonsterDeathT effectConfigMonsterDeathT = new IEffectConfigMonsterDeathT();
		UnPackTo(effectConfigMonsterDeathT);
		return effectConfigMonsterDeathT;
	}

	public void UnPackTo(IEffectConfigMonsterDeathT _o)
	{
		_o.Type = Type;
		_o.ParticleEffect = ParticleEffect;
		_o.MaterialEffect = MaterialEffect;
		_o.EndRule = EndRule;
		_o.NullMask = NullMask;
	}

	public static Offset<IEffectConfigMonsterDeath> Pack(FlatBufferBuilder builder, IEffectConfigMonsterDeathT _o)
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
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset particleEffectOffset = ((_o.ParticleEffect == null) ? default(StringOffset) : builder.CreateString(_o.ParticleEffect));
		StringOffset materialEffectOffset = ((_o.MaterialEffect == null) ? default(StringOffset) : builder.CreateString(_o.MaterialEffect));
		return CreateIEffectConfigMonsterDeath(builder, _o.Type, particleEffectOffset, materialEffectOffset, _o.EndRule, _o.NullMask);
	}
}
