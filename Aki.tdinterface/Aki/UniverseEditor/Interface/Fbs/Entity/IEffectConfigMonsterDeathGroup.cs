using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEffectConfigMonsterDeathGroup : IFlatbufferObject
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

	public int EffectGroupLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEffectConfigMonsterDeathGroup GetRootAsIEffectConfigMonsterDeathGroup(ByteBuffer _bb)
	{
		return GetRootAsIEffectConfigMonsterDeathGroup(_bb, default);
	}

	public static IEffectConfigMonsterDeathGroup GetRootAsIEffectConfigMonsterDeathGroup(ByteBuffer _bb, IEffectConfigMonsterDeathGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectConfigMonsterDeathGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IMonsterTagDeathEffectData? EffectGroup(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterTagDeathEffectData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEffectConfigMonsterDeathGroup> CreateIEffectConfigMonsterDeathGroup(FlatBufferBuilder builder, EEffectConfigType Type = EEffectConfigType.Death, VectorOffset EffectGroupOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEffectGroup(builder, EffectGroupOffset);
		AddType(builder, Type);
		return EndIEffectConfigMonsterDeathGroup(builder);
	}

	public static void StartIEffectConfigMonsterDeathGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEffectConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffectGroup(FlatBufferBuilder builder, VectorOffset effectGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectGroupOffset.Value, 0);
	}

	public static VectorOffset CreateEffectGroupVector(FlatBufferBuilder builder, Offset<IMonsterTagDeathEffectData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectGroupVectorBlock(FlatBufferBuilder builder, Offset<IMonsterTagDeathEffectData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMonsterTagDeathEffectData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectGroupVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMonsterTagDeathEffectData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMonsterTagDeathEffectData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectGroupVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMonsterTagDeathEffectData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEffectGroupVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEffectConfigMonsterDeathGroup> EndIEffectConfigMonsterDeathGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEffectConfigMonsterDeathGroup>(builder.EndTable());
	}

	public IEffectConfigMonsterDeathGroupT UnPack()
	{
		IEffectConfigMonsterDeathGroupT effectConfigMonsterDeathGroupT = new IEffectConfigMonsterDeathGroupT();
		UnPackTo(effectConfigMonsterDeathGroupT);
		return effectConfigMonsterDeathGroupT;
	}

	public void UnPackTo(IEffectConfigMonsterDeathGroupT _o)
	{
		_o.Type = Type;
		_o.EffectGroup = new List<IMonsterTagDeathEffectDataT>();
		for (int i = 0; i < EffectGroupLength; i++)
		{
			_o.EffectGroup.Add(EffectGroup(i).HasValue ? EffectGroup(i).Value.UnPack() : null);
		}
	}

	public static Offset<IEffectConfigMonsterDeathGroup> Pack(FlatBufferBuilder builder, IEffectConfigMonsterDeathGroupT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset effectGroupOffset = default;
		if (_o.EffectGroup != null)
		{
			Offset<IMonsterTagDeathEffectData>[] array = new Offset<IMonsterTagDeathEffectData>[_o.EffectGroup.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMonsterTagDeathEffectData.Pack(builder, _o.EffectGroup[i]);
			}
			effectGroupOffset = CreateEffectGroupVector(builder, array);
		}
		return CreateIEffectConfigMonsterDeathGroup(builder, _o.Type, effectGroupOffset);
	}
}
