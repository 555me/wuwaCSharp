using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBeginFlowTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool _Folded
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

	public int ActorsLength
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

	public int MontageIdsLength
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

	public bool UseFreeCamera
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsSwitchMainRole
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsUseSeqFace
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IBeginFlowTemplate GetRootAsIBeginFlowTemplate(ByteBuffer _bb)
	{
		return GetRootAsIBeginFlowTemplate(_bb, default);
	}

	public static IBeginFlowTemplate GetRootAsIBeginFlowTemplate(ByteBuffer _bb, IBeginFlowTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBeginFlowTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IFlowActorUnit? Actors(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IFlowActorUnit).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int MontageIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMontageIdsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetMontageIdsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IBeginFlowTemplate> CreateIBeginFlowTemplate(FlatBufferBuilder builder, bool _folded = false, VectorOffset ActorsOffset = default(VectorOffset), VectorOffset MontageIdsOffset = default(VectorOffset), bool UseFreeCamera = false, bool IsSwitchMainRole = false, bool IsUseSeqFace = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddMontageIds(builder, MontageIdsOffset);
		AddActors(builder, ActorsOffset);
		AddNullMask(builder, NullMask);
		AddIsUseSeqFace(builder, IsUseSeqFace);
		AddIsSwitchMainRole(builder, IsSwitchMainRole);
		AddUseFreeCamera(builder, UseFreeCamera);
		Add_Folded(builder, _folded);
		return EndIBeginFlowTemplate(builder);
	}

	public static void StartIBeginFlowTemplate(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void Add_Folded(FlatBufferBuilder builder, bool _Folded)
	{
		builder.AddBool(0, _Folded, false);
	}

	public static void AddActors(FlatBufferBuilder builder, VectorOffset actorsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actorsOffset.Value, 0);
	}

	public static VectorOffset CreateActorsVector(FlatBufferBuilder builder, Offset<IFlowActorUnit>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorsVectorBlock(FlatBufferBuilder builder, Offset<IFlowActorUnit>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFlowActorUnit>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFlowActorUnit>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFlowActorUnit>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFlowActorUnit>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMontageIds(FlatBufferBuilder builder, VectorOffset montageIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, montageIdsOffset.Value, 0);
	}

	public static VectorOffset CreateMontageIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMontageIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMontageIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMontageIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMontageIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddUseFreeCamera(FlatBufferBuilder builder, bool useFreeCamera)
	{
		builder.AddBool(3, useFreeCamera, false);
	}

	public static void AddIsSwitchMainRole(FlatBufferBuilder builder, bool isSwitchMainRole)
	{
		builder.AddBool(4, isSwitchMainRole, false);
	}

	public static void AddIsUseSeqFace(FlatBufferBuilder builder, bool isUseSeqFace)
	{
		builder.AddBool(5, isUseSeqFace, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IBeginFlowTemplate> EndIBeginFlowTemplate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBeginFlowTemplate>(builder.EndTable());
	}

	public IBeginFlowTemplateT UnPack()
	{
		IBeginFlowTemplateT beginFlowTemplateT = new IBeginFlowTemplateT();
		UnPackTo(beginFlowTemplateT);
		return beginFlowTemplateT;
	}

	public void UnPackTo(IBeginFlowTemplateT _o)
	{
		_o._Folded = _Folded;
		_o.Actors = new List<IFlowActorUnitT>();
		for (int i = 0; i < ActorsLength; i++)
		{
			_o.Actors.Add(Actors(i).HasValue ? Actors(i).Value.UnPack() : null);
		}
		_o.MontageIds = new List<int>();
		for (int j = 0; j < MontageIdsLength; j++)
		{
			_o.MontageIds.Add(MontageIds(j));
		}
		_o.UseFreeCamera = UseFreeCamera;
		_o.IsSwitchMainRole = IsSwitchMainRole;
		_o.IsUseSeqFace = IsUseSeqFace;
		_o.NullMask = NullMask;
	}

	public static Offset<IBeginFlowTemplate> Pack(FlatBufferBuilder builder, IBeginFlowTemplateT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset actorsOffset = default;
		if (_o.Actors != null)
		{
			Offset<IFlowActorUnit>[] array = new Offset<IFlowActorUnit>[_o.Actors.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IFlowActorUnit.Pack(builder, _o.Actors[i]);
			}
			actorsOffset = CreateActorsVector(builder, array);
		}
		VectorOffset montageIdsOffset = default;
		if (_o.MontageIds != null)
		{
			int[] data = _o.MontageIds.ToArray();
			montageIdsOffset = CreateMontageIdsVector(builder, data);
		}
		return CreateIBeginFlowTemplate(builder, _o._Folded, actorsOffset, montageIdsOffset, _o.UseFreeCamera, _o.IsSwitchMainRole, _o.IsUseSeqFace, _o.NullMask);
	}
}
