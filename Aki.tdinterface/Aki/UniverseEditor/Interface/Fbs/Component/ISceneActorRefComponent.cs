using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneActorRefComponent : IFlatbufferObject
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

	public int ActorRefGroupsLength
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

	public int VolumesRefLength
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

	public ILiftFloorSeqMarkConfig? LiftFloorSeqMarks
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ILiftFloorSeqMarkConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ZoneFollowCameraControllerRefLength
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

	public int RefactorActorRef2EntitiesLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NoiseWallRefsLength
	{
		get
		{
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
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

	public static ISceneActorRefComponent GetRootAsISceneActorRefComponent(ByteBuffer _bb)
	{
		return GetRootAsISceneActorRefComponent(_bb, default);
	}

	public static ISceneActorRefComponent GetRootAsISceneActorRefComponent(ByteBuffer _bb, ISceneActorRefComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneActorRefComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISceneActorRefGroup? ActorRefGroups(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISceneActorRefGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorRef? VolumesRef(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorRef? ZoneFollowCameraControllerRef(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IRefactorActorRef2Entities? RefactorActorRef2Entities(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IRefactorActorRef2Entities).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActorRef? NoiseWallRefs(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISceneActorRefComponent> CreateISceneActorRefComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset ActorRefGroupsOffset = default(VectorOffset), VectorOffset VolumesRefOffset = default(VectorOffset), Offset<ILiftFloorSeqMarkConfig> LiftFloorSeqMarksOffset = default(Offset<ILiftFloorSeqMarkConfig>), VectorOffset ZoneFollowCameraControllerRefOffset = default(VectorOffset), VectorOffset RefactorActorRef2EntitiesOffset = default(VectorOffset), VectorOffset NoiseWallRefsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddNoiseWallRefs(builder, NoiseWallRefsOffset);
		AddRefactorActorRef2Entities(builder, RefactorActorRef2EntitiesOffset);
		AddZoneFollowCameraControllerRef(builder, ZoneFollowCameraControllerRefOffset);
		AddLiftFloorSeqMarks(builder, LiftFloorSeqMarksOffset);
		AddVolumesRef(builder, VolumesRefOffset);
		AddActorRefGroups(builder, ActorRefGroupsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISceneActorRefComponent(builder);
	}

	public static void StartISceneActorRefComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddActorRefGroups(FlatBufferBuilder builder, VectorOffset actorRefGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actorRefGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateActorRefGroupsVector(FlatBufferBuilder builder, Offset<ISceneActorRefGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefGroupsVectorBlock(FlatBufferBuilder builder, Offset<ISceneActorRefGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISceneActorRefGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISceneActorRefGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISceneActorRefGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorRefGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISceneActorRefGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorRefGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddVolumesRef(FlatBufferBuilder builder, VectorOffset volumesRefOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, volumesRefOffset.Value, 0);
	}

	public static VectorOffset CreateVolumesRefVector(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVolumesRefVectorBlock(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVolumesRefVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRef>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVolumesRefVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRef>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVolumesRefVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLiftFloorSeqMarks(FlatBufferBuilder builder, Offset<ILiftFloorSeqMarkConfig> liftFloorSeqMarksOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, liftFloorSeqMarksOffset.Value, 0);
	}

	public static void AddZoneFollowCameraControllerRef(FlatBufferBuilder builder, VectorOffset zoneFollowCameraControllerRefOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, zoneFollowCameraControllerRefOffset.Value, 0);
	}

	public static VectorOffset CreateZoneFollowCameraControllerRefVector(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateZoneFollowCameraControllerRefVectorBlock(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateZoneFollowCameraControllerRefVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRef>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateZoneFollowCameraControllerRefVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRef>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartZoneFollowCameraControllerRefVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRefactorActorRef2Entities(FlatBufferBuilder builder, VectorOffset refactorActorRef2EntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, refactorActorRef2EntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateRefactorActorRef2EntitiesVector(FlatBufferBuilder builder, Offset<IRefactorActorRef2Entities>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRefactorActorRef2EntitiesVectorBlock(FlatBufferBuilder builder, Offset<IRefactorActorRef2Entities>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRefactorActorRef2Entities>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRefactorActorRef2EntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRefactorActorRef2Entities>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRefactorActorRef2Entities>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRefactorActorRef2EntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRefactorActorRef2Entities>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRefactorActorRef2EntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNoiseWallRefs(FlatBufferBuilder builder, VectorOffset noiseWallRefsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, noiseWallRefsOffset.Value, 0);
	}

	public static VectorOffset CreateNoiseWallRefsVector(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNoiseWallRefsVectorBlock(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNoiseWallRefsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRef>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNoiseWallRefsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRef>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNoiseWallRefsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ISceneActorRefComponent> EndISceneActorRefComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneActorRefComponent>(builder.EndTable());
	}

	public ISceneActorRefComponentT UnPack()
	{
		ISceneActorRefComponentT sceneActorRefComponentT = new ISceneActorRefComponentT();
		UnPackTo(sceneActorRefComponentT);
		return sceneActorRefComponentT;
	}

	public void UnPackTo(ISceneActorRefComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ActorRefGroups = new List<ISceneActorRefGroupT>();
		for (int i = 0; i < ActorRefGroupsLength; i++)
		{
			_o.ActorRefGroups.Add(ActorRefGroups(i).HasValue ? ActorRefGroups(i).Value.UnPack() : null);
		}
		_o.VolumesRef = new List<IActorRefT>();
		for (int j = 0; j < VolumesRefLength; j++)
		{
			_o.VolumesRef.Add(VolumesRef(j).HasValue ? VolumesRef(j).Value.UnPack() : null);
		}
		_o.LiftFloorSeqMarks = (LiftFloorSeqMarks.HasValue ? LiftFloorSeqMarks.Value.UnPack() : null);
		_o.ZoneFollowCameraControllerRef = new List<IActorRefT>();
		for (int k = 0; k < ZoneFollowCameraControllerRefLength; k++)
		{
			_o.ZoneFollowCameraControllerRef.Add(ZoneFollowCameraControllerRef(k).HasValue ? ZoneFollowCameraControllerRef(k).Value.UnPack() : null);
		}
		_o.RefactorActorRef2Entities = new List<IRefactorActorRef2EntitiesT>();
		for (int l = 0; l < RefactorActorRef2EntitiesLength; l++)
		{
			_o.RefactorActorRef2Entities.Add(RefactorActorRef2Entities(l).HasValue ? RefactorActorRef2Entities(l).Value.UnPack() : null);
		}
		_o.NoiseWallRefs = new List<IActorRefT>();
		for (int m = 0; m < NoiseWallRefsLength; m++)
		{
			_o.NoiseWallRefs.Add(NoiseWallRefs(m).HasValue ? NoiseWallRefs(m).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneActorRefComponent> Pack(FlatBufferBuilder builder, ISceneActorRefComponentT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset actorRefGroupsOffset = default;
		if (_o.ActorRefGroups != null)
		{
			Offset<ISceneActorRefGroup>[] array = new Offset<ISceneActorRefGroup>[_o.ActorRefGroups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISceneActorRefGroup.Pack(builder, _o.ActorRefGroups[i]);
			}
			actorRefGroupsOffset = CreateActorRefGroupsVector(builder, array);
		}
		VectorOffset volumesRefOffset = default;
		if (_o.VolumesRef != null)
		{
			Offset<IActorRef>[] array2 = new Offset<IActorRef>[_o.VolumesRef.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActorRef.Pack(builder, _o.VolumesRef[j]);
			}
			volumesRefOffset = CreateVolumesRefVector(builder, array2);
		}
		Offset<ILiftFloorSeqMarkConfig> liftFloorSeqMarksOffset = ((_o.LiftFloorSeqMarks == null) ? default(Offset<ILiftFloorSeqMarkConfig>) : ILiftFloorSeqMarkConfig.Pack(builder, _o.LiftFloorSeqMarks));
		VectorOffset zoneFollowCameraControllerRefOffset = default;
		if (_o.ZoneFollowCameraControllerRef != null)
		{
			Offset<IActorRef>[] array3 = new Offset<IActorRef>[_o.ZoneFollowCameraControllerRef.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IActorRef.Pack(builder, _o.ZoneFollowCameraControllerRef[k]);
			}
			zoneFollowCameraControllerRefOffset = CreateZoneFollowCameraControllerRefVector(builder, array3);
		}
		VectorOffset refactorActorRef2EntitiesOffset = default;
		if (_o.RefactorActorRef2Entities != null)
		{
			Offset<IRefactorActorRef2Entities>[] array4 = new Offset<IRefactorActorRef2Entities>[_o.RefactorActorRef2Entities.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IRefactorActorRef2Entities.Pack(builder, _o.RefactorActorRef2Entities[l]);
			}
			refactorActorRef2EntitiesOffset = CreateRefactorActorRef2EntitiesVector(builder, array4);
		}
		VectorOffset noiseWallRefsOffset = default;
		if (_o.NoiseWallRefs != null)
		{
			Offset<IActorRef>[] array5 = new Offset<IActorRef>[_o.NoiseWallRefs.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = IActorRef.Pack(builder, _o.NoiseWallRefs[m]);
			}
			noiseWallRefsOffset = CreateNoiseWallRefsVector(builder, array5);
		}
		return CreateISceneActorRefComponent(builder, _o.Disabled, actorRefGroupsOffset, volumesRefOffset, liftFloorSeqMarksOffset, zoneFollowCameraControllerRefOffset, refactorActorRef2EntitiesOffset, noiseWallRefsOffset, _o.NullMask);
	}
}
