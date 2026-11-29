using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public struct IPlaceholderGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FragmentId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PlaceholdersLength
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

	public static IPlaceholderGroup GetRootAsIPlaceholderGroup(ByteBuffer _bb)
	{
		return GetRootAsIPlaceholderGroup(_bb, default);
	}

	public static IPlaceholderGroup GetRootAsIPlaceholderGroup(ByteBuffer _bb, IPlaceholderGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlaceholderGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPlaceholder? Placeholders(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IPlaceholder).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPlaceholderGroup> CreateIPlaceholderGroup(FlatBufferBuilder builder, int FragmentId = 0, VectorOffset PlaceholdersOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPlaceholders(builder, PlaceholdersOffset);
		AddFragmentId(builder, FragmentId);
		return EndIPlaceholderGroup(builder);
	}

	public static void StartIPlaceholderGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFragmentId(FlatBufferBuilder builder, int fragmentId)
	{
		builder.AddInt(0, fragmentId, 0);
	}

	public static void AddPlaceholders(FlatBufferBuilder builder, VectorOffset placeholdersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, placeholdersOffset.Value, 0);
	}

	public static VectorOffset CreatePlaceholdersVector(FlatBufferBuilder builder, Offset<IPlaceholder>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePlaceholdersVectorBlock(FlatBufferBuilder builder, Offset<IPlaceholder>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPlaceholder>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlaceholdersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPlaceholder>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPlaceholder>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlaceholdersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPlaceholder>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPlaceholdersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPlaceholderGroup> EndIPlaceholderGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlaceholderGroup>(builder.EndTable());
	}

	public IPlaceholderGroupT UnPack()
	{
		IPlaceholderGroupT placeholderGroupT = new IPlaceholderGroupT();
		UnPackTo(placeholderGroupT);
		return placeholderGroupT;
	}

	public void UnPackTo(IPlaceholderGroupT _o)
	{
		_o.FragmentId = FragmentId;
		_o.Placeholders = new List<IPlaceholderT>();
		for (int i = 0; i < PlaceholdersLength; i++)
		{
			_o.Placeholders.Add(Placeholders(i).HasValue ? Placeholders(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPlaceholderGroup> Pack(FlatBufferBuilder builder, IPlaceholderGroupT _o)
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
		VectorOffset placeholdersOffset = default;
		if (_o.Placeholders != null)
		{
			Offset<IPlaceholder>[] array = new Offset<IPlaceholder>[_o.Placeholders.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPlaceholder.Pack(builder, _o.Placeholders[i]);
			}
			placeholdersOffset = CreatePlaceholdersVector(builder, array);
		}
		return CreateIPlaceholderGroup(builder, _o.FragmentId, placeholdersOffset);
	}
}
