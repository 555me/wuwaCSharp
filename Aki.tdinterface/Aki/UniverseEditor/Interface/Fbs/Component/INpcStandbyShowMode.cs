using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcStandbyShowMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcStandbyShowMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcStandbyShowMode.Finite;
			}
			return (ENpcStandbyShowMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LookAtConfigsLength
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static INpcStandbyShowMode GetRootAsINpcStandbyShowMode(ByteBuffer _bb)
	{
		return GetRootAsINpcStandbyShowMode(_bb, default);
	}

	public static INpcStandbyShowMode GetRootAsINpcStandbyShowMode(ByteBuffer _bb, INpcStandbyShowMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcStandbyShowMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INpcLookAtConfig? LookAtConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INpcLookAtConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<INpcStandbyShowMode> CreateINpcStandbyShowMode(FlatBufferBuilder builder, ENpcStandbyShowMode Type = ENpcStandbyShowMode.Finite, VectorOffset LookAtConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLookAtConfigs(builder, LookAtConfigsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndINpcStandbyShowMode(builder);
	}

	public static void StartINpcStandbyShowMode(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcStandbyShowMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLookAtConfigs(FlatBufferBuilder builder, VectorOffset lookAtConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, lookAtConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateLookAtConfigsVector(FlatBufferBuilder builder, Offset<INpcLookAtConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLookAtConfigsVectorBlock(FlatBufferBuilder builder, Offset<INpcLookAtConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INpcLookAtConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLookAtConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INpcLookAtConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INpcLookAtConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLookAtConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INpcLookAtConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLookAtConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<INpcStandbyShowMode> EndINpcStandbyShowMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcStandbyShowMode>(builder.EndTable());
	}

	public INpcStandbyShowModeT UnPack()
	{
		INpcStandbyShowModeT npcStandbyShowModeT = new INpcStandbyShowModeT();
		UnPackTo(npcStandbyShowModeT);
		return npcStandbyShowModeT;
	}

	public void UnPackTo(INpcStandbyShowModeT _o)
	{
		_o.Type = Type;
		_o.LookAtConfigs = new List<INpcLookAtConfigT>();
		for (int i = 0; i < LookAtConfigsLength; i++)
		{
			_o.LookAtConfigs.Add(LookAtConfigs(i).HasValue ? LookAtConfigs(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<INpcStandbyShowMode> Pack(FlatBufferBuilder builder, INpcStandbyShowModeT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset lookAtConfigsOffset = default;
		if (_o.LookAtConfigs != null)
		{
			Offset<INpcLookAtConfig>[] array = new Offset<INpcLookAtConfig>[_o.LookAtConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INpcLookAtConfig.Pack(builder, _o.LookAtConfigs[i]);
			}
			lookAtConfigsOffset = CreateLookAtConfigsVector(builder, array);
		}
		return CreateINpcStandbyShowMode(builder, _o.Type, lookAtConfigsOffset, _o.NullMask);
	}
}
