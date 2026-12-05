using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IQuickHackSkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int ContentLength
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

	public static IQuickHackSkill GetRootAsIQuickHackSkill(ByteBuffer _bb)
	{
		return GetRootAsIQuickHackSkill(_bb, default);
	}

	public static IQuickHackSkill GetRootAsIQuickHackSkill(ByteBuffer _bb, IQuickHackSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuickHackSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IQuickHackSkillContent? Content(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IQuickHackSkillContent).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IQuickHackSkill> CreateIQuickHackSkill(FlatBufferBuilder builder, int Id = 0, VectorOffset ContentOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddContent(builder, ContentOffset);
		AddId(builder, Id);
		return EndIQuickHackSkill(builder);
	}

	public static void StartIQuickHackSkill(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddContent(FlatBufferBuilder builder, VectorOffset contentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, contentOffset.Value, 0);
	}

	public static VectorOffset CreateContentVector(FlatBufferBuilder builder, Offset<IQuickHackSkillContent>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateContentVectorBlock(FlatBufferBuilder builder, Offset<IQuickHackSkillContent>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IQuickHackSkillContent>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateContentVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IQuickHackSkillContent>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IQuickHackSkillContent>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateContentVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IQuickHackSkillContent>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartContentVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IQuickHackSkill> EndIQuickHackSkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuickHackSkill>(builder.EndTable());
	}

	public IQuickHackSkillT UnPack()
	{
		IQuickHackSkillT quickHackSkillT = new IQuickHackSkillT();
		UnPackTo(quickHackSkillT);
		return quickHackSkillT;
	}

	public void UnPackTo(IQuickHackSkillT _o)
	{
		_o.Id = Id;
		_o.Content = new List<IQuickHackSkillContentT>();
		for (int i = 0; i < ContentLength; i++)
		{
			_o.Content.Add(Content(i).HasValue ? Content(i).Value.UnPack() : null);
		}
	}

	public static Offset<IQuickHackSkill> Pack(FlatBufferBuilder builder, IQuickHackSkillT _o)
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
		VectorOffset contentOffset = default;
		if (_o.Content != null)
		{
			Offset<IQuickHackSkillContent>[] array = new Offset<IQuickHackSkillContent>[_o.Content.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IQuickHackSkillContent.Pack(builder, _o.Content[i]);
			}
			contentOffset = CreateContentVector(builder, array);
		}
		return CreateIQuickHackSkill(builder, _o.Id, contentOffset);
	}
}
