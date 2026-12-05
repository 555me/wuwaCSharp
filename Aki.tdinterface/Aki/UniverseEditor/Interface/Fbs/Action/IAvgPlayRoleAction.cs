using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAvgPlayRoleAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RoleActionListLength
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

	public static IAvgPlayRoleAction GetRootAsIAvgPlayRoleAction(ByteBuffer _bb)
	{
		return GetRootAsIAvgPlayRoleAction(_bb, default);
	}

	public static IAvgPlayRoleAction GetRootAsIAvgPlayRoleAction(ByteBuffer _bb, IAvgPlayRoleAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAvgPlayRoleAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IAvgPlayRoleActionItem? RoleActionList(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IAvgPlayRoleActionItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IAvgPlayRoleAction> CreateIAvgPlayRoleAction(FlatBufferBuilder builder, VectorOffset RoleActionListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddRoleActionList(builder, RoleActionListOffset);
		return EndIAvgPlayRoleAction(builder);
	}

	public static void StartIAvgPlayRoleAction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddRoleActionList(FlatBufferBuilder builder, VectorOffset roleActionListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, roleActionListOffset.Value, 0);
	}

	public static VectorOffset CreateRoleActionListVector(FlatBufferBuilder builder, Offset<IAvgPlayRoleActionItem>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleActionListVectorBlock(FlatBufferBuilder builder, Offset<IAvgPlayRoleActionItem>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IAvgPlayRoleActionItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleActionListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IAvgPlayRoleActionItem>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IAvgPlayRoleActionItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleActionListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IAvgPlayRoleActionItem>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRoleActionListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IAvgPlayRoleAction> EndIAvgPlayRoleAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAvgPlayRoleAction>(builder.EndTable());
	}

	public IAvgPlayRoleActionT UnPack()
	{
		IAvgPlayRoleActionT avgPlayRoleActionT = new IAvgPlayRoleActionT();
		UnPackTo(avgPlayRoleActionT);
		return avgPlayRoleActionT;
	}

	public void UnPackTo(IAvgPlayRoleActionT _o)
	{
		_o.RoleActionList = new List<IAvgPlayRoleActionItemT>();
		for (int i = 0; i < RoleActionListLength; i++)
		{
			_o.RoleActionList.Add(RoleActionList(i).HasValue ? RoleActionList(i).Value.UnPack() : null);
		}
	}

	public static Offset<IAvgPlayRoleAction> Pack(FlatBufferBuilder builder, IAvgPlayRoleActionT _o)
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
		VectorOffset roleActionListOffset = default;
		if (_o.RoleActionList != null)
		{
			Offset<IAvgPlayRoleActionItem>[] array = new Offset<IAvgPlayRoleActionItem>[_o.RoleActionList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IAvgPlayRoleActionItem.Pack(builder, _o.RoleActionList[i]);
			}
			roleActionListOffset = CreateRoleActionListVector(builder, array);
		}
		return CreateIAvgPlayRoleAction(builder, roleActionListOffset);
	}
}
