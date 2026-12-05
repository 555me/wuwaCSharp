using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientModifyTargetTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsAddTag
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

	public TClientModifyTarget TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientModifyTarget.NONE;
			}
			return (TClientModifyTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PerformanceTagLength
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IClientModifyTargetTag GetRootAsIClientModifyTargetTag(ByteBuffer _bb)
	{
		return GetRootAsIClientModifyTargetTag(_bb, default);
	}

	public static IClientModifyTargetTag GetRootAsIClientModifyTargetTag(ByteBuffer _bb, IClientModifyTargetTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientModifyTargetTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IClientModifyPlayerTarget TargetAsIClientModifyPlayerTarget()
	{
		return this.Target<IClientModifyPlayerTarget>().Value;
	}

	public IClientModifySelfTarget TargetAsIClientModifySelfTarget()
	{
		return this.Target<IClientModifySelfTarget>().Value;
	}

	public string PerformanceTag(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IClientModifyTargetTag> CreateIClientModifyTargetTag(FlatBufferBuilder builder, bool IsAddTag = false, TClientModifyTarget Target_type = TClientModifyTarget.NONE, int TargetOffset = 0, VectorOffset PerformanceTagOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPerformanceTag(builder, PerformanceTagOffset);
		AddTarget(builder, TargetOffset);
		AddTargetType(builder, Target_type);
		AddIsAddTag(builder, IsAddTag);
		return EndIClientModifyTargetTag(builder);
	}

	public static void StartIClientModifyTargetTag(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddIsAddTag(FlatBufferBuilder builder, bool isAddTag)
	{
		builder.AddBool(0, isAddTag, false);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TClientModifyTarget targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddPerformanceTag(FlatBufferBuilder builder, VectorOffset performanceTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, performanceTagOffset.Value, 0);
	}

	public static VectorOffset CreatePerformanceTagVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceTagVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceTagVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceTagVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPerformanceTagVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IClientModifyTargetTag> EndIClientModifyTargetTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientModifyTargetTag>(builder.EndTable());
	}

	public IClientModifyTargetTagT UnPack()
	{
		IClientModifyTargetTagT clientModifyTargetTagT = new IClientModifyTargetTagT();
		UnPackTo(clientModifyTargetTagT);
		return clientModifyTargetTagT;
	}

	public void UnPackTo(IClientModifyTargetTagT _o)
	{
		_o.IsAddTag = IsAddTag;
		_o.Target = new TClientModifyTargetUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TClientModifyTarget.IClientModifyPlayerTarget:
			_o.Target.Value = (this.Target<IClientModifyPlayerTarget>().HasValue ? this.Target<IClientModifyPlayerTarget>().Value.UnPack() : null);
			break;
		case TClientModifyTarget.IClientModifySelfTarget:
			_o.Target.Value = (this.Target<IClientModifySelfTarget>().HasValue ? this.Target<IClientModifySelfTarget>().Value.UnPack() : null);
			break;
		}
		_o.PerformanceTag = new List<string>();
		for (int i = 0; i < PerformanceTagLength; i++)
		{
			_o.PerformanceTag.Add(PerformanceTag(i));
		}
	}

	public static Offset<IClientModifyTargetTag> Pack(FlatBufferBuilder builder, IClientModifyTargetTagT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TClientModifyTarget target_type = ((_o.Target != null) ? _o.Target.Type : TClientModifyTarget.NONE);
		int targetOffset = ((_o.Target != null) ? TClientModifyTargetUnion.Pack(builder, _o.Target) : 0);
		VectorOffset performanceTagOffset = default;
		if (_o.PerformanceTag != null)
		{
			StringOffset[] array = new StringOffset[_o.PerformanceTag.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.PerformanceTag[i]);
			}
			performanceTagOffset = CreatePerformanceTagVector(builder, array);
		}
		return CreateIClientModifyTargetTag(builder, _o.IsAddTag, target_type, targetOffset, performanceTagOffset);
	}
}
