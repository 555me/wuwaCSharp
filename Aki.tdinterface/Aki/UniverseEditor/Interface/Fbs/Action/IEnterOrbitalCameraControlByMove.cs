using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterOrbitalCameraControlByMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnterOrbitalCameraType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnterOrbitalCameraType.ControlByMove;
			}
			return (EEnterOrbitalCameraType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string LevelSequence
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float BlendInTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BlendOutTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int BegEntity
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EndEntity
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterOrbitalCameraControlByMove GetRootAsIEnterOrbitalCameraControlByMove(ByteBuffer _bb)
	{
		return GetRootAsIEnterOrbitalCameraControlByMove(_bb, default);
	}

	public static IEnterOrbitalCameraControlByMove GetRootAsIEnterOrbitalCameraControlByMove(ByteBuffer _bb, IEnterOrbitalCameraControlByMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterOrbitalCameraControlByMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLevelSequenceBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetLevelSequenceArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IEnterOrbitalCameraControlByMove> CreateIEnterOrbitalCameraControlByMove(FlatBufferBuilder builder, EEnterOrbitalCameraType Type = EEnterOrbitalCameraType.ControlByMove, StringOffset LevelSequenceOffset = default(StringOffset), float BlendInTime = 0f, float BlendOutTime = 0f, int BegEntity = 0, int EndEntity = 0)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddEndEntity(builder, EndEntity);
		AddBegEntity(builder, BegEntity);
		AddBlendOutTime(builder, BlendOutTime);
		AddBlendInTime(builder, BlendInTime);
		AddLevelSequence(builder, LevelSequenceOffset);
		AddType(builder, Type);
		return EndIEnterOrbitalCameraControlByMove(builder);
	}

	public static void StartIEnterOrbitalCameraControlByMove(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EEnterOrbitalCameraType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelSequence(FlatBufferBuilder builder, StringOffset levelSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, levelSequenceOffset.Value, 0);
	}

	public static void AddBlendInTime(FlatBufferBuilder builder, float blendInTime)
	{
		builder.AddFloat(2, blendInTime, 0.0);
	}

	public static void AddBlendOutTime(FlatBufferBuilder builder, float blendOutTime)
	{
		builder.AddFloat(3, blendOutTime, 0.0);
	}

	public static void AddBegEntity(FlatBufferBuilder builder, int begEntity)
	{
		builder.AddInt(4, begEntity, 0);
	}

	public static void AddEndEntity(FlatBufferBuilder builder, int endEntity)
	{
		builder.AddInt(5, endEntity, 0);
	}

	public static Offset<IEnterOrbitalCameraControlByMove> EndIEnterOrbitalCameraControlByMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterOrbitalCameraControlByMove>(builder.EndTable());
	}

	public IEnterOrbitalCameraControlByMoveT UnPack()
	{
		IEnterOrbitalCameraControlByMoveT enterOrbitalCameraControlByMoveT = new IEnterOrbitalCameraControlByMoveT();
		UnPackTo(enterOrbitalCameraControlByMoveT);
		return enterOrbitalCameraControlByMoveT;
	}

	public void UnPackTo(IEnterOrbitalCameraControlByMoveT _o)
	{
		_o.Type = Type;
		_o.LevelSequence = LevelSequence;
		_o.BlendInTime = BlendInTime;
		_o.BlendOutTime = BlendOutTime;
		_o.BegEntity = BegEntity;
		_o.EndEntity = EndEntity;
	}

	public static Offset<IEnterOrbitalCameraControlByMove> Pack(FlatBufferBuilder builder, IEnterOrbitalCameraControlByMoveT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset levelSequenceOffset = ((_o.LevelSequence == null) ? default(StringOffset) : builder.CreateString(_o.LevelSequence));
		return CreateIEnterOrbitalCameraControlByMove(builder, _o.Type, levelSequenceOffset, _o.BlendInTime, _o.BlendOutTime, _o.BegEntity, _o.EndEntity);
	}
}
