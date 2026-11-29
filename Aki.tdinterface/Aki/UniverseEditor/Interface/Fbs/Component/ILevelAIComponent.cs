using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelAIComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int StatesLength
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

	public string BtTreeAsset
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

	public ICommonBtOverride? CommonBtOverride
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICommonBtOverride).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ILevelAIComponent GetRootAsILevelAIComponent(ByteBuffer _bb)
	{
		return GetRootAsILevelAIComponent(_bb, default);
	}

	public static ILevelAIComponent GetRootAsILevelAIComponent(ByteBuffer _bb, ILevelAIComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelAIComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILevelAIState? States(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ILevelAIState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetBtTreeAssetBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetBtTreeAssetArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ILevelAIComponent> CreateILevelAIComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset StatesOffset = default(VectorOffset), StringOffset BtTreeAssetOffset = default(StringOffset), Offset<ICommonBtOverride> CommonBtOverrideOffset = default(Offset<ICommonBtOverride>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCommonBtOverride(builder, CommonBtOverrideOffset);
		AddBtTreeAsset(builder, BtTreeAssetOffset);
		AddStates(builder, StatesOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndILevelAIComponent(builder);
	}

	public static void StartILevelAIComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddStates(FlatBufferBuilder builder, VectorOffset statesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, statesOffset.Value, 0);
	}

	public static VectorOffset CreateStatesVector(FlatBufferBuilder builder, Offset<ILevelAIState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, Offset<ILevelAIState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILevelAIState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILevelAIState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILevelAIState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILevelAIState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBtTreeAsset(FlatBufferBuilder builder, StringOffset btTreeAssetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, btTreeAssetOffset.Value, 0);
	}

	public static void AddCommonBtOverride(FlatBufferBuilder builder, Offset<ICommonBtOverride> commonBtOverrideOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, commonBtOverrideOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ILevelAIComponent> EndILevelAIComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelAIComponent>(builder.EndTable());
	}

	public ILevelAIComponentT UnPack()
	{
		ILevelAIComponentT levelAIComponentT = new ILevelAIComponentT();
		UnPackTo(levelAIComponentT);
		return levelAIComponentT;
	}

	public void UnPackTo(ILevelAIComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.States = new List<ILevelAIStateT>();
		for (int i = 0; i < StatesLength; i++)
		{
			_o.States.Add(States(i).HasValue ? States(i).Value.UnPack() : null);
		}
		_o.BtTreeAsset = BtTreeAsset;
		_o.CommonBtOverride = (CommonBtOverride.HasValue ? CommonBtOverride.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelAIComponent> Pack(FlatBufferBuilder builder, ILevelAIComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset statesOffset = default;
		if (_o.States != null)
		{
			Offset<ILevelAIState>[] array = new Offset<ILevelAIState>[_o.States.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILevelAIState.Pack(builder, _o.States[i]);
			}
			statesOffset = CreateStatesVector(builder, array);
		}
		StringOffset btTreeAssetOffset = ((_o.BtTreeAsset == null) ? default(StringOffset) : builder.CreateString(_o.BtTreeAsset));
		Offset<ICommonBtOverride> commonBtOverrideOffset = ((_o.CommonBtOverride == null) ? default(Offset<ICommonBtOverride>) : ICommonBtOverride.Pack(builder, _o.CommonBtOverride));
		return CreateILevelAIComponent(builder, _o.Disabled, statesOffset, btTreeAssetOffset, commonBtOverrideOffset, _o.NullMask);
	}
}
