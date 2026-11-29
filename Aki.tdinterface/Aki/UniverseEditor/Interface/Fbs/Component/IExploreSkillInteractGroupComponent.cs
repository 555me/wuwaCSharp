using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillInteractGroupComponent : IFlatbufferObject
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

	public int ExploreSkillInteractListLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IExploreSkillInteractGroupComponent GetRootAsIExploreSkillInteractGroupComponent(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillInteractGroupComponent(_bb, default);
	}

	public static IExploreSkillInteractGroupComponent GetRootAsIExploreSkillInteractGroupComponent(ByteBuffer _bb, IExploreSkillInteractGroupComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillInteractGroupComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IExploreSkillInteract? ExploreSkillInteractList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IExploreSkillInteract).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IExploreSkillInteractGroupComponent> CreateIExploreSkillInteractGroupComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset ExploreSkillInteractListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddExploreSkillInteractList(builder, ExploreSkillInteractListOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIExploreSkillInteractGroupComponent(builder);
	}

	public static void StartIExploreSkillInteractGroupComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddExploreSkillInteractList(FlatBufferBuilder builder, VectorOffset exploreSkillInteractListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, exploreSkillInteractListOffset.Value, 0);
	}

	public static VectorOffset CreateExploreSkillInteractListVector(FlatBufferBuilder builder, Offset<IExploreSkillInteract>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExploreSkillInteractListVectorBlock(FlatBufferBuilder builder, Offset<IExploreSkillInteract>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IExploreSkillInteract>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExploreSkillInteractListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IExploreSkillInteract>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IExploreSkillInteract>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExploreSkillInteractListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IExploreSkillInteract>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExploreSkillInteractListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IExploreSkillInteractGroupComponent> EndIExploreSkillInteractGroupComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillInteractGroupComponent>(builder.EndTable());
	}

	public IExploreSkillInteractGroupComponentT UnPack()
	{
		IExploreSkillInteractGroupComponentT exploreSkillInteractGroupComponentT = new IExploreSkillInteractGroupComponentT();
		UnPackTo(exploreSkillInteractGroupComponentT);
		return exploreSkillInteractGroupComponentT;
	}

	public void UnPackTo(IExploreSkillInteractGroupComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ExploreSkillInteractList = new List<IExploreSkillInteractT>();
		for (int i = 0; i < ExploreSkillInteractListLength; i++)
		{
			_o.ExploreSkillInteractList.Add(ExploreSkillInteractList(i).HasValue ? ExploreSkillInteractList(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IExploreSkillInteractGroupComponent> Pack(FlatBufferBuilder builder, IExploreSkillInteractGroupComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset exploreSkillInteractListOffset = default;
		if (_o.ExploreSkillInteractList != null)
		{
			Offset<IExploreSkillInteract>[] array = new Offset<IExploreSkillInteract>[_o.ExploreSkillInteractList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IExploreSkillInteract.Pack(builder, _o.ExploreSkillInteractList[i]);
			}
			exploreSkillInteractListOffset = CreateExploreSkillInteractListVector(builder, array);
		}
		return CreateIExploreSkillInteractGroupComponent(builder, _o.Disabled, exploreSkillInteractListOffset, _o.NullMask);
	}
}
