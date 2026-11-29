using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInhalationAbilityComponent : IFlatbufferObject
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

	public int InhalationConfigsLength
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

	public static IInhalationAbilityComponent GetRootAsIInhalationAbilityComponent(ByteBuffer _bb)
	{
		return GetRootAsIInhalationAbilityComponent(_bb, default);
	}

	public static IInhalationAbilityComponent GetRootAsIInhalationAbilityComponent(ByteBuffer _bb, IInhalationAbilityComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInhalationAbilityComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IInhalationConfig? InhalationConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IInhalationConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IInhalationAbilityComponent> CreateIInhalationAbilityComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset InhalationConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInhalationConfigs(builder, InhalationConfigsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIInhalationAbilityComponent(builder);
	}

	public static void StartIInhalationAbilityComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddInhalationConfigs(FlatBufferBuilder builder, VectorOffset inhalationConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, inhalationConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateInhalationConfigsVector(FlatBufferBuilder builder, Offset<IInhalationConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInhalationConfigsVectorBlock(FlatBufferBuilder builder, Offset<IInhalationConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IInhalationConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInhalationConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IInhalationConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IInhalationConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInhalationConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IInhalationConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInhalationConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IInhalationAbilityComponent> EndIInhalationAbilityComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInhalationAbilityComponent>(builder.EndTable());
	}

	public IInhalationAbilityComponentT UnPack()
	{
		IInhalationAbilityComponentT inhalationAbilityComponentT = new IInhalationAbilityComponentT();
		UnPackTo(inhalationAbilityComponentT);
		return inhalationAbilityComponentT;
	}

	public void UnPackTo(IInhalationAbilityComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.InhalationConfigs = new List<IInhalationConfigT>();
		for (int i = 0; i < InhalationConfigsLength; i++)
		{
			_o.InhalationConfigs.Add(InhalationConfigs(i).HasValue ? InhalationConfigs(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IInhalationAbilityComponent> Pack(FlatBufferBuilder builder, IInhalationAbilityComponentT _o)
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
		VectorOffset inhalationConfigsOffset = default;
		if (_o.InhalationConfigs != null)
		{
			Offset<IInhalationConfig>[] array = new Offset<IInhalationConfig>[_o.InhalationConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IInhalationConfig.Pack(builder, _o.InhalationConfigs[i]);
			}
			inhalationConfigsOffset = CreateInhalationConfigsVector(builder, array);
		}
		return CreateIInhalationAbilityComponent(builder, _o.Disabled, inhalationConfigsOffset, _o.NullMask);
	}
}
