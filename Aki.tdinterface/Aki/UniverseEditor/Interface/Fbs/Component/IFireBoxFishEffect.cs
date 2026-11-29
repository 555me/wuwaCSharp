using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFireBoxFishEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGraph3dEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGraph3dEffectType.FireBoxFish;
			}
			return (EGraph3dEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Effect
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFireBoxFishEffect GetRootAsIFireBoxFishEffect(ByteBuffer _bb)
	{
		return GetRootAsIFireBoxFishEffect(_bb, default);
	}

	public static IFireBoxFishEffect GetRootAsIFireBoxFishEffect(ByteBuffer _bb, IFireBoxFishEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFireBoxFishEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEffectArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFireBoxFishEffect> CreateIFireBoxFishEffect(FlatBufferBuilder builder, EGraph3dEffectType Type = EGraph3dEffectType.FireBoxFish, StringOffset EffectOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEffect(builder, EffectOffset);
		AddType(builder, Type);
		return EndIFireBoxFishEffect(builder);
	}

	public static void StartIFireBoxFishEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGraph3dEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffect(FlatBufferBuilder builder, StringOffset effectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectOffset.Value, 0);
	}

	public static Offset<IFireBoxFishEffect> EndIFireBoxFishEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFireBoxFishEffect>(builder.EndTable());
	}

	public IFireBoxFishEffectT UnPack()
	{
		IFireBoxFishEffectT fireBoxFishEffectT = new IFireBoxFishEffectT();
		UnPackTo(fireBoxFishEffectT);
		return fireBoxFishEffectT;
	}

	public void UnPackTo(IFireBoxFishEffectT _o)
	{
		_o.Type = Type;
		_o.Effect = Effect;
	}

	public static Offset<IFireBoxFishEffect> Pack(FlatBufferBuilder builder, IFireBoxFishEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectOffset = ((_o.Effect == null) ? default(StringOffset) : builder.CreateString(_o.Effect));
		return CreateIFireBoxFishEffect(builder, _o.Type, effectOffset);
	}
}
