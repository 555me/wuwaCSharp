using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IMonsterTagDeathEffectData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Tag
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

	public IEffectConfigMonsterDeath? EffectConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEffectConfigMonsterDeath).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterTagDeathEffectData GetRootAsIMonsterTagDeathEffectData(ByteBuffer _bb)
	{
		return GetRootAsIMonsterTagDeathEffectData(_bb, default);
	}

	public static IMonsterTagDeathEffectData GetRootAsIMonsterTagDeathEffectData(ByteBuffer _bb, IMonsterTagDeathEffectData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterTagDeathEffectData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTagBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTagArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IMonsterTagDeathEffectData> CreateIMonsterTagDeathEffectData(FlatBufferBuilder builder, StringOffset TagOffset = default(StringOffset), Offset<IEffectConfigMonsterDeath> EffectConfigOffset = default(Offset<IEffectConfigMonsterDeath>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEffectConfig(builder, EffectConfigOffset);
		AddTag(builder, TagOffset);
		return EndIMonsterTagDeathEffectData(builder);
	}

	public static void StartIMonsterTagDeathEffectData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTag(FlatBufferBuilder builder, StringOffset tagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tagOffset.Value, 0);
	}

	public static void AddEffectConfig(FlatBufferBuilder builder, Offset<IEffectConfigMonsterDeath> effectConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectConfigOffset.Value, 0);
	}

	public static Offset<IMonsterTagDeathEffectData> EndIMonsterTagDeathEffectData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterTagDeathEffectData>(builder.EndTable());
	}

	public IMonsterTagDeathEffectDataT UnPack()
	{
		IMonsterTagDeathEffectDataT monsterTagDeathEffectDataT = new IMonsterTagDeathEffectDataT();
		UnPackTo(monsterTagDeathEffectDataT);
		return monsterTagDeathEffectDataT;
	}

	public void UnPackTo(IMonsterTagDeathEffectDataT _o)
	{
		_o.Tag = Tag;
		_o.EffectConfig = (EffectConfig.HasValue ? EffectConfig.Value.UnPack() : null);
	}

	public static Offset<IMonsterTagDeathEffectData> Pack(FlatBufferBuilder builder, IMonsterTagDeathEffectDataT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tagOffset = ((_o.Tag == null) ? default(StringOffset) : builder.CreateString(_o.Tag));
		Offset<IEffectConfigMonsterDeath> effectConfigOffset = ((_o.EffectConfig == null) ? default(Offset<IEffectConfigMonsterDeath>) : IEffectConfigMonsterDeath.Pack(builder, _o.EffectConfig));
		return CreateIMonsterTagDeathEffectData(builder, tagOffset, effectConfigOffset);
	}
}
