using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcPerformState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IInitNpcPerformState? InitState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IInitNpcPerformState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ConfigsLength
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

	public static INpcPerformState GetRootAsINpcPerformState(ByteBuffer _bb)
	{
		return GetRootAsINpcPerformState(_bb, default);
	}

	public static INpcPerformState GetRootAsINpcPerformState(ByteBuffer _bb, INpcPerformState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcPerformState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INpcPerformStateConfig? Configs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INpcPerformStateConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<INpcPerformState> CreateINpcPerformState(FlatBufferBuilder builder, Offset<IInitNpcPerformState> InitStateOffset = default(Offset<IInitNpcPerformState>), VectorOffset ConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfigs(builder, ConfigsOffset);
		AddInitState(builder, InitStateOffset);
		return EndINpcPerformState(builder);
	}

	public static void StartINpcPerformState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddInitState(FlatBufferBuilder builder, Offset<IInitNpcPerformState> initStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, initStateOffset.Value, 0);
	}

	public static void AddConfigs(FlatBufferBuilder builder, VectorOffset configsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configsOffset.Value, 0);
	}

	public static VectorOffset CreateConfigsVector(FlatBufferBuilder builder, Offset<INpcPerformStateConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, Offset<INpcPerformStateConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INpcPerformStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INpcPerformStateConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INpcPerformStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INpcPerformStateConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<INpcPerformState> EndINpcPerformState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcPerformState>(builder.EndTable());
	}

	public INpcPerformStateT UnPack()
	{
		INpcPerformStateT npcPerformStateT = new INpcPerformStateT();
		UnPackTo(npcPerformStateT);
		return npcPerformStateT;
	}

	public void UnPackTo(INpcPerformStateT _o)
	{
		_o.InitState = (InitState.HasValue ? InitState.Value.UnPack() : null);
		_o.Configs = new List<INpcPerformStateConfigT>();
		for (int i = 0; i < ConfigsLength; i++)
		{
			_o.Configs.Add(Configs(i).HasValue ? Configs(i).Value.UnPack() : null);
		}
	}

	public static Offset<INpcPerformState> Pack(FlatBufferBuilder builder, INpcPerformStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IInitNpcPerformState> initStateOffset = ((_o.InitState == null) ? default(Offset<IInitNpcPerformState>) : IInitNpcPerformState.Pack(builder, _o.InitState));
		VectorOffset configsOffset = default;
		if (_o.Configs != null)
		{
			Offset<INpcPerformStateConfig>[] array = new Offset<INpcPerformStateConfig>[_o.Configs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INpcPerformStateConfig.Pack(builder, _o.Configs[i]);
			}
			configsOffset = CreateConfigsVector(builder, array);
		}
		return CreateINpcPerformState(builder, initStateOffset, configsOffset);
	}
}
