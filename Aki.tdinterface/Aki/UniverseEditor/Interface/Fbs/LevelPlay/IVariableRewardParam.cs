using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IVariableRewardParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayRewardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayRewardType.None;
			}
			return (ELevelPlayRewardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RewardConfigLength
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

	public static IVariableRewardParam GetRootAsIVariableRewardParam(ByteBuffer _bb)
	{
		return GetRootAsIVariableRewardParam(_bb, default);
	}

	public static IVariableRewardParam GetRootAsIVariableRewardParam(ByteBuffer _bb, IVariableRewardParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVariableRewardParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVariableRewardConfig? RewardConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IVariableRewardConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IVariableRewardParam> CreateIVariableRewardParam(FlatBufferBuilder builder, ELevelPlayRewardType Type = ELevelPlayRewardType.None, VectorOffset RewardConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRewardConfig(builder, RewardConfigOffset);
		AddType(builder, Type);
		return EndIVariableRewardParam(builder);
	}

	public static void StartIVariableRewardParam(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRewardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRewardConfig(FlatBufferBuilder builder, VectorOffset rewardConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rewardConfigOffset.Value, 0);
	}

	public static VectorOffset CreateRewardConfigVector(FlatBufferBuilder builder, Offset<IVariableRewardConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardConfigVectorBlock(FlatBufferBuilder builder, Offset<IVariableRewardConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVariableRewardConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVariableRewardConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVariableRewardConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVariableRewardConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRewardConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IVariableRewardParam> EndIVariableRewardParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVariableRewardParam>(builder.EndTable());
	}

	public IVariableRewardParamT UnPack()
	{
		IVariableRewardParamT variableRewardParamT = new IVariableRewardParamT();
		UnPackTo(variableRewardParamT);
		return variableRewardParamT;
	}

	public void UnPackTo(IVariableRewardParamT _o)
	{
		_o.Type = Type;
		_o.RewardConfig = new List<IVariableRewardConfigT>();
		for (int i = 0; i < RewardConfigLength; i++)
		{
			_o.RewardConfig.Add(RewardConfig(i).HasValue ? RewardConfig(i).Value.UnPack() : null);
		}
	}

	public static Offset<IVariableRewardParam> Pack(FlatBufferBuilder builder, IVariableRewardParamT _o)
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
		VectorOffset rewardConfigOffset = default;
		if (_o.RewardConfig != null)
		{
			Offset<IVariableRewardConfig>[] array = new Offset<IVariableRewardConfig>[_o.RewardConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVariableRewardConfig.Pack(builder, _o.RewardConfig[i]);
			}
			rewardConfigOffset = CreateRewardConfigVector(builder, array);
		}
		return CreateIVariableRewardParam(builder, _o.Type, rewardConfigOffset);
	}
}
