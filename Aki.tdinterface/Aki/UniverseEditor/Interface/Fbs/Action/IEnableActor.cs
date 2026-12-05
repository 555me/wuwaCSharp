using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableActor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorType ActorType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorType.MeshActor;
			}
			return (EActorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetsLength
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

	public bool Enable
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool SyncChildActor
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

	public bool CollisionEnabled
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

	public bool CollisionPreserve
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

	public static IEnableActor GetRootAsIEnableActor(ByteBuffer _bb)
	{
		return GetRootAsIEnableActor(_bb, default);
	}

	public static IEnableActor GetRootAsIEnableActor(ByteBuffer _bb, IEnableActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActorRef? Targets(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEnableActor> CreateIEnableActor(FlatBufferBuilder builder, EActorType ActorType = EActorType.MeshActor, VectorOffset TargetsOffset = default(VectorOffset), bool Enable = false, bool SyncChildActor = false, bool CollisionEnabled = false, bool CollisionPreserve = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddTargets(builder, TargetsOffset);
		AddNullMask(builder, NullMask);
		AddCollisionPreserve(builder, CollisionPreserve);
		AddCollisionEnabled(builder, CollisionEnabled);
		AddSyncChildActor(builder, SyncChildActor);
		AddEnable(builder, Enable);
		AddActorType(builder, ActorType);
		return EndIEnableActor(builder);
	}

	public static void StartIEnableActor(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddActorType(FlatBufferBuilder builder, EActorType actorType)
	{
		builder.AddByte(0, (byte)actorType, (byte)0);
	}

	public static void AddTargets(FlatBufferBuilder builder, VectorOffset targetsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetsOffset.Value, 0);
	}

	public static VectorOffset CreateTargetsVector(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetsVectorBlock(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRef>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRef>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTargetsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEnable(FlatBufferBuilder builder, bool enable)
	{
		builder.AddBool(2, enable, false);
	}

	public static void AddSyncChildActor(FlatBufferBuilder builder, bool syncChildActor)
	{
		builder.AddBool(3, syncChildActor, false);
	}

	public static void AddCollisionEnabled(FlatBufferBuilder builder, bool collisionEnabled)
	{
		builder.AddBool(4, collisionEnabled, false);
	}

	public static void AddCollisionPreserve(FlatBufferBuilder builder, bool collisionPreserve)
	{
		builder.AddBool(5, collisionPreserve, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IEnableActor> EndIEnableActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableActor>(builder.EndTable());
	}

	public IEnableActorT UnPack()
	{
		IEnableActorT enableActorT = new IEnableActorT();
		UnPackTo(enableActorT);
		return enableActorT;
	}

	public void UnPackTo(IEnableActorT _o)
	{
		_o.ActorType = ActorType;
		_o.Targets = new List<IActorRefT>();
		for (int i = 0; i < TargetsLength; i++)
		{
			_o.Targets.Add(Targets(i).HasValue ? Targets(i).Value.UnPack() : null);
		}
		_o.Enable = Enable;
		_o.SyncChildActor = SyncChildActor;
		_o.CollisionEnabled = CollisionEnabled;
		_o.CollisionPreserve = CollisionPreserve;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnableActor> Pack(FlatBufferBuilder builder, IEnableActorT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset targetsOffset = default;
		if (_o.Targets != null)
		{
			Offset<IActorRef>[] array = new Offset<IActorRef>[_o.Targets.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActorRef.Pack(builder, _o.Targets[i]);
			}
			targetsOffset = CreateTargetsVector(builder, array);
		}
		return CreateIEnableActor(builder, _o.ActorType, targetsOffset, _o.Enable, _o.SyncChildActor, _o.CollisionEnabled, _o.CollisionPreserve, _o.NullMask);
	}
}
