using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcStandbyShowFinitely : IFlatbufferObject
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

	public ENpcStandbyShowFinitelyPlayMode PlayMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ENpcStandbyShowFinitelyPlayMode.Randomly;
			}
			return (ENpcStandbyShowFinitelyPlayMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MontagesLength
	{
		get
		{
			int num = __p.__offset(10);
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

	public static INpcStandbyShowFinitely GetRootAsINpcStandbyShowFinitely(ByteBuffer _bb)
	{
		return GetRootAsINpcStandbyShowFinitely(_bb, default);
	}

	public static INpcStandbyShowFinitely GetRootAsINpcStandbyShowFinitely(ByteBuffer _bb, INpcStandbyShowFinitely obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcStandbyShowFinitely __assign(int _i, ByteBuffer _bb)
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

	public INpcStandbyShowFinitelyInfo? Montages(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(INpcStandbyShowFinitelyInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<INpcStandbyShowFinitely> CreateINpcStandbyShowFinitely(FlatBufferBuilder builder, ENpcStandbyShowMode Type = ENpcStandbyShowMode.Finite, VectorOffset LookAtConfigsOffset = default(VectorOffset), ENpcStandbyShowFinitelyPlayMode PlayMode = ENpcStandbyShowFinitelyPlayMode.Randomly, VectorOffset MontagesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMontages(builder, MontagesOffset);
		AddLookAtConfigs(builder, LookAtConfigsOffset);
		AddNullMask(builder, NullMask);
		AddPlayMode(builder, PlayMode);
		AddType(builder, Type);
		return EndINpcStandbyShowFinitely(builder);
	}

	public static void StartINpcStandbyShowFinitely(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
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

	public static void AddPlayMode(FlatBufferBuilder builder, ENpcStandbyShowFinitelyPlayMode playMode)
	{
		builder.AddByte(2, (byte)playMode, (byte)0);
	}

	public static void AddMontages(FlatBufferBuilder builder, VectorOffset montagesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, montagesOffset.Value, 0);
	}

	public static VectorOffset CreateMontagesVector(FlatBufferBuilder builder, Offset<INpcStandbyShowFinitelyInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMontagesVectorBlock(FlatBufferBuilder builder, Offset<INpcStandbyShowFinitelyInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INpcStandbyShowFinitelyInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMontagesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INpcStandbyShowFinitelyInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INpcStandbyShowFinitelyInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMontagesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INpcStandbyShowFinitelyInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMontagesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<INpcStandbyShowFinitely> EndINpcStandbyShowFinitely(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcStandbyShowFinitely>(builder.EndTable());
	}

	public INpcStandbyShowFinitelyT UnPack()
	{
		INpcStandbyShowFinitelyT npcStandbyShowFinitelyT = new INpcStandbyShowFinitelyT();
		UnPackTo(npcStandbyShowFinitelyT);
		return npcStandbyShowFinitelyT;
	}

	public void UnPackTo(INpcStandbyShowFinitelyT _o)
	{
		_o.Type = Type;
		_o.LookAtConfigs = new List<INpcLookAtConfigT>();
		for (int i = 0; i < LookAtConfigsLength; i++)
		{
			_o.LookAtConfigs.Add(LookAtConfigs(i).HasValue ? LookAtConfigs(i).Value.UnPack() : null);
		}
		_o.PlayMode = PlayMode;
		_o.Montages = new List<INpcStandbyShowFinitelyInfoT>();
		for (int j = 0; j < MontagesLength; j++)
		{
			_o.Montages.Add(Montages(j).HasValue ? Montages(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<INpcStandbyShowFinitely> Pack(FlatBufferBuilder builder, INpcStandbyShowFinitelyT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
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
		VectorOffset montagesOffset = default;
		if (_o.Montages != null)
		{
			Offset<INpcStandbyShowFinitelyInfo>[] array2 = new Offset<INpcStandbyShowFinitelyInfo>[_o.Montages.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = INpcStandbyShowFinitelyInfo.Pack(builder, _o.Montages[j]);
			}
			montagesOffset = CreateMontagesVector(builder, array2);
		}
		return CreateINpcStandbyShowFinitely(builder, _o.Type, lookAtConfigsOffset, _o.PlayMode, montagesOffset, _o.NullMask);
	}
}
