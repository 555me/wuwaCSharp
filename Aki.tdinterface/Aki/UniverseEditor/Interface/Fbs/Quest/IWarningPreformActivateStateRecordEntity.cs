using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IWarningPreformActivateStateRecordEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWarningPreformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWarningPreformType.FadeInScreen;
			}
			return (EWarningPreformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetEntityIdsLength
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

	public static IWarningPreformActivateStateRecordEntity GetRootAsIWarningPreformActivateStateRecordEntity(ByteBuffer _bb)
	{
		return GetRootAsIWarningPreformActivateStateRecordEntity(_bb, default);
	}

	public static IWarningPreformActivateStateRecordEntity GetRootAsIWarningPreformActivateStateRecordEntity(ByteBuffer _bb, IWarningPreformActivateStateRecordEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWarningPreformActivateStateRecordEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int TargetEntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetTargetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IWarningPreformActivateStateRecordEntity> CreateIWarningPreformActivateStateRecordEntity(FlatBufferBuilder builder, EWarningPreformType Type = EWarningPreformType.FadeInScreen, VectorOffset TargetEntityIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetEntityIds(builder, TargetEntityIdsOffset);
		AddType(builder, Type);
		return EndIWarningPreformActivateStateRecordEntity(builder);
	}

	public static void StartIWarningPreformActivateStateRecordEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EWarningPreformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetEntityIds(FlatBufferBuilder builder, VectorOffset targetEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateTargetEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTargetEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IWarningPreformActivateStateRecordEntity> EndIWarningPreformActivateStateRecordEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWarningPreformActivateStateRecordEntity>(builder.EndTable());
	}

	public IWarningPreformActivateStateRecordEntityT UnPack()
	{
		IWarningPreformActivateStateRecordEntityT warningPreformActivateStateRecordEntityT = new IWarningPreformActivateStateRecordEntityT();
		UnPackTo(warningPreformActivateStateRecordEntityT);
		return warningPreformActivateStateRecordEntityT;
	}

	public void UnPackTo(IWarningPreformActivateStateRecordEntityT _o)
	{
		_o.Type = Type;
		_o.TargetEntityIds = new List<int>();
		for (int i = 0; i < TargetEntityIdsLength; i++)
		{
			_o.TargetEntityIds.Add(TargetEntityIds(i));
		}
	}

	public static Offset<IWarningPreformActivateStateRecordEntity> Pack(FlatBufferBuilder builder, IWarningPreformActivateStateRecordEntityT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset targetEntityIdsOffset = default;
		if (_o.TargetEntityIds != null)
		{
			int[] data = _o.TargetEntityIds.ToArray();
			targetEntityIdsOffset = CreateTargetEntityIdsVector(builder, data);
		}
		return CreateIWarningPreformActivateStateRecordEntity(builder, _o.Type, targetEntityIdsOffset);
	}
}
