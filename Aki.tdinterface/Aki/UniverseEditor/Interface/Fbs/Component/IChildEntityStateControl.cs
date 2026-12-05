using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IChildEntityStateControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETemplateEntityGroupType GroupType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETemplateEntityGroupType.None;
			}
			return (ETemplateEntityGroupType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string InitState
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

	public int OnChildStateChangedConfigsLength
	{
		get
		{
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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

	public static IChildEntityStateControl GetRootAsIChildEntityStateControl(ByteBuffer _bb)
	{
		return GetRootAsIChildEntityStateControl(_bb, default);
	}

	public static IChildEntityStateControl GetRootAsIChildEntityStateControl(ByteBuffer _bb, IChildEntityStateControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChildEntityStateControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetInitStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetInitStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IChildStateChangedConfig? OnChildStateChangedConfigs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IChildStateChangedConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IChildEntityStateControl> CreateIChildEntityStateControl(FlatBufferBuilder builder, ETemplateEntityGroupType GroupType = ETemplateEntityGroupType.None, StringOffset InitStateOffset = default(StringOffset), VectorOffset OnChildStateChangedConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddOnChildStateChangedConfigs(builder, OnChildStateChangedConfigsOffset);
		AddInitState(builder, InitStateOffset);
		AddNullMask(builder, NullMask);
		AddGroupType(builder, GroupType);
		return EndIChildEntityStateControl(builder);
	}

	public static void StartIChildEntityStateControl(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddGroupType(FlatBufferBuilder builder, ETemplateEntityGroupType groupType)
	{
		builder.AddByte(0, (byte)groupType, (byte)0);
	}

	public static void AddInitState(FlatBufferBuilder builder, StringOffset initStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, initStateOffset.Value, 0);
	}

	public static void AddOnChildStateChangedConfigs(FlatBufferBuilder builder, VectorOffset onChildStateChangedConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, onChildStateChangedConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateOnChildStateChangedConfigsVector(FlatBufferBuilder builder, Offset<IChildStateChangedConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOnChildStateChangedConfigsVectorBlock(FlatBufferBuilder builder, Offset<IChildStateChangedConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IChildStateChangedConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnChildStateChangedConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IChildStateChangedConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IChildStateChangedConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnChildStateChangedConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IChildStateChangedConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOnChildStateChangedConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IChildEntityStateControl> EndIChildEntityStateControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChildEntityStateControl>(builder.EndTable());
	}

	public IChildEntityStateControlT UnPack()
	{
		IChildEntityStateControlT childEntityStateControlT = new IChildEntityStateControlT();
		UnPackTo(childEntityStateControlT);
		return childEntityStateControlT;
	}

	public void UnPackTo(IChildEntityStateControlT _o)
	{
		_o.GroupType = GroupType;
		_o.InitState = InitState;
		_o.OnChildStateChangedConfigs = new List<IChildStateChangedConfigT>();
		for (int i = 0; i < OnChildStateChangedConfigsLength; i++)
		{
			_o.OnChildStateChangedConfigs.Add(OnChildStateChangedConfigs(i).HasValue ? OnChildStateChangedConfigs(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IChildEntityStateControl> Pack(FlatBufferBuilder builder, IChildEntityStateControlT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset initStateOffset = ((_o.InitState == null) ? default(StringOffset) : builder.CreateString(_o.InitState));
		VectorOffset onChildStateChangedConfigsOffset = default;
		if (_o.OnChildStateChangedConfigs != null)
		{
			Offset<IChildStateChangedConfig>[] array = new Offset<IChildStateChangedConfig>[_o.OnChildStateChangedConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IChildStateChangedConfig.Pack(builder, _o.OnChildStateChangedConfigs[i]);
			}
			onChildStateChangedConfigsOffset = CreateOnChildStateChangedConfigsVector(builder, array);
		}
		return CreateIChildEntityStateControl(builder, _o.GroupType, initStateOffset, onChildStateChangedConfigsOffset, _o.NullMask);
	}
}
