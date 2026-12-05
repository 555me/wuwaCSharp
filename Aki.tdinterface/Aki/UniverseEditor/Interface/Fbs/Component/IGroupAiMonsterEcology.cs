using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupAiMonsterEcology : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGroupAiMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGroupAiMode.Default;
			}
			return (EGroupAiMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Leader
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MembersLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGroupAiMonsterEcology GetRootAsIGroupAiMonsterEcology(ByteBuffer _bb)
	{
		return GetRootAsIGroupAiMonsterEcology(_bb, default);
	}

	public static IGroupAiMonsterEcology GetRootAsIGroupAiMonsterEcology(ByteBuffer _bb, IGroupAiMonsterEcology obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupAiMonsterEcology __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IGroupAiMonsterMember? Members(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IGroupAiMonsterMember).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IGroupAiMonsterEcology> CreateIGroupAiMonsterEcology(FlatBufferBuilder builder, EGroupAiMode Type = EGroupAiMode.Default, int Leader = 0, VectorOffset MembersOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMembers(builder, MembersOffset);
		AddLeader(builder, Leader);
		AddType(builder, Type);
		return EndIGroupAiMonsterEcology(builder);
	}

	public static void StartIGroupAiMonsterEcology(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EGroupAiMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLeader(FlatBufferBuilder builder, int leader)
	{
		builder.AddInt(1, leader, 0);
	}

	public static void AddMembers(FlatBufferBuilder builder, VectorOffset membersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, membersOffset.Value, 0);
	}

	public static VectorOffset CreateMembersVector(FlatBufferBuilder builder, Offset<IGroupAiMonsterMember>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMembersVectorBlock(FlatBufferBuilder builder, Offset<IGroupAiMonsterMember>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IGroupAiMonsterMember>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMembersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IGroupAiMonsterMember>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IGroupAiMonsterMember>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMembersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IGroupAiMonsterMember>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMembersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IGroupAiMonsterEcology> EndIGroupAiMonsterEcology(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGroupAiMonsterEcology>(builder.EndTable());
	}

	public IGroupAiMonsterEcologyT UnPack()
	{
		IGroupAiMonsterEcologyT groupAiMonsterEcologyT = new IGroupAiMonsterEcologyT();
		UnPackTo(groupAiMonsterEcologyT);
		return groupAiMonsterEcologyT;
	}

	public void UnPackTo(IGroupAiMonsterEcologyT _o)
	{
		_o.Type = Type;
		_o.Leader = Leader;
		_o.Members = new List<IGroupAiMonsterMemberT>();
		for (int i = 0; i < MembersLength; i++)
		{
			_o.Members.Add(Members(i).HasValue ? Members(i).Value.UnPack() : null);
		}
	}

	public static Offset<IGroupAiMonsterEcology> Pack(FlatBufferBuilder builder, IGroupAiMonsterEcologyT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset membersOffset = default;
		if (_o.Members != null)
		{
			Offset<IGroupAiMonsterMember>[] array = new Offset<IGroupAiMonsterMember>[_o.Members.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IGroupAiMonsterMember.Pack(builder, _o.Members[i]);
			}
			membersOffset = CreateMembersVector(builder, array);
		}
		return CreateIGroupAiMonsterEcology(builder, _o.Type, _o.Leader, membersOffset);
	}
}
