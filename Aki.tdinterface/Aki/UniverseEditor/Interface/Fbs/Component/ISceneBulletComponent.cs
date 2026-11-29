using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneBulletComponent : IFlatbufferObject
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

	public bool DisableGenerateByRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int BulletGroupsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ISceneBulletComponent GetRootAsISceneBulletComponent(ByteBuffer _bb)
	{
		return GetRootAsISceneBulletComponent(_bb, default);
	}

	public static ISceneBulletComponent GetRootAsISceneBulletComponent(ByteBuffer _bb, ISceneBulletComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneBulletComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISceneBulletGroup? BulletGroups(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ISceneBulletGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISceneBulletComponent> CreateISceneBulletComponent(FlatBufferBuilder builder, bool Disabled = false, bool DisableGenerateByRange = false, VectorOffset BulletGroupsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBulletGroups(builder, BulletGroupsOffset);
		AddNullMask(builder, NullMask);
		AddDisableGenerateByRange(builder, DisableGenerateByRange);
		AddDisabled(builder, Disabled);
		return EndISceneBulletComponent(builder);
	}

	public static void StartISceneBulletComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddDisableGenerateByRange(FlatBufferBuilder builder, bool disableGenerateByRange)
	{
		builder.AddBool(1, disableGenerateByRange, false);
	}

	public static void AddBulletGroups(FlatBufferBuilder builder, VectorOffset bulletGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, bulletGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateBulletGroupsVector(FlatBufferBuilder builder, Offset<ISceneBulletGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletGroupsVectorBlock(FlatBufferBuilder builder, Offset<ISceneBulletGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISceneBulletGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISceneBulletGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISceneBulletGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBulletGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISceneBulletGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBulletGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISceneBulletComponent> EndISceneBulletComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneBulletComponent>(builder.EndTable());
	}

	public ISceneBulletComponentT UnPack()
	{
		ISceneBulletComponentT sceneBulletComponentT = new ISceneBulletComponentT();
		UnPackTo(sceneBulletComponentT);
		return sceneBulletComponentT;
	}

	public void UnPackTo(ISceneBulletComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.DisableGenerateByRange = DisableGenerateByRange;
		_o.BulletGroups = new List<ISceneBulletGroupT>();
		for (int i = 0; i < BulletGroupsLength; i++)
		{
			_o.BulletGroups.Add(BulletGroups(i).HasValue ? BulletGroups(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneBulletComponent> Pack(FlatBufferBuilder builder, ISceneBulletComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset bulletGroupsOffset = default;
		if (_o.BulletGroups != null)
		{
			Offset<ISceneBulletGroup>[] array = new Offset<ISceneBulletGroup>[_o.BulletGroups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISceneBulletGroup.Pack(builder, _o.BulletGroups[i]);
			}
			bulletGroupsOffset = CreateBulletGroupsVector(builder, array);
		}
		return CreateISceneBulletComponent(builder, _o.Disabled, _o.DisableGenerateByRange, bulletGroupsOffset, _o.NullMask);
	}
}
