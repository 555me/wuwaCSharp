using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorConnectionConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ConnectionGroupsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEditorConnectionConfig GetRootAsIEditorConnectionConfig(ByteBuffer _bb)
	{
		return GetRootAsIEditorConnectionConfig(_bb, default);
	}

	public static IEditorConnectionConfig GetRootAsIEditorConnectionConfig(ByteBuffer _bb, IEditorConnectionConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorConnectionConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IConnectionGroup? ConnectionGroups(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IConnectionGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEditorConnectionConfig> CreateIEditorConnectionConfig(FlatBufferBuilder builder, VectorOffset ConnectionGroupsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddConnectionGroups(builder, ConnectionGroupsOffset);
		return EndIEditorConnectionConfig(builder);
	}

	public static void StartIEditorConnectionConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddConnectionGroups(FlatBufferBuilder builder, VectorOffset connectionGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, connectionGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateConnectionGroupsVector(FlatBufferBuilder builder, Offset<IConnectionGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConnectionGroupsVectorBlock(FlatBufferBuilder builder, Offset<IConnectionGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConnectionGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConnectionGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConnectionGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConnectionGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConnectionGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConnectionGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConnectionGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEditorConnectionConfig> EndIEditorConnectionConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEditorConnectionConfig>(builder.EndTable());
	}

	public IEditorConnectionConfigT UnPack()
	{
		IEditorConnectionConfigT editorConnectionConfigT = new IEditorConnectionConfigT();
		UnPackTo(editorConnectionConfigT);
		return editorConnectionConfigT;
	}

	public void UnPackTo(IEditorConnectionConfigT _o)
	{
		_o.ConnectionGroups = new List<IConnectionGroupT>();
		for (int i = 0; i < ConnectionGroupsLength; i++)
		{
			_o.ConnectionGroups.Add(ConnectionGroups(i).HasValue ? ConnectionGroups(i).Value.UnPack() : null);
		}
	}

	public static Offset<IEditorConnectionConfig> Pack(FlatBufferBuilder builder, IEditorConnectionConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset connectionGroupsOffset = default;
		if (_o.ConnectionGroups != null)
		{
			Offset<IConnectionGroup>[] array = new Offset<IConnectionGroup>[_o.ConnectionGroups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConnectionGroup.Pack(builder, _o.ConnectionGroups[i]);
			}
			connectionGroupsOffset = CreateConnectionGroupsVector(builder, array);
		}
		return CreateIEditorConnectionConfig(builder, connectionGroupsOffset);
	}
}
