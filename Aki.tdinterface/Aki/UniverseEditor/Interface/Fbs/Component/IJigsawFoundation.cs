using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IJigsawFoundation : IFlatbufferObject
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

	public int ModelId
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

	public IVectorInfo? PlaceOffset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int InitMatchListLength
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

	public TJigsawCompleteCondition CompleteConditionType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TJigsawCompleteCondition.NONE;
			}
			return (TJigsawCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IJigsawCompletedConfig? CompletedConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IJigsawCompletedConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IJigsawConfig? JigsawConfig
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IJigsawConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MatchedConfigLength
	{
		get
		{
			int num = __p.__offset(20);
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
			int num = __p.__offset(22);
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

	public static IJigsawFoundation GetRootAsIJigsawFoundation(ByteBuffer _bb)
	{
		return GetRootAsIJigsawFoundation(_bb, default);
	}

	public static IJigsawFoundation GetRootAsIJigsawFoundation(ByteBuffer _bb, IJigsawFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IJigsawFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IJigsawPieceMatch? InitMatchList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IJigsawPieceMatch).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? CompleteCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActivateAllCorrectPiece CompleteConditionAsIActivateAllCorrectPiece()
	{
		return this.CompleteCondition<IActivateAllCorrectPiece>().Value;
	}

	public IActivateSpecifiedPiece CompleteConditionAsIActivateSpecifiedPiece()
	{
		return this.CompleteCondition<IActivateSpecifiedPiece>().Value;
	}

	public IActiveRenjuPiece CompleteConditionAsIActiveRenjuPiece()
	{
		return this.CompleteCondition<IActiveRenjuPiece>().Value;
	}

	public IPutInTheSpecifiedPiece CompleteConditionAsIPutInTheSpecifiedPiece()
	{
		return this.CompleteCondition<IPutInTheSpecifiedPiece>().Value;
	}

	public IJigsawItemMatchedConfig? MatchedConfig(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IJigsawItemMatchedConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IJigsawFoundation> CreateIJigsawFoundation(FlatBufferBuilder builder, bool Disabled = false, int ModelId = 0, Offset<IVectorInfo> PlaceOffsetOffset = default(Offset<IVectorInfo>), VectorOffset InitMatchListOffset = default(VectorOffset), TJigsawCompleteCondition CompleteCondition_type = TJigsawCompleteCondition.NONE, int CompleteConditionOffset = 0, Offset<IJigsawCompletedConfig> CompletedConfigOffset = default(Offset<IJigsawCompletedConfig>), Offset<IJigsawConfig> JigsawConfigOffset = default(Offset<IJigsawConfig>), VectorOffset MatchedConfigOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddMatchedConfig(builder, MatchedConfigOffset);
		AddJigsawConfig(builder, JigsawConfigOffset);
		AddCompletedConfig(builder, CompletedConfigOffset);
		AddCompleteCondition(builder, CompleteConditionOffset);
		AddInitMatchList(builder, InitMatchListOffset);
		AddPlaceOffset(builder, PlaceOffsetOffset);
		AddModelId(builder, ModelId);
		AddNullMask(builder, NullMask);
		AddCompleteConditionType(builder, CompleteCondition_type);
		AddDisabled(builder, Disabled);
		return EndIJigsawFoundation(builder);
	}

	public static void StartIJigsawFoundation(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddModelId(FlatBufferBuilder builder, int modelId)
	{
		builder.AddInt(1, modelId, 0);
	}

	public static void AddPlaceOffset(FlatBufferBuilder builder, Offset<IVectorInfo> placeOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, placeOffsetOffset.Value, 0);
	}

	public static void AddInitMatchList(FlatBufferBuilder builder, VectorOffset initMatchListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, initMatchListOffset.Value, 0);
	}

	public static VectorOffset CreateInitMatchListVector(FlatBufferBuilder builder, Offset<IJigsawPieceMatch>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitMatchListVectorBlock(FlatBufferBuilder builder, Offset<IJigsawPieceMatch>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IJigsawPieceMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitMatchListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IJigsawPieceMatch>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IJigsawPieceMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitMatchListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IJigsawPieceMatch>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitMatchListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCompleteConditionType(FlatBufferBuilder builder, TJigsawCompleteCondition completeConditionType)
	{
		builder.AddByte(4, (byte)completeConditionType, (byte)0);
	}

	public static void AddCompleteCondition(FlatBufferBuilder builder, int completeConditionOffset)
	{
		builder.AddOffset(5, completeConditionOffset, 0);
	}

	public static void AddCompletedConfig(FlatBufferBuilder builder, Offset<IJigsawCompletedConfig> completedConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, completedConfigOffset.Value, 0);
	}

	public static void AddJigsawConfig(FlatBufferBuilder builder, Offset<IJigsawConfig> jigsawConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, jigsawConfigOffset.Value, 0);
	}

	public static void AddMatchedConfig(FlatBufferBuilder builder, VectorOffset matchedConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, matchedConfigOffset.Value, 0);
	}

	public static VectorOffset CreateMatchedConfigVector(FlatBufferBuilder builder, Offset<IJigsawItemMatchedConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchedConfigVectorBlock(FlatBufferBuilder builder, Offset<IJigsawItemMatchedConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IJigsawItemMatchedConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchedConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IJigsawItemMatchedConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IJigsawItemMatchedConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchedConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IJigsawItemMatchedConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchedConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IJigsawFoundation> EndIJigsawFoundation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IJigsawFoundation>(builder.EndTable());
	}

	public IJigsawFoundationT UnPack()
	{
		IJigsawFoundationT jigsawFoundationT = new IJigsawFoundationT();
		UnPackTo(jigsawFoundationT);
		return jigsawFoundationT;
	}

	public void UnPackTo(IJigsawFoundationT _o)
	{
		_o.Disabled = Disabled;
		_o.ModelId = ModelId;
		_o.PlaceOffset = (PlaceOffset.HasValue ? PlaceOffset.Value.UnPack() : null);
		_o.InitMatchList = new List<IJigsawPieceMatchT>();
		for (int i = 0; i < InitMatchListLength; i++)
		{
			_o.InitMatchList.Add(InitMatchList(i).HasValue ? InitMatchList(i).Value.UnPack() : null);
		}
		_o.CompleteCondition = new TJigsawCompleteConditionUnion();
		_o.CompleteCondition.Type = CompleteConditionType;
		switch (CompleteConditionType)
		{
		case TJigsawCompleteCondition.IActivateAllCorrectPiece:
			_o.CompleteCondition.Value = (this.CompleteCondition<IActivateAllCorrectPiece>().HasValue ? this.CompleteCondition<IActivateAllCorrectPiece>().Value.UnPack() : null);
			break;
		case TJigsawCompleteCondition.IActivateSpecifiedPiece:
			_o.CompleteCondition.Value = (this.CompleteCondition<IActivateSpecifiedPiece>().HasValue ? this.CompleteCondition<IActivateSpecifiedPiece>().Value.UnPack() : null);
			break;
		case TJigsawCompleteCondition.IActiveRenjuPiece:
			_o.CompleteCondition.Value = (this.CompleteCondition<IActiveRenjuPiece>().HasValue ? this.CompleteCondition<IActiveRenjuPiece>().Value.UnPack() : null);
			break;
		case TJigsawCompleteCondition.IPutInTheSpecifiedPiece:
			_o.CompleteCondition.Value = (this.CompleteCondition<IPutInTheSpecifiedPiece>().HasValue ? this.CompleteCondition<IPutInTheSpecifiedPiece>().Value.UnPack() : null);
			break;
		}
		_o.CompletedConfig = (CompletedConfig.HasValue ? CompletedConfig.Value.UnPack() : null);
		_o.JigsawConfig = (JigsawConfig.HasValue ? JigsawConfig.Value.UnPack() : null);
		_o.MatchedConfig = new List<IJigsawItemMatchedConfigT>();
		for (int j = 0; j < MatchedConfigLength; j++)
		{
			_o.MatchedConfig.Add(MatchedConfig(j).HasValue ? MatchedConfig(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IJigsawFoundation> Pack(FlatBufferBuilder builder, IJigsawFoundationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> placeOffsetOffset = ((_o.PlaceOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.PlaceOffset));
		VectorOffset initMatchListOffset = default;
		if (_o.InitMatchList != null)
		{
			Offset<IJigsawPieceMatch>[] array = new Offset<IJigsawPieceMatch>[_o.InitMatchList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IJigsawPieceMatch.Pack(builder, _o.InitMatchList[i]);
			}
			initMatchListOffset = CreateInitMatchListVector(builder, array);
		}
		TJigsawCompleteCondition completeCondition_type = ((_o.CompleteCondition != null) ? _o.CompleteCondition.Type : TJigsawCompleteCondition.NONE);
		int completeConditionOffset = ((_o.CompleteCondition != null) ? TJigsawCompleteConditionUnion.Pack(builder, _o.CompleteCondition) : 0);
		Offset<IJigsawCompletedConfig> completedConfigOffset = ((_o.CompletedConfig == null) ? default(Offset<IJigsawCompletedConfig>) : IJigsawCompletedConfig.Pack(builder, _o.CompletedConfig));
		Offset<IJigsawConfig> jigsawConfigOffset = ((_o.JigsawConfig == null) ? default(Offset<IJigsawConfig>) : IJigsawConfig.Pack(builder, _o.JigsawConfig));
		VectorOffset matchedConfigOffset = default;
		if (_o.MatchedConfig != null)
		{
			Offset<IJigsawItemMatchedConfig>[] array2 = new Offset<IJigsawItemMatchedConfig>[_o.MatchedConfig.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IJigsawItemMatchedConfig.Pack(builder, _o.MatchedConfig[j]);
			}
			matchedConfigOffset = CreateMatchedConfigVector(builder, array2);
		}
		return CreateIJigsawFoundation(builder, _o.Disabled, _o.ModelId, placeOffsetOffset, initMatchListOffset, completeCondition_type, completeConditionOffset, completedConfigOffset, jigsawConfigOffset, matchedConfigOffset, _o.NullMask);
	}
}
