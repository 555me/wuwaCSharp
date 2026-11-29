using System;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBounce : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCommonTarget TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCommonTarget.NONE;
			}
			return (TCommonTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Height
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

	public float Time
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string MotionCurve
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static IBounce GetRootAsIBounce(ByteBuffer _bb)
	{
		return GetRootAsIBounce(_bb, default);
	}

	public static IBounce GetRootAsIBounce(ByteBuffer _bb, IBounce obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBounce __assign(int _i, ByteBuffer _bb)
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

	public IAssistCharacterTarget TargetAsIAssistCharacterTarget()
	{
		return this.Target<IAssistCharacterTarget>().Value;
	}

	public IPlayerTarget TargetAsIPlayerTarget()
	{
		return this.Target<IPlayerTarget>().Value;
	}

	public Span<byte> GetMotionCurveBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetMotionCurveArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IBounce> CreateIBounce(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, TCommonTarget Target_type = TCommonTarget.NONE, int TargetOffset = 0, int Height = 0, float Time = 0f, StringOffset MotionCurveOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddMotionCurve(builder, MotionCurveOffset);
		AddTime(builder, Time);
		AddHeight(builder, Height);
		AddTarget(builder, TargetOffset);
		AddNullMask(builder, NullMask);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndIBounce(builder);
	}

	public static void StartIBounce(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TCommonTarget targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddHeight(FlatBufferBuilder builder, int height)
	{
		builder.AddInt(3, height, 0);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(4, time, 0.0);
	}

	public static void AddMotionCurve(FlatBufferBuilder builder, StringOffset motionCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, motionCurveOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IBounce> EndIBounce(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBounce>(builder.EndTable());
	}

	public IBounceT UnPack()
	{
		IBounceT bounceT = new IBounceT();
		UnPackTo(bounceT);
		return bounceT;
	}

	public void UnPackTo(IBounceT _o)
	{
		_o.Type = Type;
		_o.Target = new TCommonTargetUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TCommonTarget.IAssistCharacterTarget:
			_o.Target.Value = (this.Target<IAssistCharacterTarget>().HasValue ? this.Target<IAssistCharacterTarget>().Value.UnPack() : null);
			break;
		case TCommonTarget.IPlayerTarget:
			_o.Target.Value = (this.Target<IPlayerTarget>().HasValue ? this.Target<IPlayerTarget>().Value.UnPack() : null);
			break;
		}
		_o.Height = Height;
		_o.Time = Time;
		_o.MotionCurve = MotionCurve;
		_o.NullMask = NullMask;
	}

	public static Offset<IBounce> Pack(FlatBufferBuilder builder, IBounceT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCommonTarget target_type = ((_o.Target != null) ? _o.Target.Type : TCommonTarget.NONE);
		int targetOffset = ((_o.Target != null) ? TCommonTargetUnion.Pack(builder, _o.Target) : 0);
		StringOffset motionCurveOffset = ((_o.MotionCurve == null) ? default(StringOffset) : builder.CreateString(_o.MotionCurve));
		return CreateIBounce(builder, _o.Type, target_type, targetOffset, _o.Height, _o.Time, motionCurveOffset, _o.NullMask);
	}
}
