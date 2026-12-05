using System;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcRideInAutoGongduolaPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleType.Gongduola;
			}
			return (EVehicleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Montage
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

	public static INpcRideInAutoGongduolaPerform GetRootAsINpcRideInAutoGongduolaPerform(ByteBuffer _bb)
	{
		return GetRootAsINpcRideInAutoGongduolaPerform(_bb, default);
	}

	public static INpcRideInAutoGongduolaPerform GetRootAsINpcRideInAutoGongduolaPerform(ByteBuffer _bb, INpcRideInAutoGongduolaPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcRideInAutoGongduolaPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMontageBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMontageArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<INpcRideInAutoGongduolaPerform> CreateINpcRideInAutoGongduolaPerform(FlatBufferBuilder builder, EVehicleType Type = EVehicleType.Gongduola, StringOffset MontageOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMontage(builder, MontageOffset);
		AddType(builder, Type);
		return EndINpcRideInAutoGongduolaPerform(builder);
	}

	public static void StartINpcRideInAutoGongduolaPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMontage(FlatBufferBuilder builder, StringOffset montageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, montageOffset.Value, 0);
	}

	public static Offset<INpcRideInAutoGongduolaPerform> EndINpcRideInAutoGongduolaPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcRideInAutoGongduolaPerform>(builder.EndTable());
	}

	public INpcRideInAutoGongduolaPerformT UnPack()
	{
		INpcRideInAutoGongduolaPerformT npcRideInAutoGongduolaPerformT = new INpcRideInAutoGongduolaPerformT();
		UnPackTo(npcRideInAutoGongduolaPerformT);
		return npcRideInAutoGongduolaPerformT;
	}

	public void UnPackTo(INpcRideInAutoGongduolaPerformT _o)
	{
		_o.Type = Type;
		_o.Montage = Montage;
	}

	public static Offset<INpcRideInAutoGongduolaPerform> Pack(FlatBufferBuilder builder, INpcRideInAutoGongduolaPerformT _o)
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
		StringOffset montageOffset = ((_o.Montage == null) ? default(StringOffset) : builder.CreateString(_o.Montage));
		return CreateINpcRideInAutoGongduolaPerform(builder, _o.Type, montageOffset);
	}
}
