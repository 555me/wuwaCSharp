using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterNpcInteractionEnableConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InteractionsTypeLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InteractionsLength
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

	public static IMonsterNpcInteractionEnableConfig GetRootAsIMonsterNpcInteractionEnableConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterNpcInteractionEnableConfig(_bb, default);
	}

	public static IMonsterNpcInteractionEnableConfig GetRootAsIMonsterNpcInteractionEnableConfig(ByteBuffer _bb, IMonsterNpcInteractionEnableConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterNpcInteractionEnableConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TMonsterNpcInteractionConfig InteractionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TMonsterNpcInteractionConfig.NONE;
		}
		return (TMonsterNpcInteractionConfig)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMonsterNpcInteractionConfig> GetInteractionsTypeBytes()
	{
		return __p.__vector_as_span<TMonsterNpcInteractionConfig>(4, 1);
	}

	public TMonsterNpcInteractionConfig[] GetInteractionsTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMonsterNpcInteractionConfig[] array = new TMonsterNpcInteractionConfig[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMonsterNpcInteractionConfig)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Interactions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IMonsterNpcInteractionEnableConfig> CreateIMonsterNpcInteractionEnableConfig(FlatBufferBuilder builder, VectorOffset Interactions_typeOffset = default(VectorOffset), VectorOffset InteractionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddInteractions(builder, InteractionsOffset);
		AddInteractionsType(builder, Interactions_typeOffset);
		return EndIMonsterNpcInteractionEnableConfig(builder);
	}

	public static void StartIMonsterNpcInteractionEnableConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddInteractionsType(FlatBufferBuilder builder, VectorOffset interactionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, interactionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateInteractionsTypeVector(FlatBufferBuilder builder, TMonsterNpcInteractionConfig[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractionsTypeVectorBlock(FlatBufferBuilder builder, TMonsterNpcInteractionConfig[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMonsterNpcInteractionConfig>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMonsterNpcInteractionConfig> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMonsterNpcInteractionConfig>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMonsterNpcInteractionConfig>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInteractionsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddInteractions(FlatBufferBuilder builder, VectorOffset interactionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, interactionsOffset.Value, 0);
	}

	public static VectorOffset CreateInteractionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInteractionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IMonsterNpcInteractionEnableConfig> EndIMonsterNpcInteractionEnableConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterNpcInteractionEnableConfig>(builder.EndTable());
	}

	public IMonsterNpcInteractionEnableConfigT UnPack()
	{
		IMonsterNpcInteractionEnableConfigT monsterNpcInteractionEnableConfigT = new IMonsterNpcInteractionEnableConfigT();
		UnPackTo(monsterNpcInteractionEnableConfigT);
		return monsterNpcInteractionEnableConfigT;
	}

	public void UnPackTo(IMonsterNpcInteractionEnableConfigT _o)
	{
		_o.Interactions = new List<TMonsterNpcInteractionConfigUnion>();
		for (int i = 0; i < InteractionsLength; i++)
		{
			TMonsterNpcInteractionConfigUnion tMonsterNpcInteractionConfigUnion = new TMonsterNpcInteractionConfigUnion();
			tMonsterNpcInteractionConfigUnion.Type = InteractionsType(i);
			switch (InteractionsType(i))
			{
			case TMonsterNpcInteractionConfig.IMonsterNpcInteractionGazePerform:
				tMonsterNpcInteractionConfigUnion.Value = (this.Interactions<IMonsterNpcInteractionGazePerform>(i).HasValue ? this.Interactions<IMonsterNpcInteractionGazePerform>(i).Value.UnPack() : null);
				break;
			case TMonsterNpcInteractionConfig.IMonsterNpcInteractionHook:
				tMonsterNpcInteractionConfigUnion.Value = (this.Interactions<IMonsterNpcInteractionHook>(i).HasValue ? this.Interactions<IMonsterNpcInteractionHook>(i).Value.UnPack() : null);
				break;
			case TMonsterNpcInteractionConfig.IMonsterNpcInteractionSwordRiding:
				tMonsterNpcInteractionConfigUnion.Value = (this.Interactions<IMonsterNpcInteractionSwordRiding>(i).HasValue ? this.Interactions<IMonsterNpcInteractionSwordRiding>(i).Value.UnPack() : null);
				break;
			case TMonsterNpcInteractionConfig.IMonsterNpcInteractionWallRun:
				tMonsterNpcInteractionConfigUnion.Value = (this.Interactions<IMonsterNpcInteractionWallRun>(i).HasValue ? this.Interactions<IMonsterNpcInteractionWallRun>(i).Value.UnPack() : null);
				break;
			}
			_o.Interactions.Add(tMonsterNpcInteractionConfigUnion);
		}
	}

	public static Offset<IMonsterNpcInteractionEnableConfig> Pack(FlatBufferBuilder builder, IMonsterNpcInteractionEnableConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset interactions_typeOffset = default;
		if (_o.Interactions != null)
		{
			TMonsterNpcInteractionConfig[] array = new TMonsterNpcInteractionConfig[_o.Interactions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Interactions[i].Type;
			}
			interactions_typeOffset = CreateInteractionsTypeVector(builder, array);
		}
		VectorOffset interactionsOffset = default;
		if (_o.Interactions != null)
		{
			int[] array2 = new int[_o.Interactions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TMonsterNpcInteractionConfigUnion.Pack(builder, _o.Interactions[j]);
			}
			interactionsOffset = CreateInteractionsVector(builder, array2);
		}
		return CreateIMonsterNpcInteractionEnableConfig(builder, interactions_typeOffset, interactionsOffset);
	}
}
