using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGodKingFrequencyControllerComponent : IFlatbufferObject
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

	public int StatueEntityIdListLength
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

	public int InitialAttachStatue
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GodKingFrequencyEntity
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string AttachSocket
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float FlySpeed
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxFlyTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static IGodKingFrequencyControllerComponent GetRootAsIGodKingFrequencyControllerComponent(ByteBuffer _bb)
	{
		return GetRootAsIGodKingFrequencyControllerComponent(_bb, default);
	}

	public static IGodKingFrequencyControllerComponent GetRootAsIGodKingFrequencyControllerComponent(ByteBuffer _bb, IGodKingFrequencyControllerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGodKingFrequencyControllerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int StatueEntityIdList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetStatueEntityIdListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetStatueEntityIdListArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public Span<byte> GetAttachSocketBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetAttachSocketArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IGodKingFrequencyControllerComponent> CreateIGodKingFrequencyControllerComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset StatueEntityIdListOffset = default(VectorOffset), int InitialAttachStatue = 0, int GodKingFrequencyEntity = 0, StringOffset AttachSocketOffset = default(StringOffset), float FlySpeed = 0f, float MaxFlyTime = 0f, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddMaxFlyTime(builder, MaxFlyTime);
		AddFlySpeed(builder, FlySpeed);
		AddAttachSocket(builder, AttachSocketOffset);
		AddGodKingFrequencyEntity(builder, GodKingFrequencyEntity);
		AddInitialAttachStatue(builder, InitialAttachStatue);
		AddStatueEntityIdList(builder, StatueEntityIdListOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIGodKingFrequencyControllerComponent(builder);
	}

	public static void StartIGodKingFrequencyControllerComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddStatueEntityIdList(FlatBufferBuilder builder, VectorOffset statueEntityIdListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, statueEntityIdListOffset.Value, 0);
	}

	public static VectorOffset CreateStatueEntityIdListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStatueEntityIdListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatueEntityIdListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStatueEntityIdListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStatueEntityIdListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddInitialAttachStatue(FlatBufferBuilder builder, int initialAttachStatue)
	{
		builder.AddInt(2, initialAttachStatue, 0);
	}

	public static void AddGodKingFrequencyEntity(FlatBufferBuilder builder, int godKingFrequencyEntity)
	{
		builder.AddInt(3, godKingFrequencyEntity, 0);
	}

	public static void AddAttachSocket(FlatBufferBuilder builder, StringOffset attachSocketOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, attachSocketOffset.Value, 0);
	}

	public static void AddFlySpeed(FlatBufferBuilder builder, float flySpeed)
	{
		builder.AddFloat(5, flySpeed, 0.0);
	}

	public static void AddMaxFlyTime(FlatBufferBuilder builder, float maxFlyTime)
	{
		builder.AddFloat(6, maxFlyTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IGodKingFrequencyControllerComponent> EndIGodKingFrequencyControllerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGodKingFrequencyControllerComponent>(builder.EndTable());
	}

	public IGodKingFrequencyControllerComponentT UnPack()
	{
		IGodKingFrequencyControllerComponentT godKingFrequencyControllerComponentT = new IGodKingFrequencyControllerComponentT();
		UnPackTo(godKingFrequencyControllerComponentT);
		return godKingFrequencyControllerComponentT;
	}

	public void UnPackTo(IGodKingFrequencyControllerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.StatueEntityIdList = new List<int>();
		for (int i = 0; i < StatueEntityIdListLength; i++)
		{
			_o.StatueEntityIdList.Add(StatueEntityIdList(i));
		}
		_o.InitialAttachStatue = InitialAttachStatue;
		_o.GodKingFrequencyEntity = GodKingFrequencyEntity;
		_o.AttachSocket = AttachSocket;
		_o.FlySpeed = FlySpeed;
		_o.MaxFlyTime = MaxFlyTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IGodKingFrequencyControllerComponent> Pack(FlatBufferBuilder builder, IGodKingFrequencyControllerComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset statueEntityIdListOffset = default;
		if (_o.StatueEntityIdList != null)
		{
			int[] data = _o.StatueEntityIdList.ToArray();
			statueEntityIdListOffset = CreateStatueEntityIdListVector(builder, data);
		}
		StringOffset attachSocketOffset = ((_o.AttachSocket == null) ? default(StringOffset) : builder.CreateString(_o.AttachSocket));
		return CreateIGodKingFrequencyControllerComponent(builder, _o.Disabled, statueEntityIdListOffset, _o.InitialAttachStatue, _o.GodKingFrequencyEntity, attachSocketOffset, _o.FlySpeed, _o.MaxFlyTime, _o.NullMask);
	}
}
