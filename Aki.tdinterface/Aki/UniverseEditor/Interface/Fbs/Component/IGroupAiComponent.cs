using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupAiComponent : IFlatbufferObject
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

	public int EntitiesLength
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

	public TGroupAiOption OptionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TGroupAiOption.NONE;
			}
			return (TGroupAiOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SyncTagsLength
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IGroupAiComponent GetRootAsIGroupAiComponent(ByteBuffer _bb)
	{
		return GetRootAsIGroupAiComponent(_bb, default);
	}

	public static IGroupAiComponent GetRootAsIGroupAiComponent(ByteBuffer _bb, IGroupAiComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupAiComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Entities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntitiesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetEntitiesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGroupAiModeDefault OptionAsIGroupAiModeDefault()
	{
		return this.Option<IGroupAiModeDefault>().Value;
	}

	public IGroupAiMonsterEcology OptionAsIGroupAiMonsterEcology()
	{
		return this.Option<IGroupAiMonsterEcology>().Value;
	}

	public IGroupAiPatrol OptionAsIGroupAiPatrol()
	{
		return this.Option<IGroupAiPatrol>().Value;
	}

	public string SyncTags(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IGroupAiComponent> CreateIGroupAiComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset EntitiesOffset = default(VectorOffset), TGroupAiOption Option_type = TGroupAiOption.NONE, int OptionOffset = 0, VectorOffset SyncTagsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddSyncTags(builder, SyncTagsOffset);
		AddOption(builder, OptionOffset);
		AddEntities(builder, EntitiesOffset);
		AddNullMask(builder, NullMask);
		AddOptionType(builder, Option_type);
		AddDisabled(builder, Disabled);
		return EndIGroupAiComponent(builder);
	}

	public static void StartIGroupAiComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entitiesOffset.Value, 0);
	}

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TGroupAiOption optionType)
	{
		builder.AddByte(2, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(3, optionOffset, 0);
	}

	public static void AddSyncTags(FlatBufferBuilder builder, VectorOffset syncTagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, syncTagsOffset.Value, 0);
	}

	public static VectorOffset CreateSyncTagsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSyncTagsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSyncTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSyncTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSyncTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IGroupAiComponent> EndIGroupAiComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGroupAiComponent>(builder.EndTable());
	}

	public IGroupAiComponentT UnPack()
	{
		IGroupAiComponentT groupAiComponentT = new IGroupAiComponentT();
		UnPackTo(groupAiComponentT);
		return groupAiComponentT;
	}

	public void UnPackTo(IGroupAiComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Entities = new List<int>();
		for (int i = 0; i < EntitiesLength; i++)
		{
			_o.Entities.Add(Entities(i));
		}
		_o.Option = new TGroupAiOptionUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TGroupAiOption.IGroupAiModeDefault:
			_o.Option.Value = (this.Option<IGroupAiModeDefault>().HasValue ? this.Option<IGroupAiModeDefault>().Value.UnPack() : null);
			break;
		case TGroupAiOption.IGroupAiMonsterEcology:
			_o.Option.Value = (this.Option<IGroupAiMonsterEcology>().HasValue ? this.Option<IGroupAiMonsterEcology>().Value.UnPack() : null);
			break;
		case TGroupAiOption.IGroupAiPatrol:
			_o.Option.Value = (this.Option<IGroupAiPatrol>().HasValue ? this.Option<IGroupAiPatrol>().Value.UnPack() : null);
			break;
		}
		_o.SyncTags = new List<string>();
		for (int j = 0; j < SyncTagsLength; j++)
		{
			_o.SyncTags.Add(SyncTags(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IGroupAiComponent> Pack(FlatBufferBuilder builder, IGroupAiComponentT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entitiesOffset = default;
		if (_o.Entities != null)
		{
			int[] data = _o.Entities.ToArray();
			entitiesOffset = CreateEntitiesVector(builder, data);
		}
		TGroupAiOption option_type = ((_o.Option != null) ? _o.Option.Type : TGroupAiOption.NONE);
		int optionOffset = ((_o.Option != null) ? TGroupAiOptionUnion.Pack(builder, _o.Option) : 0);
		VectorOffset syncTagsOffset = default;
		if (_o.SyncTags != null)
		{
			StringOffset[] array = new StringOffset[_o.SyncTags.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.SyncTags[i]);
			}
			syncTagsOffset = CreateSyncTagsVector(builder, array);
		}
		return CreateIGroupAiComponent(builder, _o.Disabled, entitiesOffset, option_type, optionOffset, syncTagsOffset, _o.NullMask);
	}
}
